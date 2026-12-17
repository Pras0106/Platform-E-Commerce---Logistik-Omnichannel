@extends('layouts.app')

@section('title', $product->name . ' - Omnichannel Storefront')

@section('content')
<div class="mb-6">
    <a href="{{ route('storefront.index') }}" class="text-sm text-indigo-600 hover:underline">&larr; Kembali ke Katalog</a>
</div>

<div class="grid grid-cols-1 lg:grid-cols-3 gap-8">
    <div class="lg:col-span-2 space-y-6">
        <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm">
            <div class="flex items-center justify-between mb-3">
                <span class="text-xs font-mono bg-slate-100 text-slate-700 px-2.5 py-1 rounded">{{ $product->sku }}</span>
                @if ($availableStock !== null)
                    <span class="text-xs font-semibold px-3 py-1 rounded-full {{ $availableStock > 0 ? 'bg-emerald-100 text-emerald-800' : 'bg-rose-100 text-rose-800' }}">
                        Stok Gudang Tersedia: {{ $availableStock }}
                    </span>
                @endif
            </div>
            <h1 class="text-2xl font-bold text-slate-900">{{ $product->name }}</h1>
            <p class="text-sm text-indigo-600 font-medium mt-1">Vendor: {{ $product->vendor->name }}</p>
            <div class="text-2xl font-bold text-slate-900 mt-4">
                Rp {{ number_format((float) $product->retail_price, 0, ',', '.') }}
            </div>
            <p class="text-slate-600 text-sm mt-4 leading-relaxed">{{ $product->description }}</p>
        </div>

        <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm">
            <h2 class="text-lg font-semibold text-slate-900 mb-4">Ulasan Pelanggan ({{ $product->reviews->count() }})</h2>

            <div class="space-y-4 mb-6">
                @forelse ($product->reviews as $review)
                    <div class="border-b border-slate-100 pb-3 last:border-0">
                        <div class="flex items-center justify-between">
                            <span class="font-medium text-sm text-slate-900">{{ $review->customer_name }}</span>
                            <span class="text-xs font-semibold text-amber-600">★ {{ $review->rating }}/5</span>
                        </div>
                        <p class="text-sm text-slate-600 mt-1">{{ $review->comment }}</p>
                    </div>
                @empty
                    <p class="text-sm text-slate-500">Belum ada ulasan untuk produk ini.</p>
                @endforelse
            </div>

            <form action="{{ route('storefront.review', ['sku' => $product->sku]) }}" method="POST" class="space-y-3 border-t border-slate-100 pt-4">
                @csrf
                <h3 class="text-sm font-semibold text-slate-800">Tulis Ulasan</h3>
                <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
                    <input type="text" name="customer_name" required placeholder="Nama Anda"
                           class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none">
                    <select name="rating" class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none">
                        <option value="5">5 Bintang - Sangat Puas</option>
                        <option value="4">4 Bintang - Puas</option>
                        <option value="3">3 Bintang - Cukup</option>
                        <option value="2">2 Bintang - Kurang</option>
                        <option value="1">1 Bintang - Buruk</option>
                    </select>
                </div>
                <textarea name="comment" rows="2" placeholder="Bagikan pengalaman Anda..."
                          class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none"></textarea>
                <button type="submit" class="px-4 py-2 bg-slate-800 hover:bg-slate-900 text-white text-xs font-semibold rounded-lg transition">
                    Kirim Ulasan
                </button>
            </form>
        </div>
    </div>

    <div>
        <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm sticky top-6">
            <h2 class="text-lg font-semibold text-slate-900 mb-4">Checkout Langsung</h2>
            <form action="{{ route('storefront.checkout') }}" method="POST" class="space-y-4">
                @csrf
                <input type="hidden" name="sku" value="{{ $product->sku }}">

                <div>
                    <label class="block text-xs font-medium text-slate-700 mb-1">Jumlah</label>
                    <input type="number" name="quantity" value="1" min="1" required
                           class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none">
                </div>

                <div>
                    <label class="block text-xs font-medium text-slate-700 mb-1">Nama Penerima</label>
                    <input type="text" name="customer_name" required placeholder="Contoh: Budi Santoso"
                           class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none">
                </div>

                <div>
                    <label class="block text-xs font-medium text-slate-700 mb-1">Alamat Pengiriman</label>
                    <textarea name="shipping_address" rows="3" required placeholder="Jl. Jend. Sudirman No. 10, Jakarta"
                              class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none"></textarea>
                </div>

                <button type="submit"
                        class="w-full py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-semibold rounded-lg transition">
                    Pesan &amp; Alokasikan Stok ERP
                </button>
                <p class="text-xs text-slate-500 text-center">
                    Pesanan otomatis memotong stok di .NET ERP dan membuat resi kurir <code>COURIER-01</code>.
                </p>
            </form>
        </div>
    </div>
</div>
@endsection
