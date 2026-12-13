<script setup>
  import { ref, computed, onMounted } from 'vue'

  import AppSidebar from '../components/AppSidebar.vue'
  import AppHeader from '../components/AppHeader.vue'

  import {
    getPayments,
    savePayment,
    deletePayment,
    getInvoiceBalance,
  } from '../services/paymentService'

  import { getInvoices } from '../services/invoiceService'
  import { getClients } from '../services/clientService'

  const payments = ref([])
  const invoices = ref([])
  const clients = ref([])

  const isLoading = ref(true)
  const isSaving = ref(false)
  const loadError = ref('')
  const errorMessage = ref('')

  function getToday() {
    const today = new Date()
    const year = today.getFullYear()
    const month = String(today.getMonth() + 1).padStart(2, '0')
    const day = String(today.getDate()).padStart(2, '0')

    return `${year}-${month}-${day}`
  }

  function emptyPaymentForm() {
    return {
      invoiceId: '',
      amount: '',
      paymentDate: getToday(),
      paymentMethod: 'Bank Transfer',
      notes: '',
    }
  }

  const paymentForm = ref(emptyPaymentForm())

  async function loadData() {
    isLoading.value = true
    loadError.value = ''

    try {
      const [paymentData, invoiceData, clientData] = await Promise.all([
        getPayments(),
        getInvoices(),
        getClients(),
      ])

      payments.value = paymentData
      invoices.value = invoiceData
      clients.value = clientData
    } catch (error) {
      errorMessage.value = error instanceof Error
        ? error.message
        : 'Could not load payment information.'
    } finally {
      isLoading.value = false
    }
  }

  onMounted(loadData)

  function getClientName(clientId) {
    const client = clients.value.find(
      client => String(client.id) === String(clientId)
    )

    return client ? client.name : 'Unknown Client'
  }

  const selectedInvoice = computed(() =>
    invoices.value.find(
      invoice => String(invoice.id) === String(paymentForm.value.invoiceId)
    ) || null
  )

  const selectedBalance = computed(() =>
    selectedInvoice.value
      ? getInvoiceBalance(selectedInvoice.value, payments.value)
      : 0
  )

  const availableInvoices = computed(() =>
    invoices.value.filter(invoice =>
      invoice.status !== 'Draft' &&
      getInvoiceBalance(invoice, payments.value) > 0
    )
  )

  const totalReceived = computed(() =>
    payments.value.reduce(
      (total, payment) => total + Number(payment.amount || 0),
      0
    )
  )

  const totalOutstanding = computed(() =>
    invoices.value
      .filter(invoice => invoice.status !== 'Draft')
      .reduce(
        (total, invoice) =>
          total + getInvoiceBalance(invoice, payments.value),
        0
      )
  )

  function formatCurrency(amount) {
    return Number(amount || 0).toLocaleString('en-US', {
      style: 'currency',
      currency: 'USD',
    })
  }

  function formatDate(date) {
    if (!date) return 'Not provided'

    const [year, month, day] = date.slice(0, 10).split('-').map(Number)

    return new Date(year, month - 1, day).toLocaleDateString()
  }

  function getInvoiceNumber(invoiceId) {
    const invoice = invoices.value.find(
      invoice => String(invoice.id) === String(invoiceId)
    )

    return invoice ? invoice.invoiceNumber : 'Unknown Invoice'
  }

  async function handleSubmit() {
    const invoice = selectedInvoice.value
    const amount = Number(paymentForm.value.amount)

    errorMessage.value = ''

    if (!invoice) {
      errorMessage.value = 'Please select an invoice.'
      return
    }

    if (!Number.isFinite(amount) || amount <= 0) {
      errorMessage.value = 'Please enter a valid payment amount.'
      return
    }

    if (amount > selectedBalance.value + 0.001) {
      errorMessage.value =
        'Payment cannot exceed the remaining invoice balance.'
      return
    }

    if (!paymentForm.value.paymentDate) {
      errorMessage.value = 'Please enter a payment date.'
      return
    }

    isSaving.value = true

    try {
      await savePayment({
        ...paymentForm.value,
        invoiceId: Number(invoice.id),
        amount,
      })

      const [paymentData, invoiceData] = await Promise.all([
        getPayments(),
        getInvoices(),
      ])

      payments.value = paymentData
      invoices.value = invoiceData

      paymentForm.value = emptyPaymentForm()

      window.alert('Payment recorded successfully.')
    } catch (error) {
      errorMessage.value = error instanceof Error
        ? error.message
        : 'Could not save the payment.'
    } finally {
      isSaving.value = false
    }
  }

  /**
   * @param {{ id: number, invoiceId: number }} payment
   */
  async function handleDeletePayment(payment) {
    const confirmed = window.confirm(
      'Are you sure you want to delete this payment?'
    )

    if (!confirmed) return

    errorMessage.value = ''

    try {
      await deletePayment(payment.id)

      const [paymentData, invoiceData] = await Promise.all([
        getPayments(),
        getInvoices(),
      ])

      payments.value = paymentData
      invoices.value = invoiceData
    } catch (error) {
      errorMessage.value = error instanceof Error
        ? error.message
        : 'Could not delete the payment.'
    }
  }
</script>

