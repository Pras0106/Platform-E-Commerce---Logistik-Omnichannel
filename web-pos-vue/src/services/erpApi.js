const ERP_BASE_URL = (import.meta.env.VITE_ERP_API_URL || 'http://localhost:5000').replace(/\/$/, '')

async function handleResponse(response) {
  const contentType = response.headers.get('content-type') || ''
  const isJson = contentType.includes('application/json') || contentType.includes('application/problem+json')
  const payload = isJson ? await response.json() : await response.text()

  if (!response.ok) {
    const message =
      (typeof payload === 'object' && payload !== null && (payload.detail || payload.title || payload.message)) ||
      `HTTP ${response.status} Error`
    const error = new Error(message)
    error.status = response.status
    error.payload = payload
    throw error
  }

  return payload
}

export async function fetchInventory() {
  const response = await fetch(`${ERP_BASE_URL}/api/erp/inventory`, {
    headers: { Accept: 'application/json' }
  })
  return handleResponse(response)
}

export async function checkoutPos({ cashierName, cashTendered, items }) {
  const response = await fetch(`${ERP_BASE_URL}/api/erp/pos/checkout`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Accept: 'application/json'
    },
    body: JSON.stringify({
      cashierName,
      cashTendered,
      items: items.map((item) => ({
        sku: item.sku,
        quantity: item.quantity
      }))
    })
  })
  return handleResponse(response)
}

export async function fetchJournals(referenceNo = '') {
  const query = referenceNo ? `?referenceNo=${encodeURIComponent(referenceNo)}` : ''
  const response = await fetch(`${ERP_BASE_URL}/api/erp/accounting/journals${query}`, {
    headers: { Accept: 'application/json' }
  })
  return handleResponse(response)
}
