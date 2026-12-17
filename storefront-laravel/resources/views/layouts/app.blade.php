<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>@yield('title', 'Omnichannel Storefront & Vendor CMS')</title>
    <script src="https://cdn.tailwindcss.com"></script>
</head>
<body class="bg-slate-50 text-slate-800 min-h-screen flex flex-col">
    <header class="bg-slate-900 text-white shadow">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex items-center justify-between">
            <a href="{{ route('storefront.index') }}" class="flex items-center space-x-2">
                <span class="bg-indigo-500 text-white font-bold px-2.5 py-1 rounded-md text-sm">OMNI</span>
                <span class="font-semibold text-lg tracking-tight">Omnichannel Storefront</span>
            </a>
            <nav class="flex items-center space-x-6 text-sm font-medium">
                <a href="{{ route('storefront.index') }}" class="hover:text-indigo-300 transition">Katalog Toko</a>
                <a href="{{ route('vendor.cms') }}" class="hover:text-indigo-300 transition">Vendor CMS</a>
                <span class="text-xs px-2.5 py-1 rounded-full bg-slate-800 border border-slate-700 text-slate-300">
                    ERP: {{ config('services.erp.base_url') }}
                </span>
            </nav>
        </div>
    </header>

    <main class="flex-1 max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-8">
        @if (session('success'))
            <div class="mb-6 rounded-lg bg-emerald-50 border border-emerald-200 p-4 text-emerald-800 text-sm">
                {{ session('success') }}
            </div>
        @endif

        @if (session('error'))
            <div class="mb-6 rounded-lg bg-rose-50 border border-rose-200 p-4 text-rose-800 text-sm">
                {{ session('error') }}
            </div>
        @endif

        @if ($errors->any())
            <div class="mb-6 rounded-lg bg-amber-50 border border-amber-200 p-4 text-amber-800 text-sm">
                <ul class="list-disc list-inside space-y-1">
                    @foreach ($errors->all() as $error)
                        <li>{{ $error }}</li>
                    @endforeach
                </ul>
            </div>
        @endif

        @yield('content')
    </main>

    <footer class="bg-white border-t border-slate-200 py-4 text-center text-xs text-slate-500">
        Omnichannel E-Commerce &amp; Logistics Platform &mdash; Laravel 11 + MySQL 8 &harr; .NET 8 ERP
    </footer>
</body>
</html>
