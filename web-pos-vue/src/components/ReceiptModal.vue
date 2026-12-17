<script setup>
import { usePosStore } from '../stores/posStore'
import { formatDateTime, formatRupiah } from '../utils/formatters'

const store = usePosStore()
</script>

<template>
  <div
    v-if="store.lastReceipt"
    class="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/60 p-4"
  >
    <div class="bg-white rounded-2xl shadow-xl max-w-lg w-full p-6 max-h-[90vh] overflow-y-auto">
      <div class="flex items-center justify-between border-b border-slate-200 pb-3 mb-4">
        <div>
          <span class="text-xs font-semibold uppercase tracking-wider text-emerald-600">Transaksi Berhasil</span>
          <h3 class="text-lg font-bold text-slate-900">{{ store.lastReceipt.receiptNumber }}</h3>
          <p class="text-xs text-slate-500">{{ formatDateTime(store.lastReceipt.recordedAt) }}</p>
        </div>
        <button
          type="button"
          class="text-slate-400 hover:text-slate-700 text-xl font-bold px-2"
          @click="store.closeReceiptModal()"
        >
          &times;
        </button>
      </div>

      <div class="space-y-2 text-sm mb-4">
        <div
          v-for="line in store.lastReceipt.lines"
          :key="line.sku"
          class="flex justify-between items-start border-b border-slate-100 pb-2"
        >
          <div>
            <p class="font-medium text-slate-900">{{ line.productName }}</p>
            <p class="text-xs text-slate-500">{{ line.sku }} &times; {{ line.quantity }} @ {{ formatRupiah(line.unitPrice) }}</p>
          </div>
          <span class="font-semibold text-slate-900">{{ formatRupiah(line.lineTotal) }}</span>
        </div>
      </div>

      <div class="bg-slate-50 rounded-xl p-4 space-y-1.5 text-sm mb-4">
        <div class="flex justify-between text-slate-600">
          <span>Subtotal</span>
          <span>{{ formatRupiah(store.lastReceipt.subTotal) }}</span>
        </div>
        <div class="flex justify-between text-slate-600">
          <span>PPN 11%</span>
          <span>{{ formatRupiah(store.lastReceipt.taxAmount) }}</span>
        </div>
        <div class="flex justify-between font-bold text-slate-900 text-base pt-1.5 border-t border-slate-200">
          <span>Grand Total</span>
          <span>{{ formatRupiah(store.lastReceipt.grandTotal) }}</span>
        </div>
        <div class="flex justify-between text-slate-600 pt-1">
          <span>Tunai</span>
          <span>{{ formatRupiah(store.lastReceipt.cashTendered) }}</span>
        </div>
        <div class="flex justify-between font-bold text-emerald-600">
          <span>Kembalian</span>
          <span>{{ formatRupiah(store.lastReceipt.changeAmount) }}</span>
        </div>
      </div>

      <div class="mb-5">
        <h4 class="text-xs font-bold uppercase tracking-wider text-slate-500 mb-2">
          Jurnal Akuntansi Otomatis (Double-Entry)
        </h4>
        <div class="border border-slate-200 rounded-lg overflow-hidden text-xs">
          <table class="w-full text-left">
            <thead class="bg-slate-100 text-slate-600">
              <tr>
                <th class="px-3 py-2">Akun</th>
                <th class="px-3 py-2 text-right">Debit</th>
                <th class="px-3 py-2 text-right">Credit</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr v-for="j in store.lastReceipt.journalEntries" :key="j.id">
                <td class="px-3 py-2 font-mono font-medium">{{ j.accountCode }}</td>
                <td class="px-3 py-2 text-right">{{ j.debit > 0 ? formatRupiah(j.debit) : '-' }}</td>
                <td class="px-3 py-2 text-right">{{ j.credit > 0 ? formatRupiah(j.credit) : '-' }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <button
        type="button"
        class="w-full py-2.5 rounded-xl bg-slate-900 hover:bg-slate-800 text-white text-sm font-semibold transition"
        @click="store.closeReceiptModal()"
      >
        Tutup Struk
      </button>
    </div>
  </div>
</template>
