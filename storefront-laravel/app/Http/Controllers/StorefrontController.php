<?php

namespace App\Http\Controllers;

use App\Exceptions\ErpIntegrationException;
use App\Exceptions\ErpStockConflictException;
use App\Models\Product;
use App\Models\RetailOrder;
use App\Models\Vendor;
use App\Services\WarehouseErpClient;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\View\View;

class StorefrontController extends Controller
{
    public function __construct(private readonly WarehouseErpClient $erpClient)
    {
    }

    public function index(Request $request): View
    {
        $vendors = Vendor::where('status', 'ACTIVE')->orderBy('name')->get();
        $selectedVendor = $request->query('vendor');

        $query = Product::query()
            ->with('vendor')
            ->withAvg('reviews', 'rating')
            ->withCount('reviews')
            ->where('is_published', true);

        if ($selectedVendor) {
            $query->whereHas('vendor', fn ($q) => $q->where('slug', $selectedVendor));
        }

        $products = $query->orderBy('name')->get();
        $stockMap = $this->erpClient->getAvailableStockMap();
        $erpOnline = ! empty($stockMap);

        return view('storefront.index', compact('products', 'vendors', 'selectedVendor', 'stockMap', 'erpOnline'));
    }

    public function show(string $sku): View
    {
        $product = Product::query()
            ->with(['vendor', 'reviews' => fn ($q) => $q->latest()])
            ->where('sku', strtoupper(trim($sku)))
            ->firstOrFail();

        $stockMap = $this->erpClient->getAvailableStockMap();
        $availableStock = $stockMap[strtoupper($product->sku)] ?? null;

        return view('storefront.show', compact('product', 'availableStock'));
    }

    public function submitReview(Request $request, string $sku): RedirectResponse
    {
        $product = Product::where('sku', strtoupper(trim($sku)))->firstOrFail();

        $validated = $request->validate([
            'customer_name' => ['required', 'string', 'max:100'],
            'rating' => ['required', 'integer', 'min:1', 'max:5'],
            'comment' => ['nullable', 'string', 'max:1000'],
        ]);

        $product->reviews()->create($validated);

        return redirect()
            ->route('storefront.product', ['sku' => $product->sku])
            ->with('success', 'Terima kasih! Ulasan Anda berhasil ditambahkan.');
    }

    public function placeOrder(Request $request): RedirectResponse
    {
        $validated = $request->validate([
            'sku' => ['required', 'string', 'max:50'],
            'quantity' => ['required', 'integer', 'min:1'],
            'customer_name' => ['required', 'string', 'max:100'],
            'shipping_address' => ['required', 'string', 'max:255'],
        ]);

        $product = Product::where('sku', strtoupper(trim($validated['sku'])))->firstOrFail();
        $qty = (int) $validated['quantity'];
        $orderNumber = 'ORD-'.now()->format('Ymd').'-'.strtoupper(Str::random(6));
        $totalAmount = (float) $product->retail_price * $qty;

        try {
            $trackingNumber = DB::transaction(function () use ($orderNumber, $validated, $product, $qty, $totalAmount) {
                $order = RetailOrder::create([
                    'order_number' => $orderNumber,
                    'customer_name' => $validated['customer_name'],
                    'shipping_address' => $validated['shipping_address'],
                    'total_amount' => $totalAmount,
                    'payment_status' => 'PAID',
                    'fulfillment_status' => 'UNFULFILLED',
                ]);

                $order->items()->create([
                    'sku' => $product->sku,
                    'quantity' => $qty,
                    'unit_price' => $product->retail_price,
                ]);

                $allocation = $this->erpClient->allocateOrder(
                    orderReference: $orderNumber,
                    recipientName: $validated['customer_name'],
                    destinationAddress: $validated['shipping_address'],
                    items: [['sku' => $product->sku, 'quantity' => $qty]]
                );

                $tracking = $allocation['trackingNumber'] ?? null;

                $order->update([
                    'fulfillment_status' => 'ALLOCATED',
                    'tracking_number' => $tracking,
                ]);

                return $tracking;
            });

            return redirect()
                ->route('storefront.product', ['sku' => $product->sku])
                ->with('success', "Pesanan {$orderNumber} berhasil dibuat! No. Resi Pengiriman: {$trackingNumber} (READY_FOR_PICKUP).");
        } catch (ErpStockConflictException $e) {
            return redirect()
                ->back()
                ->withInput()
                ->with('error', "Stok tidak mencukupi / konflik konkurensi (409): {$e->getMessage()}");
        } catch (ErpIntegrationException $e) {
            return redirect()
                ->back()
                ->withInput()
                ->with('error', "Gagal menghubungi Warehouse ERP (.NET :5000): {$e->getMessage()}");
        }
    }

    public function vendorCms(): View
    {
        $vendors = Vendor::orderBy('name')->get();
        $products = Product::with('vendor')->latest()->get();

        return view('storefront.vendor-cms', compact('vendors', 'products'));
    }

    public function storeVendorProduct(Request $request): RedirectResponse
    {
        $validated = $request->validate([
            'vendor_name' => ['required', 'string', 'max:150'],
            'sku' => ['required', 'string', 'max:50'],
            'name' => ['required', 'string', 'max:150'],
            'description' => ['nullable', 'string'],
            'retail_price' => ['required', 'numeric', 'min:0'],
            'initial_quantity' => ['nullable', 'integer', 'min:0'],
        ]);

        $vendorName = trim($validated['vendor_name']);
        $vendorSlug = Str::slug($vendorName);
        if ($vendorSlug === '') {
            $vendorSlug = 'vendor-'.strtolower(Str::random(6));
        }

        $vendor = Vendor::firstOrCreate(
            ['slug' => $vendorSlug],
            [
                'name' => $vendorName,
                'contact_email' => 'contact@'.$vendorSlug.'.local',
                'status' => 'ACTIVE',
            ]
        );

        $sku = strtoupper(trim($validated['sku']));

        $product = Product::updateOrCreate(
            ['sku' => $sku],
            [
                'vendor_id' => $vendor->id,
                'name' => $validated['name'],
                'description' => $validated['description'] ?? null,
                'retail_price' => $validated['retail_price'],
                'is_published' => true,
            ]
        );

        try {
            $this->erpClient->syncSku(
                sku: $product->sku,
                productName: $product->name,
                unitPrice: (float) $product->retail_price,
                initialQuantity: isset($validated['initial_quantity']) ? (int) $validated['initial_quantity'] : null
            );

            return redirect()
                ->route('vendor.cms')
                ->with('success', "Produk {$product->sku} tersimpan dan berhasil disinkronkan ke .NET Warehouse ERP.");
        } catch (ErpIntegrationException $e) {
            return redirect()
                ->route('vendor.cms')
                ->with('error', "Produk {$product->sku} tersimpan di MySQL, tetapi sinkronisasi ke .NET ERP gagal: {$e->getMessage()}");
        }
    }
}
