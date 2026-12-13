<script setup>
  import { useRouter } from 'vue-router'
  import { logout } from '../services/authService'

  const router = useRouter()

  async function handleLogout() {
    try {
      await logout()
      router.push('/login')
    } catch (error) {
      const message = error instanceof Error
        ? error.message
        : 'Unable to log out.'

      window.alert(message)
    }
  }
</script>

<template>
  <aside class="sidebar">
    <div class="brand">
      <div class="brand-icon">P</div>
      <h2>Papertrail</h2>
    </div>
    <div class="nav-heading">MENU</div>
    <nav class="navigation">
      <RouterLink to="/" class="nav-link" active-class="active" exact>
        <span>▦</span>Dashboard
      </RouterLink>
      <RouterLink to="/clients" class="nav-link">
        <span>♙</span>Clients
      </RouterLink>
      <RouterLink to="/projects" class="nav-link">
        <span>▤</span>Projects
      </RouterLink>
      <RouterLink to="/invoices" class="nav-link">
        <span>▧</span>
        Invoices
      </RouterLink>
      <RouterLink to="/payments" class="nav-link">
        <span>$</span>
        Payments
      </RouterLink>
    </nav>
    <div class="nav-heading general-heading">GENERAL</div>
    <nav class="navigation">
      <div class="nav-link disabled-link" aria-disabled="true">
        <span>⚙</span>Settings
      </div>
      <button type="button"
              class="nav-link logout-link"
              @click="handleLogout">
        <span>↪</span>Logout
      </button>
    </nav>
    <div class="sidebar-bottom">
      <div class="sidebar-message">
        <h3>Stay organized.</h3>
        <p>Keep your projects and invoices in one place.</p>
      </div>
    </div>
  </aside>
</template>
