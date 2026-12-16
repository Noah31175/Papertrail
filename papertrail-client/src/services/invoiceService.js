import { API_BASE_URL } from './apiConfig'
const API_URL = API_BASE_URL + '/api/invoices'

async function invoiceRequest(url = '', options = {}) {
  const response = await fetch(`${API_URL}${url}`, {
    ...options,
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  })

  let data = null

  if (response.status !== 204) {
    const responseText = await response.text()

    if (responseText) {
      try {
        data = JSON.parse(responseText)
      } catch {
        data = { message: responseText }
      }
    }
  }

  if (!response.ok) {
    let message = data?.message || data?.title

    if (!message && data?.errors) {
      if (Array.isArray(data.errors)) {
        message = data.errors.join(' ')
      } else {
        message = Object.values(data.errors).flat().join(' ')
      }
    }

    const error = new Error(
      message || `Invoice request failed (${response.status})`
    )

    error.status = response.status
    throw error
  }

  return data
}

export function calculateInvoiceTotal(items) {
  return Number(
    items.reduce((total, item) => {
      return total +
        Number(item.quantity || 0) * Number(item.unitPrice || 0)
    }, 0).toFixed(2)
  )
}

export function getInvoices() {
  return invoiceRequest()
}

export function getInvoiceById(id) {
  return invoiceRequest(`/${id}`)
}

export async function saveInvoice(invoice) {
  const invoiceData = {
    issueDate: invoice.issueDate,
    dueDate: invoice.dueDate,
    status: invoice.status || 'Draft',
    clientId: Number(invoice.clientId),
    projectId: invoice.projectId
      ? Number(invoice.projectId)
      : null,
    items: Array.isArray(invoice.items)
      ? invoice.items.map(item => ({
        description: item.description,
        quantity: Number(item.quantity),
        unitPrice: Number(item.unitPrice),
      }))
      : [],
  }

  if (invoice.id !== undefined && invoice.id !== null) {
    await invoiceRequest(`/${invoice.id}`, {
      method: 'PUT',
      body: JSON.stringify(invoiceData),
    })

    return getInvoiceById(invoice.id)
  }

  return invoiceRequest('', {
    method: 'POST',
    body: JSON.stringify(invoiceData),
  })
}

export function deleteInvoice(id) {
  return invoiceRequest(`/${id}`, {
    method: 'DELETE',
  })
}
