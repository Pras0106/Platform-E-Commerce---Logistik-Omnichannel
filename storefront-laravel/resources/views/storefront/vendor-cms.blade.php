@extends('layouts.app')

@section('title', 'Vendor CMS - Omnichannel Storefront')

@section('content')
<div class="mb-6">
    <h1 class="text-2xl font-bold text-slate-900">Vendor CMS &amp; Sinkronisasi SKU</h1>
    <p class="text-sm text-slate-600 mt-1">
        Tambah atau perbarui produk di MySQL dan otomatis daftarkan SKU ke gudang utama <code>WH-JKT-01</code> di .NET ERP.
    </p>
</div>

<div class="grid grid-cols-1 lg:grid-cols-3 gap-8">
    <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm">
        <h2 class="text-lg font-semibold text-slate-900 mb-4">Tambah / Update Produk</h2>
        <form action="{{ route('vendor.products.store') }}" method="POST" class="space-y-4">
            @csrf
            <div>
                <label class="block text-xs font-medium text-slate-700 mb-1">Nama Vendor (Ketik baru atau pilih)</label>
                <input type="text" name="vendor_name" list="existing-vendors" required
                       value="{{ old('vendor_name') }}"
                       placeholder="Ketik nama vendor, misal: Toko Elektronik Jaya"
                       class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none">
                <datalist id="existing-vendors">
                    @foreach ($vendors as $vendor)
                        <option value="{{ $vendor->name }}"></option>
                    @endforeach
                </datalist>
            </div>

            <div>
                <label class="block text-xs font-medium text-slate-700 mb-1">SKU (Unik)</label>
                <input type="text" name="sku" required placeholder="ELEC-WEBCAM-008"
                       class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm uppercase">
            </div>

            <div>
                <label class="block text-xs font-medium text-slate-700 mb-1">Nama Produk</label>
                <input type="text" name="name" required placeholder="Logitech Brio 4K Webcam"
                       class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm">
            </div>

            <div class="grid grid-cols-2 gap-3">
                <div>
                    <label class="block text-xs font-medium text-slate-700 mb-1">Harga Ritel (Rp)</label>
                    <input type="number" name="retail_price" required min="0" step="1000" placeholder="2500000"
                           class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm">
                </div>
                <div>
                    <label class="block text-xs font-medium text-slate-700 mb-1">Stok Awal ERP</label>
                    <input type="number" name="initial_quantity" min="0" value="10"
                           class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm">
                </div>
            </div>

            <div>
                <label class="block text-xs font-medium text-slate-700 mb-1">Deskripsi</label>
                <textarea name="description" rows="2" class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"></textarea>
            </div>

            <button type="submit" class="w-full py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-semibold rounded-lg transition">
                Simpan &amp; Sinkronkan ke ERP
            </button>
        </form>
    </div>

    <div class="lg:col-span-2 bg-white rounded-xl border border-slate-200 p-6 shadow-sm overflow-x-auto">
        <h2 class="text-lg font-semibold text-slate-900 mb-4">Daftar Produk Terdaftar</h2>
        <table class="w-full text-left text-sm">
            <thead>
                <tr class="border-b border-slate-200 text-xs uppercase text-slate-500">
                    <th class="py-2 pr-4">SKU</th>
                    <th class="py-2 pr-4">Produk</th>
                    <th class="py-2 pr-4">Vendor</th>
                    <th class="py-2 text-right">Harga Ritel</th>
                </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
                @foreach ($products as $product)
                    <tr>
                        <td class="py-3 pr-4 font-mono text-xs text-slate-700">{{ $product->sku }}</td>
                        <td class="py-3 pr-4 font-medium text-slate-900">{{ $product->name }}</td>
                        <td class="py-3 pr-4 text-slate-600">{{ $product->vendor->name }}</td>
                        <td class="py-3 text-right font-semibold">Rp {{ number_format((float) $product->retail_price, 0, ',', '.') }}</td>
                    </tr>
                @endforeach
            </tbody>
        </table>
    </div>
</div>
@endsection
