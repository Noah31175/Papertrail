<script setup>
  import { ref, computed, onMounted } from 'vue'

  import AppSidebar from '../components/AppSidebar.vue'
  import AppHeader from '../components/AppHeader.vue'

  import {
    getInvoices,
    deleteInvoice,
  } from '../services/invoiceService'

  import { getClients } from '../services/clientService'
  import { getProjects } from '../services/projectService'

  const invoices = ref([])
  const clients = ref([])
  const projects = ref([])

  const searchQuery = ref('')
  const selectedStatus = ref('All')

  const isLoading = ref(true)
  const errorMessage = ref('')

  async function loadData() {
    isLoading.value = true
    errorMessage.value = ''

    try {
      const [invoiceData, clientData, projectData] = await Promise.all([
        getInvoices(),
        getClients(),
        getProjects(),
      ])

      invoices.value = invoiceData
      clients.value = clientData
      projects.value = projectData
    } catch (error) {
      errorMessage.value = error instanceof Error
        ? error.message
        : 'Could not load invoices.'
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

  function getProjectName(projectId) {
    const project = projects.value.find(
      project => String(project.id) === String(projectId)
    )

    return project ? project.name : 'No Project'
  }

  function formatDate(date) {
    if (!date) return 'Not set'

    const [year, month, day] = date.slice(0, 10).split('-').map(Number)

    return new Date(year, month - 1, day).toLocaleDateString()
  }

  const filteredInvoices = computed(() => {
    const query = searchQuery.value.toLowerCase().trim()

    return invoices.value.filter(invoice => {
      const clientName = getClientName(invoice.clientId).toLowerCase()
      const invoiceNumber = invoice.invoiceNumber.toLowerCase()
      const projectName = getProjectName(invoice.projectId).toLowerCase()

      const matchesSearch =
        invoiceNumber.includes(query) ||
        clientName.includes(query) ||
        projectName.includes(query)

      const matchesStatus =
        selectedStatus.value === 'All' ||
        invoice.status === selectedStatus.value

      return matchesSearch && matchesStatus
    })
  })

  const totalInvoiced = computed(() =>
    invoices.value.reduce(
      (total, invoice) => total + Number(invoice.total || 0),
      0
    )
  )

  const totalOutstanding = computed(() =>
    invoices.value
      .filter(invoice => ['Unpaid', 'Overdue'].includes(invoice.status))
      .reduce((total, invoice) => total + Number(invoice.total || 0), 0)
  )

  const totalPaid = computed(() =>
    invoices.value
      .filter(invoice => invoice.status === 'Paid')
      .reduce((total, invoice) => total + Number(invoice.total || 0), 0)
  )

  function formatCurrency(amount) {
    return Number(amount || 0).toLocaleString('en-US', {
      style: 'currency',
      currency: 'USD',
    })
  }

  /**
   * @param {{ id: number, invoiceNumber: string }} invoice
   */
  async function handleDeleteInvoice(invoice) {
    const confirmed = window.confirm(
      `Are you sure you want to delete ${invoice.invoiceNumber}?`
    )

    if (!confirmed) return

    errorMessage.value = ''

    try {
      await deleteInvoice(invoice.id)
      invoices.value = await getInvoices()
    } catch (error) {
      errorMessage.value = error instanceof Error
        ? error.message
        : 'Could not delete invoice.'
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
            <h1>Invoices</h1>
            <p>Create and manage your client invoices.</p>
          </div>
          <RouterLink to="/invoices/new" class="add-client-button">
            + Create Invoice
          </RouterLink>
        </div>
        <div v-if="isLoading" class="content-card">
          <p>Loading invoices...</p>
        </div>
        <div v-else-if="errorMessage" class="content-card">
          <p>{{ errorMessage }}</p>
          <button class="form-primary-button" @click="loadData">
            Try Again
          </button>
        </div>
        <div class="summary-grid">
          <div class="summary-card">
            <div class="card-top">
              <span>Total Invoices</span>
              <div class="card-icon teal">▤</div>
            </div>
            <h2>{{ invoices.length }}</h2>
            <p class="card-subtitle">All created invoices</p>
          </div>
          <div class="summary-card">
            <div class="card-top">
              <span>Total Invoiced</span>
              <div class="card-icon blue">$</div>
            </div>
            <h2>{{ formatCurrency(totalInvoiced) }}</h2>
            <p class="card-subtitle">Total invoice value</p>
          </div>
          <div class="summary-card">
            <div class="card-top">
              <span>Outstanding</span>
              <div class="card-icon purple">◷</div>
            </div>
            <h2>{{ formatCurrency(totalOutstanding) }}</h2>
            <p class="card-subtitle">Unpaid and overdue invoices</p>
          </div>
          <div class="summary-card">
            <div class="card-top">
              <span>Total Paid</span>
              <div class="card-icon green">✓</div>
            </div>
            <h2>{{ formatCurrency(totalPaid) }}</h2>
            <p class="card-subtitle">Paid invoice value</p>
          </div>
        </div>
        <div class="content-card invoice-card">
          <div class="client-toolbar">
            <div>
              <h2>All Invoices</h2>
              <p>View and manage your invoices.</p>
            </div>
            <div class="project-filters">
              <input v-model="searchQuery"
                     class="client-search"
                     type="text"
                     placeholder="Search invoices..." />
              <select v-model="selectedStatus"
                      class="project-filter">
                <option>All</option>
                <option>Draft</option>
                <option>Unpaid</option>
                <option>Paid</option>
                <option>Overdue</option>
              </select>
            </div>
          </div>
          <div class="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Invoice #</th>
                  <th>Client</th>
                  <th>Project</th>
                  <th>Issue Date</th>
                  <th>Due Date</th>
                  <th>Total</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="invoice in filteredInvoices"
                    :key="invoice.id">
                  <td class="client-name">
                    {{ invoice.invoiceNumber }}
                  </td>
                  <td>{{ getClientName(invoice.clientId) }}</td>
                  <td>{{ getProjectName(invoice.projectId) }}</td>
                  <td>{{ formatDate(invoice.issueDate) }}</td>
                  <td>{{ formatDate(invoice.dueDate) }}</td>
                  <td class="amount">{{ formatCurrency(invoice.total) }}</td>
                  <td>
                    <span class="invoice-status"
                          :class="invoice.status.toLowerCase()">
                      {{ invoice.status }}
                    </span>
                  </td>
                  <td>
                    <div class="invoice-actions">
                      <RouterLink :to="`/invoices/${invoice.id}`"
                                  class="edit-client-link">
                        View
                      </RouterLink>
                      <RouterLink :to="`/invoices/${invoice.id}/edit`"
                                  class="edit-client-link">
                        Edit
                      </RouterLink>
                      <button class="delete-client-button"
                              @click="handleDeleteInvoice(invoice)">
                        Delete
                      </button>
                    </div>
                  </td>
                </tr>
                <tr v-if="filteredInvoices.length === 0">
                  <td colspan="8" class="no-clients">
                    No invoices found.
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
