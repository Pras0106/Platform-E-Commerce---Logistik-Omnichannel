<?php

namespace App\Services;

use App\Exceptions\ErpIntegrationException;
use App\Exceptions\ErpStockConflictException;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Http;

class WarehouseErpClient
{
    private string $baseUrl;
    private int $timeout;

    public function __construct(?string $baseUrl = null, ?int $timeout = null)
    {
        $this->baseUrl = rtrim($baseUrl ?? config('services.erp.base_url', 'http://localhost:5000'), '/');
        $this->timeout = $timeout ?? (int) config('services.erp.timeout', 10);
    }

    /**
     * Register or update SKU metadata & optional initial stock in .NET Warehouse ERP.
     */
    public function syncSku(
        string $sku,
        string $productName,
        float $unitPrice,
        ?int $initialQuantity = null,
        string $warehouseCode = 'WH-JKT-01'
    ): array {
        try {
            $response = Http::timeout($this->timeout)
                ->acceptJson()
                ->post("{$this->baseUrl}/api/erp/inventory/sync-sku", [
                    'sku' => strtoupper(trim($sku)),
                    'productName' => trim($productName),
                    'unitPrice' => $unitPrice,
                    'initialQuantity' => $initialQuantity,
                    'warehouseCode' => $warehouseCode,
                ]);

            if ($response->failed()) {
                $detail = $response->json('detail') ?? $response->body();
                throw new ErpIntegrationException("ERP sync-sku failed ({$response->status()}): {$detail}");
            }

            return $response->json() ?? [];
        } catch (ConnectionException $e) {
            throw new ErpIntegrationException("Cannot connect to Warehouse ERP at {$this->baseUrl}: {$e->getMessage()}", 0, $e);
        }
    }

    /**
     * Allocate stock and create a READY_FOR_PICKUP shipment in .NET Warehouse ERP.
     *
     * @param  array<int, array{sku: string, quantity: int}>  $items
     */
    public function allocateOrder(
        string $orderReference,
        string $recipientName,
        string $destinationAddress,
        array $items,
        string $assignedCourierId = 'COURIER-01'
    ): array {
        try {
            $response = Http::timeout($this->timeout)
                ->acceptJson()
                ->post("{$this->baseUrl}/api/erp/inventory/allocate", [
                    'orderReference' => $orderReference,
                    'recipientName' => $recipientName,
                    'destinationAddress' => $destinationAddress,
                    'assignedCourierId' => $assignedCourierId,
                    'items' => array_map(fn (array $item) => [
                        'sku' => strtoupper(trim($item['sku'])),
                        'quantity' => (int) $item['quantity'],
                    ], $items),
                ]);

            if ($response->status() === 409) {
                $detail = $response->json('detail') ?? 'Insufficient stock or concurrency conflict in Warehouse ERP.';
                throw new ErpStockConflictException($detail);
            }

            if ($response->failed()) {
                $detail = $response->json('detail') ?? $response->body();
                throw new ErpIntegrationException("ERP inventory allocation failed ({$response->status()}): {$detail}");
            }

            return $response->json() ?? [];
        } catch (ConnectionException $e) {
            throw new ErpIntegrationException("Cannot connect to Warehouse ERP at {$this->baseUrl}: {$e->getMessage()}", 0, $e);
        }
    }

    /**
     * Fetch real-time stock map [SKU => availableQuantity] from .NET ERP.
     * Returns an empty array if ERP is temporarily unreachable so storefront browsing still works.
     *
     * @return array<string, int>
     */
    public function getAvailableStockMap(): array
    {
        try {
            $response = Http::timeout(3)
                ->acceptJson()
                ->get("{$this->baseUrl}/api/erp/inventory");

            if ($response->failed()) {
                return [];
            }

            $stockMap = [];
            foreach ($response->json() ?? [] as $row) {
                if (isset($row['sku'], $row['availableQuantity'])) {
                    $stockMap[strtoupper((string) $row['sku'])] = (int) $row['availableQuantity'];
                }
            }

            return $stockMap;
        } catch (\Throwable) {
            return [];
        }
    }
}
