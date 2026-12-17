<script setup>
import { onMounted, ref } from 'vue'
import { usePosStore } from './stores/posStore'
import CatalogGrid from './components/CatalogGrid.vue'
import CartPanel from './components/CartPanel.vue'
import ReceiptModal from './components/ReceiptModal.vue'
import JournalHistoryPanel from './components/JournalHistoryPanel.vue'

const store = usePosStore()
const activeTab = ref('pos')

onMounted(async () => {
  await Promise.all([store.loadInventory(), store.loadJournals()])
})
</script>

<template>
  <div class="min-h-screen flex flex-col">
    <header class="bg-slate-900 text-white shadow">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <div class="flex items-center gap-3">
          <span class="bg-indigo-500 text-white font-bold px-2.5 py-1 rounded-md text-xs">POS</span>
          <div>
            <h1 class="font-bold text-lg leading-tight">Omnichannel Web Point of Sale</h1>
            <p class="text-xs text-slate-400">Terhubung langsung ke .NET 8 Warehouse &amp; Accounting ERP (:5000)</p>
          </div>
        </div>

        <div class="flex items-center gap-2">
          <button
            type="button"
            class="px-4 py-2 rounded-lg text-xs font-semibold transition"
            :class="activeTab === 'pos' ? 'bg-indigo-600 text-white' : 'bg-slate-800 text-slate-300 hover:bg-slate-700'"
            @click="activeTab = 'pos'"
          >
            Kasir (POS)
          </button>
          <button
            type="button"
            class="px-4 py-2 rounded-lg text-xs font-semibold transition"
            :class="activeTab === 'history' ? 'bg-indigo-600 text-white' : 'bg-slate-800 text-slate-300 hover:bg-slate-700'"
            @click="activeTab = 'history'; store.loadJournals()"
          >
            Riwayat &amp; Jurnal
          </button>
        </div>
      </div>
    </header>

    <main class="flex-1 max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-6">
      <div
        v-if="store.errorMessage"
        class="mb-4 rounded-xl bg-rose-50 border border-rose-200 px-4 py-3 text-sm text-rose-800 flex items-center justify-between"
      >
        <span>{{ store.errorMessage }}</span>
        <button type="button" class="text-xs font-bold underline ml-4" @click="store.errorMessage = ''">Tutup</button>
      </div>

      <div
        v-if="store.successMessage"
        class="mb-4 rounded-xl bg-emerald-50 border border-emerald-200 px-4 py-3 text-sm text-emerald-800 flex items-center justify-between"
      >
        <span>{{ store.successMessage }}</span>
        <button type="button" class="text-xs font-bold underline ml-4" @click="store.successMessage = ''">Tutup</button>
      </div>

      <div v-if="activeTab === 'pos'" class="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        <div class="lg:col-span-8">
          <CatalogGrid />
        </div>
        <div class="lg:col-span-4 lg:sticky lg:top-6">
          <CartPanel />
        </div>
      </div>

      <JournalHistoryPanel v-else />
    </main>

    <ReceiptModal />
  </div>
</template>