<template>
  <div class="app-layout">
    <AppSidebar />
    <main class="main-content">
      <AppHeader />
      <section class="dashboard">
        <div class="page-heading">
          <div>
            <h1>Payments</h1>
            <p>Record payments and monitor outstanding balances.</p>
          </div>
        </div>
        <div v-if="isLoading" class="content-card">
          <p>Loading payments...</p>
        </div>

        <div v-if="loadError" class="content-card">
          <p>{{ loadError }}</p>
          <button class="form-primary-button" @click="loadData">
            Try Again
          </button>
        </div>

        <div v-if="errorMessage" class="content-card">
          <p>{{ errorMessage }}</p>
        </div>
        <div class="summary-grid payment-summary-grid">
          <div class="summary-card">
            <div class="card-top">
              <span>Total Received</span>
              <div class="card-icon green">$</div>
            </div>
            <h2>{{ formatCurrency(totalReceived) }}</h2>
            <p class="card-subtitle">All recorded payments</p>
          </div>
          <div class="summary-card">
            <div class="card-top">
              <span>Outstanding Balance</span>
              <div class="card-icon purple">◷</div>
            </div>
            <h2>{{ formatCurrency(totalOutstanding) }}</h2>
            <p class="card-subtitle">Remaining invoice balances</p>
          </div>
          <div class="summary-card">
            <div class="card-top">
              <span>Payments Recorded</span>
              <div class="card-icon blue">▤</div>
            </div>
            <h2>{{ payments.length }}</h2>
            <p class="card-subtitle">Total payment records</p>
          </div>
        </div>
        <div class="content-card payment-form-card">
          <h2>Record a Payment</h2>
          <p class="form-description">
            Select an outstanding invoice and enter the payment received.
          </p>
          <form @submit.prevent="handleSubmit">
            <div class="client-form-grid">
              <div class="form-field full-width">
                <label for="invoiceId">Invoice *</label>
                <select id="invoiceId"
                        v-model="paymentForm.invoiceId"
                        required>
                  <option value="" disabled>Select an invoice</option>
                  <option v-for="invoice in availableInvoices"
                          :key="invoice.id"
                          :value="String(invoice.id)">
                    {{ invoice.invoiceNumber }} -
                    {{ getClientName(invoice.clientId) }} -
                    {{ formatCurrency(getInvoiceBalance(invoice)) }} remaining
                  </option>
                </select>
              </div>
              <div v-if="selectedInvoice"
                   class="selected-invoice-balance full-width">
                <span>Remaining invoice balance</span>
                <strong>{{ formatCurrency(selectedBalance) }}</strong>
              </div>
              <div class="form-field">
                <label for="amount">Payment Amount *</label>
                <input id="amount"
                       v-model.number="paymentForm.amount"
                       type="number"
                       min="0.01"
                       :max="selectedBalance"
                       step="0.01"
                       placeholder="0.00"
                       required />
              </div>
              <div class="form-field">
                <label for="paymentDate">Payment Date *</label>
                <input id="paymentDate"
                       v-model="paymentForm.paymentDate"
                       type="date"
                       :max="getToday()"
                       required />
              </div>
              <div class="form-field">
                <label for="paymentMethod">Payment Method</label>
                <select id="paymentMethod"
                        v-model="paymentForm.paymentMethod">
                  <option>Bank Transfer</option>
                  <option>Cash</option>
                  <option>Check</option>
                  <option>Other</option>
                </select>
              </div>
              <div class="form-field">
                <label for="notes">Notes</label>
                <input id="notes"
                       v-model.trim="paymentForm.notes"
                       type="text"
                       placeholder="Optional payment notes" />
              </div>
            </div>
            <div class="form-actions">
              <button type="submit"
                      class="form-primary-button"
                      :disabled="isSaving">
                {{ isSaving ? 'Recording...' : 'Record Payment' }}
              </button>
            </div>
          </form>
        </div>
        <div class="content-card payment-history-card">
          <div class="section-heading">
            <div>
              <h2>Payment History</h2>
              <p>View all recorded client payments.</p>
            </div>
          </div>
          <div class="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Invoice</th>
                  <th>Client</th>
                  <th>Payment Date</th>
                  <th>Payment Method</th>
                  <th>Amount</th>
                  <th>Notes</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="payment in payments"
                    :key="payment.id">
                  <td class="client-name">
                    {{ getInvoiceNumber(payment.invoiceId) }}
                  </td>
                  <td>
                    {{
                      getClientName(
                        invoices.find(
                          invoice => String(invoice.id) === String(payment.invoiceId)
                        )?.clientId
                      )
                    }}
                  </td>
                  <td>{{ formatDate(payment.paymentDate) }}</td>
                  <td>{{ payment.paymentMethod }}</td>
                  <td class="amount">{{ formatCurrency(payment.amount) }}</td>
                  <td>{{ payment.notes || '—' }}</td>
                  <td>
                    <button class="delete-client-button"
                            @click="handleDeletePayment(payment)">
                      Delete
                    </button>
                  </td>
                </tr>
                <tr v-if="payments.length === 0">
                  <td colspan="7" class="no-clients">
                    No payments have been recorded yet.
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </section>
    </main>
  </div>
</template>
