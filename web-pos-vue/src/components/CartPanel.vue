<script setup>
import { usePosStore } from '../stores/posStore'
import { formatRupiah } from '../utils/formatters'

const store = usePosStore()

function addCash(amount) {
  store.cashTendered = Number(store.cashTendered || 0) + amount
}
</script>

<template>
  <div class="bg-white rounded-xl border border-slate-200 shadow-sm p-5 flex flex-col h-full">
    <div class="flex items-center justify-between pb-3 border-b border-slate-200">
      <div>
        <h2 class="text-lg font-bold text-slate-900">Keranjang Kasir</h2>
        <p class="text-xs text-slate-500">{{ store.totalItemsInCart }} item dipilih</p>
      </div>
      <button
        v-if="store.cart.length > 0"
        type="button"
        class="text-xs text-rose-600 hover:underline font-medium"
        @click="store.clearCart()"
      >
        Kosongkan
      </button>
    </div>

    <div class="mt-3">
      <label class="block text-xs font-medium text-slate-600 mb-1">Nama Kasir</label>
      <input
        v-model="store.cashierName"
        type="text"
        class="w-full rounded-lg border border-slate-300 px-3 py-1.5 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none"
      />
    </div>

    <div class="flex-1 overflow-y-auto my-4 space-y-3 min-h-[180px] max-h-[340px]">
      <div v-if="store.cart.length === 0" class="py-12 text-center text-sm text-slate-400">
        Keranjang masih kosong. Pilih produk di sebelah kiri.
      </div>

      <div
        v-for="item in store.cart"
        :key="item.sku"
        class="rounded-lg border border-slate-200 p-3 flex items-center justify-between gap-3"
      >
        <div class="min-w-0 flex-1">
          <p class="text-sm font-semibold text-slate-900 truncate">{{ item.productName }}</p>
          <p class="text-xs text-slate-500">
            {{ item.sku }} &bull; {{ formatRupiah(item.unitPrice) }}
          </p>
        </div>

        <div class="flex items-center gap-1.5">
          <button
            type="button"
            class="w-7 h-7 rounded-md bg-slate-100 hover:bg-slate-200 font-bold text-sm"
            @click="store.updateQuantity(item.sku, -1)"
          >
            -
          </button>
          <span class="w-7 text-center text-sm font-semibold">{{ item.quantity }}</span>
          <button
            type="button"
            class="w-7 h-7 rounded-md bg-slate-100 hover:bg-slate-200 font-bold text-sm"
            @click="store.updateQuantity(item.sku, 1)"
          >
            +
          </button>
        </div>

        <div class="text-right min-w-[90px]">
          <p class="text-sm font-bold text-slate-900">{{ formatRupiah(item.unitPrice * item.quantity) }}</p>
          <button
            type="button"
            class="text-[11px] text-rose-500 hover:underline"
            @click="store.removeFromCart(item.sku)"
          >
            Hapus
          </button>
        </div>
      </div>
    </div>

    <div class="border-t border-slate-200 pt-4 space-y-2 text-sm">
      <div class="flex justify-between text-slate-600">
        <span>Subtotal</span>
        <span class="font-medium">{{ formatRupiah(store.subTotal) }}</span>
      </div>
      <div class="flex justify-between text-slate-600">
        <span>PPN (11%)</span>
        <span class="font-medium">{{ formatRupiah(store.taxAmount) }}</span>
      </div>
      <div class="flex justify-between text-base font-bold text-slate-900 pt-2 border-t border-slate-100">
        <span>Grand Total</span>
        <span class="text-indigo-600">{{ formatRupiah(store.grandTotal) }}</span>
      </div>
    </div>

    <div class="mt-4 pt-4 border-t border-slate-200 space-y-3">
      <div>
        <div class="flex items-center justify-between mb-1">
          <label class="text-xs font-medium text-slate-700">Tunai Diterima (Rp)</label>
          <button
            type="button"
            class="text-xs text-indigo-600 hover:underline font-medium"
            @click="store.setExactCash()"
          >
            Uang Pas
          </button>
        </div>
        <input
          v-model.number="store.cashTendered"
          type="number"
          min="0"
          step="1000"
          class="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm font-semibold focus:ring-2 focus:ring-indigo-500 focus:outline-none"
        />
        <div class="grid grid-cols-3 gap-2 mt-2">
          <button
            type="button"
            class="py-1 rounded bg-slate-100 hover:bg-slate-200 text-xs font-medium"
            @click="addCash(100000)"
          >
            +100rb
          </button>
          <button
            type="button"
            class="py-1 rounded bg-slate-100 hover:bg-slate-200 text-xs font-medium"
            @click="addCash(500000)"
          >
            +500rb
          </button>
          <button
            type="button"
            class="py-1 rounded bg-slate-100 hover:bg-slate-200 text-xs font-medium"
            @click="addCash(1000000)"
          >
            +1jt
          </button>
        </div>
      </div>

      <div class="flex justify-between items-center bg-slate-50 rounded-lg px-3 py-2 text-sm">
        <span class="text-slate-600 font-medium">Kembalian</span>
        <span class="font-bold text-emerald-600">{{ formatRupiah(store.changeAmount) }}</span>
      </div>

      <button
        type="button"
        :disabled="!store.canCheckout"
        class="w-full py-3 rounded-xl bg-indigo-600 hover:bg-indigo-700 text-white font-semibold text-sm transition disabled:opacity-50 disabled:cursor-not-allowed"
        @click="store.submitCheckout()"
      >
        {{ store.isCheckingOut ? 'Memproses ke .NET ERP...' : 'Bayar & Cetak Struk' }}
      </button>
    </div>
  </div>
</template>
