import { API_BASE_URL } from './apiConfig'
const API_URL = API_BASE_URL + '/api/payments'

async function paymentRequest(url = '', options = {}) {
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
      message || `Payment request failed (${response.status})`
    )

    error.status = response.status
    throw error
  }

  return data
}

export function getPayments() {
  return paymentRequest()
}

export function getPaymentsByInvoiceId(invoiceId, payments = []) {
  return payments.filter(
    payment => String(payment.invoiceId) === String(invoiceId)
  )
}

export function getTotalPaid(invoiceId, payments = []) {
  return getPaymentsByInvoiceId(invoiceId, payments).reduce(
    (total, payment) => total + Number(payment.amount || 0),
    0
  )
}

export function getInvoiceBalance(invoice, payments = []) {
  if (!invoice) return 0

  const balance = Number(invoice.total || 0) -
    getTotalPaid(invoice.id, payments)

  return Math.max(Number(balance.toFixed(2)), 0)
}

export function savePayment(payment) {
  return paymentRequest('', {
    method: 'POST',
    body: JSON.stringify({
      invoiceId: Number(payment.invoiceId),
      amount: Number(payment.amount),
      paymentDate: payment.paymentDate,
      paymentMethod: payment.paymentMethod || null,
      notes: payment.notes || null,
    }),
  })
}

export function deletePayment(id) {
  return paymentRequest(`/${id}`, {
    method: 'DELETE',
  })
}
