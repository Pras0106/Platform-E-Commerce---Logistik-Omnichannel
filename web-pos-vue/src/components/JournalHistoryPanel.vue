<script setup>
import { computed } from 'vue'
import { usePosStore } from '../stores/posStore'
import { formatDateTime, formatRupiah } from '../utils/formatters'

const store = usePosStore()

const totalDebit = computed(() =>
  store.journals.reduce((sum, j) => sum + Number(j.debit || 0), 0)
)
const totalCredit = computed(() =>
  store.journals.reduce((sum, j) => sum + Number(j.credit || 0), 0)
)
</script>

<template>
  <div class="space-y-6">
    <div v-if="store.recentReceipts.length > 0" class="bg-white rounded-xl border border-slate-200 shadow-sm p-5">
      <h2 class="text-lg font-bold text-slate-900 mb-3">Riwayat Struk Sesi Ini</h2>
      <div class="grid grid-cols-1 md:grid-cols-2 gap-3">
        <div
          v-for="receipt in store.recentReceipts"
          :key="receipt.receiptNumber"
          class="border border-slate-200 rounded-lg p-3 flex items-center justify-between"
        >
          <div>
            <p class="font-mono text-xs font-bold text-indigo-600">{{ receipt.receiptNumber }}</p>
            <p class="text-xs text-slate-500">{{ formatDateTime(receipt.recordedAt) }} &bull; {{ receipt.lines.length }} SKU</p>
          </div>
          <div class="text-right">
            <p class="text-sm font-bold text-slate-900">{{ formatRupiah(receipt.grandTotal) }}</p>
            <button
              type="button"
              class="text-xs text-indigo-600 hover:underline"
              @click="store.lastReceipt = receipt"
            >
              Lihat Struk
            </button>
          </div>
        </div>
      </div>
    </div>

    <div class="bg-white rounded-xl border border-slate-200 shadow-sm p-5">
      <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 mb-4">
        <div>
          <h2 class="text-lg font-bold text-slate-900">Jurnal Akuntansi ERP (Double-Entry Ledger)</h2>
          <p class="text-xs text-slate-500">
            Total Debit: <strong>{{ formatRupiah(totalDebit) }}</strong> &bull;
            Total Credit: <strong>{{ formatRupiah(totalCredit) }}</strong>
            <span
              class="ml-2 px-2 py-0.5 rounded-full text-[11px] font-semibold"
              :class="totalDebit === totalCredit ? 'bg-emerald-100 text-emerald-800' : 'bg-rose-100 text-rose-800'"
            >
              {{ totalDebit === totalCredit ? 'BALANCED' : 'UNBALANCED' }}
            </span>
          </p>
        </div>
        <button
          type="button"
          :disabled="store.isLoadingJournals"
          class="px-3 py-2 rounded-lg bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold transition"
          @click="store.loadJournals()"
        >
          {{ store.isLoadingJournals ? 'Memuat...' : 'Refresh Jurnal' }}
        </button>
      </div>

      <div class="overflow-x-auto">
        <table class="w-full text-left text-sm">
          <thead>
            <tr class="border-b border-slate-200 text-xs uppercase text-slate-500">
              <th class="py-2 pr-4">Waktu</th>
              <th class="py-2 pr-4">Referensi</th>
              <th class="py-2 pr-4">Akun</th>
              <th class="py-2 pr-4">Deskripsi</th>
              <th class="py-2 pr-4 text-right">Debit</th>
              <th class="py-2 text-right">Credit</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-100">
            <tr v-for="entry in store.journals" :key="entry.id">
              <td class="py-2.5 pr-4 text-xs text-slate-500 whitespace-nowrap">{{ formatDateTime(entry.recordedAt) }}</td>
              <td class="py-2.5 pr-4 font-mono text-xs font-medium text-slate-800">{{ entry.referenceNo }}</td>
              <td class="py-2.5 pr-4 font-mono text-xs text-indigo-700">{{ entry.accountCode }}</td>
              <td class="py-2.5 pr-4 text-xs text-slate-600">{{ entry.description }}</td>
              <td class="py-2.5 pr-4 text-right font-medium text-slate-900">
                {{ entry.debit > 0 ? formatRupiah(entry.debit) : '-' }}
              </td>
              <td class="py-2.5 text-right font-medium text-slate-900">
                {{ entry.credit > 0 ? formatRupiah(entry.credit) : '-' }}
              </td>
            </tr>
            <tr v-if="store.journals.length === 0">
              <td colspan="6" class="py-8 text-center text-sm text-slate-400">
                Belum ada entri jurnal akuntansi.
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>
