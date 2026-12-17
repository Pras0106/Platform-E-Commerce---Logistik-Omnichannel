<script setup>
import { usePosStore } from '../stores/posStore'
import { formatRupiah } from '../utils/formatters'

const store = usePosStore()
</script>

<template>
  <div class="bg-white rounded-xl border border-slate-200 shadow-sm p-5">
    <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 mb-5">
      <div>
        <h2 class="text-lg font-bold text-slate-900">Katalog Produk Gudang (Real-Time)</h2>
        <p class="text-xs text-slate-500">Klik produk untuk menambahkan ke keranjang kasir.</p>
      </div>
      <div class="flex items-center gap-2">
        <input
          v-model="store.searchQuery"
          type="text"
          placeholder="Cari SKU atau nama produk..."
          class="w-full sm:w-60 rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none"
        />
        <button
          type="button"
          :disabled="store.isLoadingInventory"
          class="px-3 py-2 rounded-lg bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold transition disabled:opacity-50"
          @click="store.loadInventory()"
        >
          {{ store.isLoadingInventory ? 'Memuat...' : 'Refresh Stok' }}
        </button>
      </div>
    </div>

    <div v-if="store.isLoadingInventory && store.inventory.length === 0" class="py-12 text-center text-sm text-slate-500">
      Memuat katalog &amp; stok dari .NET ERP...
    </div>

    <div v-else-if="store.filteredInventory.length === 0" class="py-12 text-center text-sm text-slate-500">
      Tidak ada produk yang cocok dengan pencarian Anda.
    </div>

    <div v-else class="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-3 gap-4">
      <button
        v-for="item in store.filteredInventory"
        :key="item.id"
        type="button"
        :disabled="item.availableQuantity <= 0"
        class="text-left rounded-xl border p-4 transition flex flex-col justify-between group"
        :class="
          item.availableQuantity > 0
            ? 'border-slate-200 hover:border-indigo-500 hover:shadow-md bg-white cursor-pointer'
            : 'border-slate-200 bg-slate-50 opacity-60 cursor-not-allowed'
        "
        @click="store.addToCart(item)"
      >
        <div>
          <div class="flex items-center justify-between gap-2 mb-2">
            <span class="font-mono text-[11px] bg-slate-100 text-slate-700 px-2 py-0.5 rounded">
              {{ item.sku }}
            </span>
            <span
              class="text-[11px] font-semibold px-2 py-0.5 rounded-full"
              :class="
                item.availableQuantity > 5
                  ? 'bg-emerald-100 text-emerald-800'
                  : item.availableQuantity > 0
                    ? 'bg-amber-100 text-amber-800'
                    : 'bg-rose-100 text-rose-800'
              "
            >
              Stok: {{ item.availableQuantity }}
            </span>
          </div>

          <h3 class="font-semibold text-sm text-slate-900 group-hover:text-indigo-600 transition line-clamp-2">
            {{ item.productName }}
          </h3>
          <p class="text-[11px] text-slate-400 mt-1">{{ item.warehouseCode }} &bull; {{ item.warehouseName }}</p>
        </div>

        <div class="mt-4 pt-3 border-t border-slate-100 flex items-center justify-between">
          <span class="font-bold text-slate-900 text-sm">{{ formatRupiah(item.unitPrice) }}</span>
          <span
            v-if="item.availableQuantity > 0"
            class="text-xs font-semibold text-indigo-600 group-hover:translate-x-0.5 transition"
          >
            + Tambah
          </span>
          <span v-else class="text-xs font-semibold text-rose-600">Habis</span>
        </div>
      </button>
    </div>
  </div>
</template>
