<script setup>
import { ref, watch, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'

import AppSidebar from '../components/AppSidebar.vue'
import AppHeader from '../components/AppHeader.vue'

import { getInvoiceById } from '../services/invoiceService'
import { getClients } from '../services/clientService'
import { getProjects } from '../services/projectService'

const route = useRoute()
const router = useRouter()

const invoice = ref(null)
const clients = ref([])
const projects = ref([])

const isLoading = ref(true)
const errorMessage = ref('')

async function loadInvoice(id) {
    isLoading.value = true
    errorMessage.value = ''
    invoice.value = null

    try {
      const [invoiceData, clientData, projectData] = await Promise.all([
        getInvoiceById(id),
        getClients(),
        getProjects(),
      ])

      invoice.value = invoiceData
      clients.value = clientData
      projects.value = projectData
    } catch (error) {
      if (error.status !== 404) {
        errorMessage.value =
          errorMessage.value = error instanceof Error
            ? error.message
            : 'Could not load invoice details.'
      }
    } finally {
      isLoading.value = false
    }
}

watch(
    () => route.params.id,
    id => loadInvoice(id),
    { immediate: true }
)

const client = computed(() => {
    if (!invoice.value) return null

    return clients.value.find(
      item => String(item.id) === String(invoice.value.clientId)
    ) || null
})

const project = computed(() => {
    if (!invoice.value || !invoice.value.projectId) return null

    return projects.value.find(
      item => String(item.id) === String(invoice.value.projectId)
    ) || null
})

function formatDate(date) {
    if (!date) return 'Not provided'

    const [year, month, day] = date.slice(0, 10).split('-').map(Number)

    return new Date(year, month - 1, day).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    })
}

function formatCurrency(amount) {
    return Number(amount || 0).toLocaleString('en-US', {
      style: 'currency',
      currency: 'USD',
    })
}

function getItemTotal(item) {
    return Number(item.quantity || 0) * Number(item.unitPrice || 0)
}

function printInvoice() {
    window.print()
}

function goBack() {
    router.push('/invoices')
}
</script>

<template>
  <div class="app-layout">
    <AppSidebar />
    <main class="main-content">
      <AppHeader />
      <section class="dashboard">
        <div class="page-heading invoice-detail-actions">
          <div>
            <h1>Invoice Details</h1>
            <p>Review and print invoice information.</p>
          </div>
          <div class="invoice-detail-buttons">
            <button class="form-secondary-button"
                    @click="goBack">
              Back
            </button>
            <button v-if="invoice"
                    class="form-primary-button"
                    @click="printInvoice">
              Print Invoice
            </button>
          </div>
        </div>
        <div v-if="isLoading" class="content-card">
          <p>Loading invoice details...</p>
        </div>

        <div v-else-if="errorMessage" class="content-card">
          <p>{{ errorMessage }}</p>
          <button class="form-secondary-button" @click="loadInvoice(route.params.id)">
            Try Again
          </button>
        </div>
        <div v-else-if="!invoice" class="content-card">
          <h2>Invoice not found</h2>
          <p>The requested invoice could not be found.</p>
          <button class="form-secondary-button" @click="goBack">
            Back to Invoices
          </button>
        </div>
        <div v-else class="content-card invoice-document">
          <div class="invoice-document-header">
            <div>
              <h2>INVOICE</h2>
              <p>{{ invoice.invoiceNumber }}</p>
            </div>
            <span class="invoice-status"
                  :class="invoice.status.toLowerCase()">
              {{ invoice.status }}
            </span>
          </div>
          <div class="invoice-info-grid">
            <div>
              <h3>Bill To</h3>
              <p class="invoice-client-name">
                {{ client ? client.name : 'Unknown Client' }}
              </p>
              <p v-if="client?.company && client.company !== client.name">
                {{ client.company }}
              </p>
              <p v-if="client?.email">
                {{ client.email }}
              </p>
              <p v-if="client?.phone">
                {{ client.phone }}
              </p>
              <p v-if="client?.address">
                {{ client.address }}
              </p>
              <p v-if="client?.city || client?.state || client?.postalCode">
                {{ [client?.city, client?.state, client?.postalCode].filter(Boolean).join(', ') }}
              </p>
            </div>
            <div class="invoice-date-details">
              <div>
                <span>Invoice Number</span>
                <strong>{{ invoice.invoiceNumber }}</strong>
              </div>
              <div>
                <span>Issue Date</span>
                <strong>{{ formatDate(invoice.issueDate) }}</strong>
              </div>
              <div>
                <span>Due Date</span>
                <strong>{{ formatDate(invoice.dueDate) }}</strong>
              </div>
              <div v-if="project">
                <span>Project</span>
                <strong>{{ project.name }}</strong>
              </div>
            </div>
          </div>
          <div class="table-wrapper invoice-details-table">
            <table>
              <thead>
                <tr>
                  <th>Description</th>
                  <th>Quantity</th>
                  <th>Unit Price</th>
                  <th>Amount</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="(item, index) in invoice.items"
                    :key="index">
                  <td>{{ item.description }}</td>
                  <td>{{ item.quantity }}</td>
                  <td>{{ formatCurrency(item.unitPrice) }}</td>
                  <td class="amount">
                    {{ formatCurrency(getItemTotal(item)) }}
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
          <div class="invoice-final-total">
            <span>Invoice Total</span>
            <strong>{{ formatCurrency(invoice.total) }}</strong>
          </div>
          <div class="invoice-payment-note">
            <h3>Payment Information</h3>
            <p>
              Please contact your service provider for payment arrangements
              or questions about this invoice.
            </p>
          </div>
          <div class="invoice-footer">
            <p>Thank you for your business!</p>
            <span>Created with Papertrail</span>
          </div>
        </div>
      </section>
    </main>
  </div>
</template>
