<script setup>
  import { ref, computed, watch } from 'vue'
  import { useRoute, useRouter } from 'vue-router'

  import AppSidebar from '../components/AppSidebar.vue'
  import AppHeader from '../components/AppHeader.vue'

  import {
      getInvoiceById,
      saveInvoice,
      calculateInvoiceTotal,
  } from '../services/invoiceService'

  import { getClients } from '../services/clientService'
  import { getProjects } from '../services/projectService'

  const route = useRoute()
  const router = useRouter()

  const clients = ref([])
  const projects = ref([])

  const invoiceNotFound = ref(false)
  const currentInvoiceNumber = ref('')

  const isLoading = ref(true)
  const isSaving = ref(false)
  const loadError = ref('')
  const errorMessage = ref('')

  function toInputDate(date) {
      const year = date.getFullYear()
      const month = String(date.getMonth() + 1).padStart(2, '0')
      const day = String(date.getDate()).padStart(2, '0')

      return `${year}-${month}-${day}`
  }

  function emptyForm() {
      const today = new Date()

      const dueDate = new Date()
      dueDate.setDate(dueDate.getDate() + 14)

      return {
        clientId: '',
        projectId: '',
        issueDate: toInputDate(today),
        dueDate: toInputDate(dueDate),
        status: 'Draft',
        items: [
          {
            description: '',
            quantity: 1,
            unitPrice: 0,
          },
        ],
      }
  }

  const form = ref(emptyForm())

  const isEditing = computed(() => Boolean(route.params.id))

  const pageTitle = computed(() =>
      isEditing.value ? 'Edit Invoice' : 'Create Invoice'
  )

  const availableProjects = computed(() => {
      if (!form.value.clientId) return []

      return projects.value.filter(
        project => String(project.clientId) === String(form.value.clientId)
      )
  })

  const invoiceTotal = computed(() =>
      calculateInvoiceTotal(form.value.items)
  )

  async function loadData(id = route.params.id) {
      isLoading.value = true
      loadError.value = ''
      errorMessage.value = ''
      invoiceNotFound.value = false
      currentInvoiceNumber.value = ''

      try {
        const [clientData, projectData, invoice] = await Promise.all([
          getClients(),
          getProjects(),
          id ? getInvoiceById(id) : Promise.resolve(null),
        ])

        clients.value = clientData
        projects.value = projectData

        if (invoice) {
          currentInvoiceNumber.value = invoice.invoiceNumber

          form.value = {
            clientId: String(invoice.clientId),
            projectId: invoice.projectId
              ? String(invoice.projectId)
              : '',
            issueDate: invoice.issueDate?.slice(0, 10) || '',
            dueDate: invoice.dueDate?.slice(0, 10) || '',
            status: invoice.status || 'Draft',
            items: Array.isArray(invoice.items) && invoice.items.length > 0
              ? invoice.items.map(item => ({
                  description: item.description,
                  quantity: item.quantity,
                  unitPrice: item.unitPrice,
                }))
              : [{ description: '', quantity: 1, unitPrice: 0 }],
          }
        } else {
          form.value = emptyForm()
        }
      } catch (error) {
        if (error.status === 404 && id) {
          invoiceNotFound.value = true
        } else {
          loadError.value =
            errorMessage.value = error instanceof Error
              ? error.message
              : 'Could not load invoice information.'
        }
      } finally {
        isLoading.value = false
      }
  }

  watch(
      () => route.params.id,
      id => loadData(id),
      { immediate: true }
  )

  function handleClientChange() {
      const projectStillAvailable = availableProjects.value.some(
        project => String(project.id) === String(form.value.projectId)
      )

      if (!projectStillAvailable) {
        form.value.projectId = ''
      }
  }

  function addItem() {
      form.value.items.push({
        description: '',
        quantity: 1,
        unitPrice: 0,
      })
  }

  /**
     * @param {number} index
     */
  function removeItem(index) {
      if (form.value.items.length > 1) {
        form.value.items.splice(index, 1)
      }
  }

  /**
     * @param {number} amount
     */
  function formatCurrency(amount) {
      return Number(amount || 0).toLocaleString('en-US', {
        style: 'currency',
        currency: 'USD',
      })
  }

  async function handleSubmit() {
      if (invoiceNotFound.value || clients.value.length === 0) return

      const validItems = form.value.items.filter(item =>
        item.description.trim() &&
        Number(item.quantity) > 0 &&
        Number(item.unitPrice) >= 0
      )

      if (!form.value.clientId || validItems.length === 0) {
        window.alert(
          'Please select a client and complete at least one invoice item.'
        )
        return
      }

      isSaving.value = true
      errorMessage.value = ''

      try {
        const invoiceToSave = {
          ...form.value,
          clientId: Number(form.value.clientId),
          projectId: form.value.projectId
            ? Number(form.value.projectId)
            : null,
          items: validItems,
          ...(isEditing.value
            ? {
                id: Number(route.params.id),
                invoiceNumber: currentInvoiceNumber.value,
              }
            : {}),
        }

        await saveInvoice(invoiceToSave)

        router.push('/invoices')
      } catch (error) {
        errorMessage.value = error instanceof Error
          ? error.message
          : 'Could not save invoice.'
      } finally {
        isSaving.value = false
      }
  }

  function cancelForm() {
      router.push('/invoices')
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
            <h1>{{ pageTitle }}</h1>
            <p>Create and manage invoices for your clients.</p>
          </div>
        </div>
        <div v-if="isLoading" class="content-card">
          <p>Loading invoice information...</p>
        </div>
        <div v-else-if="loadError" class="content-card">
          <p>{{ loadError }}</p>
          <button class="form-secondary-button" @click="loadData()">
            Try Again
          </button>
        </div>
        <div v-else-if="invoiceNotFound" class="content-card">
          <h2>Invoice not found</h2>
          <p>This invoice could not be found.</p>
          <button class="form-secondary-button" @click="cancelForm">
            Back to Invoices
          </button>
        </div>
        <div v-else-if="clients.length === 0" class="content-card">
          <h2>No clients available</h2>
          <p>You need to add a client before creating an invoice.</p>
          <RouterLink to="/clients/new" class="add-client-button">
            + Add Client
          </RouterLink>
        </div>
        <div v-else class="content-card invoice-form-card">
          <form @submit.prevent="handleSubmit">
            <p v-if="errorMessage" class="form-error">
              {{ errorMessage }}
            </p>
            <div class="invoice-form-section">
              <h2>Invoice Information</h2>
              <p class="form-description">
                Select the client and enter the invoice dates.
              </p>
              <div class="client-form-grid">
                <div class="form-field">
                  <label for="clientId">Client *</label>
                  <select id="clientId"
                          v-model="form.clientId"
                          @change="handleClientChange"
                          required>
                    <option value="" disabled>Select a client</option>
                    <option v-for="client in clients"
                            :key="client.id"
                            :value="String(client.id)">
                      {{ client.name }}
                    </option>
                  </select>
                </div>
                <div class="form-field">
                  <label for="projectId">Project (Optional)</label>
                  <select id="projectId"
                          v-model="form.projectId"
                          :disabled="!form.clientId || availableProjects.length === 0">
                    <option value="">No project selected</option>
                    <option v-for="project in availableProjects"
                            :key="project.id"
                            :value="String(project.id)">
                      {{ project.name }}
                    </option>
                  </select>
                </div>
                <div class="form-field">
                  <label for="issueDate">Issue Date *</label>
                  <input id="issueDate"
                         v-model="form.issueDate"
                         type="date"
                         required />
                </div>
                <div class="form-field">
                  <label for="dueDate">Due Date *</label>
                  <input id="dueDate"
                         v-model="form.dueDate"
                         type="date"
                         :min="form.issueDate"
                         required />
                </div>
                <div class="form-field">
                  <label for="status">Invoice Status *</label>
                  <select id="status" v-model="form.status" required>
                    <option value="Draft">Draft</option>
                    <option value="Unpaid">Unpaid</option>
                    <option value="Paid">Paid</option>
                    <option value="Overdue">Overdue</option>
                  </select>
                </div>
                <div v-if="isEditing" class="form-field">
                  <label>Invoice Number</label>
                  <input :value="currentInvoiceNumber" disabled />
                </div>
              </div>
            </div>
            <div class="invoice-form-section">
              <div class="invoice-items-heading">
                <div>
                  <h2>Invoice Items</h2>
                  <p class="form-description">
                    Add the services or work being billed.
                  </p>
                </div>
                <button type="button"
                        class="secondary-button add-item-button"
                        @click="addItem">
                  + Add Item
                </button>
              </div>
              <div class="invoice-line-items">
                <div v-for="(item, index) in form.items"
                     :key="index"
                     class="invoice-line-item">
                  <div class="form-field">
                    <label :for="`description-${index}`">
                      Description *
                    </label>
                    <input :id="`description-${index}`"
                           v-model.trim="item.description"
                           type="text"
                           placeholder="Service or work description"
                           required />
                  </div>
                  <div class="form-field">
                    <label :for="`quantity-${index}`">Quantity *</label>
                    <input :id="`quantity-${index}`"
                           v-model.number="item.quantity"
                           type="number"
                           min="0.01"
                           step="0.01"
                           required />
                  </div>
                  <div class="form-field">
                    <label :for="`price-${index}`">Unit Price *</label>
                    <input :id="`price-${index}`"
                           v-model.number="item.unitPrice"
                           type="number"
                           min="0"
                           step="0.01"
                           required />
                  </div>
                  <div class="line-item-total">
                    <span>Amount</span>
                    <strong>
                      {{ formatCurrency(item.quantity * item.unitPrice) }}
                    </strong>
                  </div>
                  <button type="button"
                          class="remove-item-button"
                          :disabled="form.items.length === 1"
                          @click="removeItem(index)">
                    Remove
                  </button>
                </div>
              </div>
            </div>
            <div class="invoice-total-section">
              <span>Invoice Total</span>
              <strong>{{ formatCurrency(invoiceTotal) }}</strong>
            </div>
            <div class="form-actions">
              <button type="button"
                      class="form-secondary-button"
                      @click="cancelForm">
                Cancel
              </button>
              <button type="submit"
                      class="form-primary-button"
                      :disabled="isSaving">
                      {{ isSaving ? 'Saving...' : (isEditing ? 'Save Changes' : 'Save Invoice') }}
              </button>
            </div>
          </form>
        </div>
      </section>
    </main>
  </div>
</template>
