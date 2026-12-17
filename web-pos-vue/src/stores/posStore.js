import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { checkoutPos, fetchInventory, fetchJournals } from '../services/erpApi'

export const PPN_RATE = 0.11

export const usePosStore = defineStore('pos', () => {
  const inventory = ref([])
  const journals = ref([])
  const cart = ref([])
  const recentReceipts = ref([])
  const lastReceipt = ref(null)

  const cashierName = ref('Kasir-Toko-01')
  const cashTendered = ref(0)
  const searchQuery = ref('')

  const isLoadingInventory = ref(false)
  const isLoadingJournals = ref(false)
  const isCheckingOut = ref(false)
  const errorMessage = ref('')
  const successMessage = ref('')

  const filteredInventory = computed(() => {
    const q = searchQuery.value.trim().toLowerCase()
    if (!q) return inventory.value
    return inventory.value.filter(
      (item) =>
        item.sku.toLowerCase().includes(q) ||
        item.productName.toLowerCase().includes(q)
    )
  })

  const subTotal = computed(() =>
    cart.value.reduce((sum, item) => sum + Number(item.unitPrice) * item.quantity, 0)
  )

  const taxAmount = computed(() => Math.round(subTotal.value * PPN_RATE * 100) / 100)

  const grandTotal = computed(() => subTotal.value + taxAmount.value)

  const changeAmount = computed(() => Math.max(0, Number(cashTendered.value || 0) - grandTotal.value))

  const totalItemsInCart = computed(() =>
    cart.value.reduce((sum, item) => sum + item.quantity, 0)
  )

  const canCheckout = computed(
    () =>
      cart.value.length > 0 &&
      Number(cashTendered.value) >= grandTotal.value &&
      !isCheckingOut.value
  )

  function clearFeedback() {
    errorMessage.value = ''
    successMessage.value = ''
  }

  async function loadInventory() {
    isLoadingInventory.value = true
    errorMessage.value = ''
    try {
      inventory.value = await fetchInventory()
    } catch (err) {
      errorMessage.value = `Gagal memuat inventaris ERP: ${err.message}`
    } finally {
      isLoadingInventory.value = false
    }
  }

  async function loadJournals() {
    isLoadingJournals.value = true
    try {
      journals.value = await fetchJournals()
    } catch (err) {
      errorMessage.value = `Gagal memuat jurnal akuntansi: ${err.message}`
    } finally {
      isLoadingJournals.value = false
    }
  }

  function addToCart(product) {
    clearFeedback()
    if (product.availableQuantity <= 0) {
      errorMessage.value = `Stok ${product.sku} habis.`
      return
    }

    const existing = cart.value.find((c) => c.sku === product.sku)
    if (existing) {
      if (existing.quantity >= product.availableQuantity) {
        errorMessage.value = `Stok tersedia untuk ${product.sku} hanya ${product.availableQuantity} unit.`
        return
      }
      existing.quantity += 1
      existing.availableQuantity = product.availableQuantity
    } else {
      cart.value.push({
        sku: product.sku,
        productName: product.productName,
        unitPrice: Number(product.unitPrice),
        quantity: 1,
        availableQuantity: product.availableQuantity
      })
    }
  }

  function updateQuantity(sku, delta) {
    clearFeedback()
    const index = cart.value.findIndex((c) => c.sku === sku)
    if (index === -1) return

    const item = cart.value[index]
    const nextQty = item.quantity + delta

    if (nextQty <= 0) {
      cart.value.splice(index, 1)
      return
    }

    if (nextQty > item.availableQuantity) {
      errorMessage.value = `Maksimal stok tersedia untuk ${sku} adalah ${item.availableQuantity} unit.`
      return
    }

    item.quantity = nextQty
  }

  function removeFromCart(sku) {
    cart.value = cart.value.filter((c) => c.sku !== sku)
  }

  function clearCart() {
    cart.value = []
    cashTendered.value = 0
  }

  function setExactCash() {
    cashTendered.value = grandTotal.value
  }

  async function submitCheckout() {
    clearFeedback()
    if (cart.value.length === 0) return

    isCheckingOut.value = true
    try {
      const receipt = await checkoutPos({
        cashierName: cashierName.value || 'Kasir-Toko-01',
        cashTendered: Number(cashTendered.value),
        items: cart.value
      })

      lastReceipt.value = receipt
      recentReceipts.value.unshift(receipt)
      successMessage.value = `Transaksi ${receipt.receiptNumber} berhasil! Stok gudang & jurnal akuntansi telah diperbarui.`
      clearCart()

      await Promise.all([loadInventory(), loadJournals()])
    } catch (err) {
      if (err.status === 409) {
        errorMessage.value = `Konflik Stok (409): ${err.message} — Silakan muat ulang stok terbaru.`
        await loadInventory()
      } else {
        errorMessage.value = `Checkout gagal: ${err.message}`
      }
    } finally {
      isCheckingOut.value = false
    }
  }

  function closeReceiptModal() {
    lastReceipt.value = null
  }

  return {
    inventory,
    filteredInventory,
    journals,
    cart,
    recentReceipts,
    lastReceipt,
    cashierName,
    cashTendered,
    searchQuery,
    isLoadingInventory,
    isLoadingJournals,
    isCheckingOut,
    errorMessage,
    successMessage,
    subTotal,
    taxAmount,
    grandTotal,
    changeAmount,
    totalItemsInCart,
    canCheckout,
    loadInventory,
    loadJournals,
    addToCart,
    updateQuantity,
    removeFromCart,
    clearCart,
    setExactCash,
    submitCheckout,
    closeReceiptModal
  }
})
