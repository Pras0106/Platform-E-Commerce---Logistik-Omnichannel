<?php

namespace App\Http\Controllers\Api;

use App\Exceptions\ErpIntegrationException;
use App\Http\Controllers\Controller;
use App\Models\Product;
use App\Models\Vendor;
use App\Services\WarehouseErpClient;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Str;

class ProductController extends Controller
{
    public function __construct(private readonly WarehouseErpClient $erpClient)
    {
    }

    public function index(Request $request): JsonResponse
    {
        $query = Product::query()
            ->with('vendor')
            ->withAvg('reviews', 'rating')
            ->withCount('reviews');

        if ($request->boolean('published_only', false)) {
            $query->where('is_published', true);
        }

        if ($vendorSlug = $request->query('vendor')) {
            $query->whereHas('vendor', fn ($q) => $q->where('slug', $vendorSlug));
        }

        $products = $query->orderBy('name')->get();
        $stockMap = $this->erpClient->getAvailableStockMap();

        $data = $products->map(function (Product $product) use ($stockMap) {
            $skuKey = strtoupper($product->sku);
            return [
                'id' => $product->id,
                'sku' => $product->sku,
                'name' => $product->name,
                'description' => $product->description,
                'retail_price' => (float) $product->retail_price,
                'is_published' => $product->is_published,
                'available_stock' => $stockMap[$skuKey] ?? null,
                'average_rating' => $product->reviews_avg_rating !== null ? round((float) $product->reviews_avg_rating, 1) : null,
                'reviews_count' => $product->reviews_count,
                'vendor' => $product->vendor,
            ];
        });

        return response()->json(['data' => $data]);
    }

    public function show(string $sku): JsonResponse
    {
        $product = Product::query()
            ->with(['vendor', 'reviews' => fn ($q) => $q->latest()])
            ->where('sku', strtoupper(trim($sku)))
            ->firstOrFail();

        $stockMap = $this->erpClient->getAvailableStockMap();

        return response()->json([
            'data' => [
                'id' => $product->id,
                'sku' => $product->sku,
                'name' => $product->name,
                'description' => $product->description,
                'retail_price' => (float) $product->retail_price,
                'is_published' => $product->is_published,
                'available_stock' => $stockMap[strtoupper($product->sku)] ?? null,
                'vendor' => $product->vendor,
                'reviews' => $product->reviews,
            ],
        ]);
    }

    public function store(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'vendor_id' => ['required_without:vendor_name', 'nullable', 'integer', 'exists:vendors,id'],
            'vendor_name' => ['required_without:vendor_id', 'nullable', 'string', 'max:150'],
            'sku' => ['required', 'string', 'max:50'],
            'name' => ['required', 'string', 'max:150'],
            'description' => ['nullable', 'string'],
            'retail_price' => ['required', 'numeric', 'min:0'],
            'is_published' => ['nullable', 'boolean'],
            'initial_quantity' => ['nullable', 'integer', 'min:0'],
        ]);

        $vendorId = $validated['vendor_id'] ?? null;
        if (! $vendorId && ! empty($validated['vendor_name'])) {
            $vendorName = trim($validated['vendor_name']);
            $vendorSlug = Str::slug($vendorName) ?: 'vendor-'.strtolower(Str::random(6));
            $vendor = Vendor::firstOrCreate(
                ['slug' => $vendorSlug],
                [
                    'name' => $vendorName,
                    'contact_email' => 'contact@'.$vendorSlug.'.local',
                    'status' => 'ACTIVE',
                ]
            );
            $vendorId = $vendor->id;
        }

        $sku = strtoupper(trim($validated['sku']));

        $product = Product::updateOrCreate(
            ['sku' => $sku],
            [
                'vendor_id' => $vendorId,
                'name' => $validated['name'],
                'description' => $validated['description'] ?? null,
                'retail_price' => $validated['retail_price'],
                'is_published' => $validated['is_published'] ?? true,
            ]
        );

        try {
            $erpItem = $this->erpClient->syncSku(
                sku: $product->sku,
                productName: $product->name,
                unitPrice: (float) $product->retail_price,
                initialQuantity: $validated['initial_quantity'] ?? null
            );
        } catch (ErpIntegrationException $e) {
            return response()->json([
                'message' => 'Product saved in Storefront, but ERP SKU sync failed.',
                'error' => $e->getMessage(),
                'data' => $product->load('vendor'),
            ], 502);
        }

        return response()->json([
            'message' => 'Product saved and synced to Warehouse ERP.',
            'data' => $product->load('vendor'),
            'erp_inventory' => $erpItem,
        ], 201);
    }

    public function storeReview(Request $request, string $sku): JsonResponse
    {
        $product = Product::where('sku', strtoupper(trim($sku)))->firstOrFail();

        $validated = $request->validate([
            'customer_name' => ['required', 'string', 'max:100'],
            'rating' => ['required', 'integer', 'min:1', 'max:5'],
            'comment' => ['nullable', 'string', 'max:1000'],
        ]);

        $review = $product->reviews()->create($validated);

        return response()->json(['data' => $review], 201);
    }
}
