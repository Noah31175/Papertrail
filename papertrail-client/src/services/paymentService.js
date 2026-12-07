const STORAGE_KEY = 'papertrail-payments'

const samplePayments = [
  {
    id: 1,
    invoiceId: 2,
    amount: 650,
    paymentDate: '2026-11-15',
    paymentMethod: 'Bank Transfer',
    notes: 'Full invoice payment',
  },
]

export function getPayments() {
  const savedPayments = localStorage.getItem(STORAGE_KEY)

  if (savedPayments) {
    try {
      const payments = JSON.parse(savedPayments)

      if (Array.isArray(payments)) {
        return payments
      }
    } catch (error) {
      console.error('Could not load payments:', error)
    }
  }

  localStorage.setItem(STORAGE_KEY, JSON.stringify(samplePayments))

  return [...samplePayments]
}

export function getPaymentsByInvoiceId(invoiceId) {
  return getPayments().filter(
    payment => String(payment.invoiceId) === String(invoiceId)
  )
}

export function getTotalPaid(invoiceId) {
  return getPaymentsByInvoiceId(invoiceId).reduce(
    (total, payment) => total + Number(payment.amount || 0),
    0
  )
}

export function getInvoiceBalance(invoice) {
  if (!invoice) return 0

  const balance = Number(invoice.total || 0) - getTotalPaid(invoice.id)

  return Math.max(Number(balance.toFixed(2)), 0)
}

export function savePayment(payment) {
  const payments = getPayments()

  const amount = Number(payment.amount)

  if (!Number.isFinite(amount) || amount <= 0) {
    throw new Error('Payment amount must be greater than zero.')
  }

  const updatedPayment = {
    ...payment,
    invoiceId: Number(payment.invoiceId),
    amount: Number(amount.toFixed(2)),
  }

  if (payment.id !== undefined && payment.id !== null) {
    const index = payments.findIndex(
      existingPayment => String(existingPayment.id) === String(payment.id)
    )

    if (index !== -1) {
      payments[index] = {
        ...payments[index],
        ...updatedPayment,
      }

      localStorage.setItem(STORAGE_KEY, JSON.stringify(payments))

      return payments[index]
    }
  }

  const newId = payments.length > 0
    ? Math.max(...payments.map(payment => Number(payment.id) || 0)) + 1
    : 1

  const newPayment = {
    ...updatedPayment,
    id: newId,
  }

  payments.push(newPayment)

  localStorage.setItem(STORAGE_KEY, JSON.stringify(payments))

  return newPayment
}

export function deletePayment(id) {
  const payments = getPayments()

  const updatedPayments = payments.filter(
    payment => String(payment.id) !== String(id)
  )

  localStorage.setItem(STORAGE_KEY, JSON.stringify(updatedPayments))
}
