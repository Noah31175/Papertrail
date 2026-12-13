<script setup>
  import { ref, computed, onMounted } from 'vue'

  import AppSidebar from '../components/AppSidebar.vue'
  import AppHeader from '../components/AppHeader.vue'

  import { getInvoices } from '../services/invoiceService'
  import { getClients } from '../services/clientService'
  import { getProjects } from '../services/projectService'
  import { getPayments } from '../services/paymentService'

  const invoices = ref([])
  const clients = ref([])
  const projects = ref([])
  const payments = ref([])

  const isLoading = ref(true)
  const errorMessage = ref('')

  async function loadDashboard() {
      isLoading.value = true
      errorMessage.value = ''

      try {
        const [invoiceData, clientData, projectData, paymentData] =
          await Promise.all([
            getInvoices(),
            getClients(),
            getProjects(),
            getPayments(),
          ])

        invoices.value = invoiceData
        clients.value = clientData
        projects.value = projectData
        payments.value = paymentData
      } catch (error) {
        errorMessage.value = error instanceof Error
          ? error.message
          : 'Could not load dashboard data.'
      } finally {
        isLoading.value = false
      }
  }

  onMounted(loadDashboard)

  const totalEarnings = computed(() =>
      payments.value.reduce(
        (total, payment) => total + Number(payment.amount || 0),
        0
      )
  )

  const currentProjects = computed(() =>
      projects.value.filter(project => project.status === 'In Progress').length
  )

  const pendingProjects = computed(() =>
      projects.value.filter(project => project.status === 'Pending').length
  )

  const completedProjects = computed(() =>
      projects.value.filter(project => project.status === 'Completed').length
  )

  function getClientName(clientId) {
      const client = clients.value.find(
        client => String(client.id) === String(clientId)
      )

      return client ? client.name : 'Unknown Client'
  }

  function getProjectName(projectId) {
      if (!projectId) return 'No Project'

      const project = projects.value.find(
        project => String(project.id) === String(projectId)
      )

      return project ? project.name : 'Unknown Project'
  }

  function formatCurrency(amount) {
      return Number(amount || 0).toLocaleString('en-US', {
        style: 'currency',
        currency: 'USD',
      })
  }

  function formatDate(date) {
      if (!date) return 'Not provided'

      const [year, month, day] = date.slice(0, 10).split('-').map(Number)

      return new Date(year, month - 1, day).toLocaleDateString('en-US', {
        month: 'short',
        day: 'numeric',
        year: 'numeric',
      })
  }

  const recentInvoices = computed(() =>
      [...invoices.value]
        .sort((a, b) =>
          new Date(b.issueDate).getTime() - new Date(a.issueDate).getTime()
        )
        .slice(0, 5)
  )

  // Calculate payments received during each of the last eight months.
  const monthlyEarnings = computed(() => {
      const today = new Date()

      return Array.from({ length: 8 }, (_, index) => {
        const date = new Date(
          today.getFullYear(),
          today.getMonth() - (7 - index),
          1
        )

        const key = `${date.getFullYear()}-${String(
          date.getMonth() + 1
        ).padStart(2, '0')}`

        const total = payments.value.reduce((sum, payment) => {
          const paymentMonth = payment.paymentDate?.slice(0, 7)

          return sum + (
            paymentMonth === key ? Number(payment.amount || 0) : 0
          )
        }, 0)

        return {
          key,
          label: date.toLocaleDateString('en-US', { month: 'short' }),
          total,
        }
      })
  })

  const chartAxisStep = computed(() => {
      const maximum = Math.max(
        ...monthlyEarnings.value.map(month => month.total),
        0
      )

      return maximum > 0 ? Math.ceil(maximum / 3 / 100) * 100 : 1000
  })

  const chartBars = computed(() => {
      const axisMaximum = chartAxisStep.value * 3

      return monthlyEarnings.value.map(month => ({
        ...month,
        height: (month.total / axisMaximum) * 100,
      }))
  })

  const chartAxisLabels = computed(() => [
      chartAxisStep.value * 3,
      chartAxisStep.value * 2,
      chartAxisStep.value,
      0,
  ])
</script>

