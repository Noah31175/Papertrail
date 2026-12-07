import { createRouter, createWebHistory } from 'vue-router'

import DashboardView from '../views/DashboardView.vue'
import ClientListView from '../views/ClientListView.vue'
import ClientFormView from '../views/ClientFormView.vue'
import ProjectsView from '../views/ProjectsView.vue'
import ProjectFormView from '../views/ProjectFormView.vue'
import InvoiceListView from '../views/InvoiceListView.vue'
import InvoiceFormView from '../views/InvoiceFormView.vue'
import InvoiceDetailsView from '../views/InvoiceDetailsView.vue'
import PaymentsView from '../views/PaymentsView.vue'

const routes = [
  {
    path: '/',
    name: 'dashboard',
    component: DashboardView,
  },
  {
    path: '/clients',
    name: 'clients',
    component: ClientListView,
  },
  {
    path: '/clients/new',
    name: 'add-client',
    component: ClientFormView,
  },
  {
    path: '/clients/:id/edit',
    name: 'edit-client',
    component: ClientFormView,
  },
  {
    path: '/projects',
    name: 'projects',
    component: ProjectsView,
  },
  {
    path: '/projects/new',
    name: 'add-project',
    component: ProjectFormView,
  },
  {
    path: '/projects/:id/edit',
    name: 'edit-project',
    component: ProjectFormView,
  },
  {
    path: '/invoices',
    name: 'invoices',
    component: InvoiceListView,
  },
  {
    path: '/invoices/new',
    name: 'add-invoice',
    component: InvoiceFormView,
  },
  {
    path: '/invoices/:id/edit',
    name: 'edit-invoice',
    component: InvoiceFormView,
  },
  {
    path: '/invoices/:id',
    name: 'invoice-details',
    component: InvoiceDetailsView,
  },
  {
    path: '/payments',
    name: 'payments',
    component: PaymentsView,
  },
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,
})

export default router
