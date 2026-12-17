@extends('layouts.app')

@section('title', 'Katalog Produk - Omnichannel Storefront')

@section('content')
<div class="flex flex-col md:flex-row md:items-center md:justify-between gap-4 mb-8">
    <div>
        <h1 class="text-2xl font-bold text-slate-900">Katalog Produk Omnichannel</h1>
        <p class="text-sm text-slate-600 mt-1">
            Stok disinkronkan secara <em>real-time</em> dengan Gudang Utama (.NET ERP) untuk mencegah <em>overselling</em>.
        </p>
    </div>

    <div class="flex items-center gap-3">
        <span class="inline-flex items-center gap-1.5 px-3 py-1 rounded-full text-xs font-medium {{ $erpOnline ? 'bg-emerald-100 text-emerald-800' : 'bg-amber-100 text-amber-800' }}">
            <span class="w-2 h-2 rounded-full {{ $erpOnline ? 'bg-emerald-500' : 'bg-amber-500' }}"></span>
            {{ $erpOnline ? 'ERP Stok Terhubung' : 'ERP Offline (Mode Katalog)' }}
        </span>
    </div>
</div>

<div class="flex flex-wrap gap-2 mb-6">
    <a href="{{ route('storefront.index') }}"
       class="px-3.5 py-1.5 rounded-full text-xs font-medium border {{ !$selectedVendor ? 'bg-indigo-600 text-white border-indigo-600' : 'bg-white text-slate-700 border-slate-300 hover:bg-slate-100' }}">
        Semua Vendor
    </a>
    @foreach ($vendors as $vendor)
        <a href="{{ route('storefront.index', ['vendor' => $vendor->slug]) }}"
           class="px-3.5 py-1.5 rounded-full text-xs font-medium border {{ $selectedVendor === $vendor->slug ? 'bg-indigo-600 text-white border-indigo-600' : 'bg-white text-slate-700 border-slate-300 hover:bg-slate-100' }}">
            {{ $vendor->name }}
        </a>
    @endforeach
</div>

<div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
    @forelse ($products as $product)
        @php
            $stock = $stockMap[strtoupper($product->sku)] ?? null;
        @endphp
        <div class="bg-white rounded-xl border border-slate-200 shadow-sm hover:shadow-md transition flex flex-col justify-between p-5">
            <div>
                <div class="flex items-center justify-between gap-2 mb-2">
                    <span class="text-xs font-mono bg-slate-100 text-slate-600 px-2 py-0.5 rounded">{{ $product->sku }}</span>
                    @if ($stock !== null)
                        <span class="text-xs font-semibold px-2.5 py-0.5 rounded-full {{ $stock > 0 ? 'bg-emerald-100 text-emerald-800' : 'bg-rose-100 text-rose-800' }}">
                            Stok: {{ $stock }}
                        </span>
                    @else
                        <span class="text-xs px-2.5 py-0.5 rounded-full bg-slate-100 text-slate-500">Stok: N/A</span>
                    @endif
                </div>

                <h2 class="text-lg font-semibold text-slate-900">{{ $product->name }}</h2>
                <p class="text-xs text-indigo-600 font-medium mt-0.5">{{ $product->vendor->name }}</p>
                <p class="text-sm text-slate-600 mt-2 line-clamp-2">{{ $product->description }}</p>
            </div>

            <div class="mt-5 pt-4 border-t border-slate-100 flex items-center justify-between">
                <div>
                    <div class="text-lg font-bold text-slate-900">
                        Rp {{ number_format((float) $product->retail_price, 0, ',', '.') }}
                    </div>
                    <div class="text-xs text-amber-600 mt-0.5">
                        ★ {{ $product->reviews_avg_rating ? number_format((float) $product->reviews_avg_rating, 1) : 'Belum ada' }}
                        <span class="text-slate-400">({{ $product->reviews_count }} ulasan)</span>
                    </div>
                </div>

                <a href="{{ route('storefront.product', ['sku' => $product->sku]) }}"
                   class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-lg transition">
                    Beli &amp; Detail
                </a>
            </div>
        </div>
    @empty
        <div class="col-span-full text-center py-12 bg-white rounded-xl border border-slate-200 text-slate-500">
            Belum ada produk yang dipublikasikan.
        </div>
    @endforelse
</div>
@endsection
