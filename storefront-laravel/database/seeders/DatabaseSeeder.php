<?php

namespace Database\Seeders;

use App\Models\Product;
use App\Models\ProductReview;
use App\Models\Vendor;
use Illuminate\Database\Seeder;

class DatabaseSeeder extends Seeder
{
    public function run(): void
    {
        $vendor1 = Vendor::updateOrCreate(
            ['slug' => 'nusantara-tech-official'],
            [
                'name' => 'Nusantara Tech Official',
                'contact_email' => 'sales@nusantaratech.co.id',
                'status' => 'ACTIVE',
            ]
        );

        $vendor2 = Vendor::updateOrCreate(
            ['slug' => 'indogadget-pro'],
            [
                'name' => 'IndoGadget Pro',
                'contact_email' => 'support@indogadget.id',
                'status' => 'ACTIVE',
            ]
        );

        $products = [
            [
                'vendor_id' => $vendor1->id,
                'sku' => 'ELEC-LAPTOP-001',
                'name' => 'ProBook Ultra 14" i7 16GB/512GB',
                'description' => 'Ultrabook profesional layar 14 inci IPS, Intel Core i7, RAM 16GB, SSD NVMe 512GB.',
                'retail_price' => 14500000,
                'is_published' => true,
            ],
            [
                'vendor_id' => $vendor1->id,
                'sku' => 'ELEC-MON-002',
                'name' => 'UltraSharp 27" 4K USB-C Monitor',
                'description' => 'Monitor 4K UHD 27 inci dengan USB-C Power Delivery 90W dan akurasi warna sRGB 99%.',
                'retail_price' => 6250000,
                'is_published' => true,
            ],
            [
                'vendor_id' => $vendor2->id,
                'sku' => 'ELEC-KB-003',
                'name' => 'Keychron K8 Pro Mechanical Keyboard',
                'description' => 'Keyboard mekanikal wireless QMK/VIA hot-swappable TKL dengan konektivitas Bluetooth & USB-C.',
                'retail_price' => 1450000,
                'is_published' => true,
            ],
            [
                'vendor_id' => $vendor2->id,
                'sku' => 'ELEC-MOUSE-004',
                'name' => 'Logi MX Master 3S Wireless Mouse',
                'description' => 'Mouse ergonomis sensor 8000 DPI dengan MagSpeed electromagnetic scrolling.',
                'retail_price' => 1650000,
                'is_published' => true,
            ],
            [
                'vendor_id' => $vendor1->id,
                'sku' => 'ELEC-SSD-005',
                'name' => 'Samsung 990 Pro NVMe SSD 1TB',
                'description' => 'SSD PCIe 4.0 NVMe M.2 kecepatan baca hingga 7450 MB/s untuk workstation dan gaming.',
                'retail_price' => 1950000,
                'is_published' => true,
            ],
            [
                'vendor_id' => $vendor2->id,
                'sku' => 'ELEC-HEADSET-006',
                'name' => 'Sony WH-1000XM5 ANC Headphones',
                'description' => 'Headphone nirkabel dengan Active Noise Cancelling terbaik dan daya tahan baterai 30 jam.',
                'retail_price' => 4990000,
                'is_published' => true,
            ],
            [
                'vendor_id' => $vendor1->id,
                'sku' => 'ELEC-ROUTER-007',
                'name' => 'Asus RT-AX86U Pro WiFi 6 Router',
                'description' => 'Router Dual-Band WiFi 6 AX5700 dengan port 2.5G dan fitur AiMesh.',
                'retail_price' => 3750000,
                'is_published' => true,
            ],
        ];

        foreach ($products as $item) {
            $product = Product::updateOrCreate(['sku' => $item['sku']], $item);

            if ($product->reviews()->count() === 0) {
                ProductReview::create([
                    'product_id' => $product->id,
                    'customer_name' => 'Andi Wijaya',
                    'rating' => 5,
                    'comment' => 'Produk original, pengiriman cepat, dan stok sesuai gudang.',
                ]);
            }
        }
    }
}