<template>
  <div class="app-layout">
    <AppSidebar />
    <main class="main-content">
      <AppHeader />
      <section class="dashboard">
        <div class="page-heading">
          <div>
            <h1>Dashboard</h1>
            <p>Here's an overview of your business.</p>
          </div>
          <span class="today-label">Papertrail Overview</span>
        </div>
        <div v-if="isLoading" class="content-card">
          <p>Loading dashboard...</p>
        </div>
        <div v-else-if="errorMessage" class="content-card">
          <p>{{ errorMessage }}</p>
          <button class="form-primary-button" @click="loadDashboard">
            Try Again
          </button>
        </div>
        <template v-else>
          <div class="summary-grid">
            <div class="summary-card">
              <div class="card-top">
                <span>Total Earnings</span>
                <div class="card-icon teal">＄</div>
              </div>
              <h2>{{ formatCurrency(totalEarnings) }}</h2>
              <p class="card-subtitle">Total payments received</p>
            </div>
            <div class="summary-card">
              <div class="card-top">
                <span>Current Projects</span>
                <div class="card-icon blue">▤</div>
              </div>
              <h2>{{ currentProjects }}</h2>
              <p class="card-subtitle">Projects being worked on</p>
            </div>
            <div class="summary-card">
              <div class="card-top">
                <span>Pending Projects</span>
                <div class="card-icon purple">◷</div>
              </div>
              <h2>{{ pendingProjects }}</h2>
              <p class="card-subtitle">Waiting to be started</p>
            </div>
            <div class="summary-card">
              <div class="card-top">
                <span>Completed Projects</span>
                <div class="card-icon green">✓</div>
              </div>
              <h2>{{ completedProjects }}</h2>
              <p class="card-subtitle">Successfully finished</p>
            </div>
          </div>
          <div class="middle-grid">
            <div class="content-card earnings-card">
              <div class="section-heading">
                <div>
                  <h2>Earnings Overview</h2>
                  <p>Payments received over the last eight months</p>
                </div>
              </div>
              <div class="chart">
                <div class="chart-labels">
                  <span v-for="amount in chartAxisLabels" :key="amount">
                    {{ formatCurrency(amount) }}
                  </span>
                </div>
                <div class="chart-area">
                  <div class="grid-line line-one"></div>
                  <div class="grid-line line-two"></div>
                  <div class="grid-line line-three"></div>
                  <div class="grid-line line-four"></div>
                  <div class="chart-bars">
                    <div v-for="month in chartBars"
                         :key="month.key"
                         class="bar-column">
                      <div class="bar"
                           :style="{ height: `${month.height}%` }"
                           :title="`${month.label}: ${formatCurrency(month.total)}`"></div>
                    </div>
                  </div>
                </div>
              </div>
              <div class="chart-months">
                <span v-for="month in chartBars" :key="month.key">
                  {{ month.label }}
                </span>
              </div>
            </div>
            <div class="content-card quick-actions">
              <h2>Quick Actions</h2>
              <p>Get things done quickly.</p>
              <RouterLink to="/invoices/new" class="primary-button">
                ＋ Add Invoice
              </RouterLink>
              <RouterLink to="/clients/new" class="secondary-button">
                ＋ Add Client
              </RouterLink>
            </div>
          </div>
          <div class="content-card invoice-card">
            <div class="section-heading">
              <div>
                <h2>Recent Invoices</h2>
                <p>Keep track of your latest work.</p>
              </div>
              <RouterLink to="/invoices" class="view-all">
                View All →
              </RouterLink>
            </div>
            <div class="table-wrapper">
              <table>
                <thead>
                  <tr>
                    <th>Invoice #</th>
                    <th>Project</th>
                    <th>Client</th>
                    <th>Total</th>
                    <th>Deadline</th>
                    <th>Status</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="invoice in recentInvoices"
                      :key="invoice.id">
                    <td class="client-name">
                      <RouterLink :to="`/invoices/${invoice.id}`"
                                  class="edit-client-link">
                        {{ invoice.invoiceNumber }}
                      </RouterLink>
                    </td>
                    <td>{{ getProjectName(invoice.projectId) }}</td>
                    <td>{{ getClientName(invoice.clientId) }}</td>
                    <td class="amount">
                      {{ formatCurrency(invoice.total) }}
                    </td>
                    <td>{{ formatDate(invoice.dueDate) }}</td>
                    <td>
                      <span class="invoice-status"
                            :class="invoice.status.toLowerCase()">
                        {{ invoice.status }}
                      </span>
                    </td>
                  </tr>
                  <tr v-if="recentInvoices.length === 0">
                    <td colspan="6" class="no-clients">
                      No invoices have been created yet.
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </template>
      </section>
    </main>
  </div>
</template>
