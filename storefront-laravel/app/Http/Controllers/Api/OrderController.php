<?php

namespace App\Http\Controllers\Api;

use App\Exceptions\ErpIntegrationException;
use App\Exceptions\ErpStockConflictException;
use App\Http\Controllers\Controller;
use App\Models\Product;
use App\Models\RetailOrder;
use App\Services\WarehouseErpClient;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class OrderController extends Controller
{
    public function __construct(private readonly WarehouseErpClient $erpClient)
    {
    }

    public function index(): JsonResponse
    {
        $orders = RetailOrder::query()
            ->with('items')
            ->latest()
            ->take(50)
            ->get();

        return response()->json(['data' => $orders]);
    }

    public function store(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'customer_name' => ['required', 'string', 'max:100'],
            'shipping_address' => ['required', 'string', 'max:255'],
            'assigned_courier_id' => ['nullable', 'string', 'max:50'],
            'items' => ['required', 'array', 'min:1'],
            'items.*.sku' => ['required', 'string', 'max:50'],
            'items.*.quantity' => ['required', 'integer', 'min:1'],
        ]);

        $skus = collect($validated['items'])
            ->map(fn (array $item) => strtoupper(trim($item['sku'])))
            ->unique()
            ->values();

        $products = Product::whereIn('sku', $skus)->get()->keyBy('sku');

        foreach ($skus as $sku) {
            if (! $products->has($sku)) {
                return response()->json([
                    'message' => "Product SKU '{$sku}' not found in storefront catalog.",
                ], 404);
            }
        }

        $orderNumber = 'ORD-'.now()->format('Ymd').'-'.strtoupper(Str::random(6));
        $totalAmount = 0;
        $orderLines = [];
        $erpItems = [];

        foreach ($validated['items'] as $line) {
            $sku = strtoupper(trim($line['sku']));
            $qty = (int) $line['quantity'];
            $product = $products->get($sku);
            $unitPrice = (float) $product->retail_price;
            $totalAmount += $unitPrice * $qty;

            $orderLines[] = [
                'sku' => $sku,
                'quantity' => $qty,
                'unit_price' => $unitPrice,
            ];

            $erpItems[] = [
                'sku' => $sku,
                'quantity' => $qty,
            ];
        }

        try {
            $result = DB::transaction(function () use (
                $orderNumber,
                $validated,
                $totalAmount,
                $orderLines,
                $erpItems
            ) {
                $order = RetailOrder::create([
                    'order_number' => $orderNumber,
                    'customer_name' => $validated['customer_name'],
                    'shipping_address' => $validated['shipping_address'],
                    'total_amount' => $totalAmount,
                    'payment_status' => 'PAID',
                    'fulfillment_status' => 'UNFULFILLED',
                ]);

                $order->items()->createMany($orderLines);

                $erpAllocation = $this->erpClient->allocateOrder(
                    orderReference: $orderNumber,
                    recipientName: $validated['customer_name'],
                    destinationAddress: $validated['shipping_address'],
                    items: $erpItems,
                    assignedCourierId: $validated['assigned_courier_id'] ?? 'COURIER-01'
                );

                $order->update([
                    'fulfillment_status' => 'ALLOCATED',
                    'tracking_number' => $erpAllocation['trackingNumber'] ?? null,
                ]);

                return [
                    'order' => $order->fresh('items'),
                    'erp_allocation' => $erpAllocation,
                ];
            });

            return response()->json([
                'message' => 'Order placed and stock allocated in Warehouse ERP.',
                'data' => $result['order'],
                'shipment' => $result['erp_allocation'],
            ], 201);
        } catch (ErpStockConflictException $e) {
            return response()->json([
                'message' => 'Order rejected due to insufficient stock or concurrency conflict.',
                'error' => $e->getMessage(),
            ], 409);
        } catch (ErpIntegrationException $e) {
            return response()->json([
                'message' => 'Failed to allocate inventory with Warehouse ERP.',
                'error' => $e->getMessage(),
            ], 502);
        }
    }
}
