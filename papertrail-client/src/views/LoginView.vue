<script setup>
  import { ref, computed } from 'vue'
  import { useRouter, useRoute } from 'vue-router'
  import { login } from '../services/authService'

  const router = useRouter()
  const route = useRoute()

  const email = ref('')
  const password = ref('')
  const rememberMe = ref(false)

  const errorMessage = ref('')
  const isSubmitting = ref(false)

  const registrationMessage = computed(() =>
    route.query.registered === 'true'
      ? 'Your account was created successfully. Please log in.'
      : ''
  )

  async function handleSubmit() {
    errorMessage.value = ''
    isSubmitting.value = true

    try {
      await login({
        email: email.value,
        password: password.value,
        rememberMe: rememberMe.value,
      })

      const redirect = route.query.redirect

      router.push(
        typeof redirect === 'string' ? redirect : '/'
      )
    } catch (error) {
      errorMessage.value = error instanceof Error
        ? error.message
        : 'Unable to log in.'
    } finally {
      isSubmitting.value = false
    }
  }
</script>
<template>
  <div class="auth-page">
    <div class="auth-card">
      <div class="auth-brand">
        <div class="brand-icon">P</div>
        <h1>Papertrail</h1>
      </div>
      <div class="auth-heading">
        <h2>Welcome back</h2>
        <p>Log in to manage your clients, projects, and invoices.</p>
      </div>
      <div v-if="registrationMessage" class="auth-success">
        {{ registrationMessage }}
      </div>
      <div v-if="errorMessage" class="auth-error">
        {{ errorMessage }}
      </div>
      <form class="auth-form" @submit.prevent="handleSubmit">
        <div class="form-field">
          <label for="login-email">Email Address</label>
          <input id="login-email"
                 v-model.trim="email"
                 type="email"
                 placeholder="Enter your email"
                 autocomplete="email"
                 required />
        </div>
        <div class="form-field">
          <label for="login-password">Password</label>
          <input id="login-password"
                 v-model="password"
                 type="password"
                 placeholder="Enter your password"
                 autocomplete="current-password"
                 required />
        </div>
        <label class="remember-me">
          <input v-model="rememberMe" type="checkbox" />
          Remember me
        </label>
        <button type="submit"
                class="auth-button"
                :disabled="isSubmitting">
          {{ isSubmitting ? 'Logging in...' : 'Log In' }}
        </button>
      </form>
      <div class="auth-footer">
        Don't have an account?
        <RouterLink to="/register">Create one</RouterLink>
      </div>
    </div>
  </div>
</template>
