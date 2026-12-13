<script setup>
    import { ref } from 'vue'
    import { useRouter } from 'vue-router'
    import { register } from '../services/authService'

    const router = useRouter()

    const form = ref({
      businessName: '',
      email: '',
      password: '',
      confirmPassword: '',
    })

    const errorMessage = ref('')
    const isSubmitting = ref(false)

    async function handleSubmit() {
      errorMessage.value = ''

      if (form.value.password !== form.value.confirmPassword) {
        errorMessage.value = 'Your passwords do not match.'
        return
      }

      isSubmitting.value = true

      try {
        await register(form.value)

        router.push({
          name: 'login',
          query: { registered: 'true' },
        })
      } catch (error) {
        errorMessage.value = error instanceof Error
          ? error.message
          : 'Unable to create your account.'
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
        <h2>Create your account</h2>
        <p>Get started organizing your clients, projects, and invoices.</p>
      </div>
      <div v-if="errorMessage" class="auth-error">
        {{ errorMessage }}
      </div>
      <form class="auth-form" @submit.prevent="handleSubmit">
        <div class="form-field">
          <label for="business-name">Business Name</label>
          <input
            id="business-name"
            v-model.trim="form.businessName"
            type="text"
            placeholder="Enter your business name"
            autocomplete="organization"
          />
        </div>
        <div class="form-field">
          <label for="register-email">Email Address *</label>
          <input
            id="register-email"
            v-model.trim="form.email"
            type="email"
            placeholder="Enter your email"
            autocomplete="email"
            required
          />
        </div>
        <div class="form-field">
          <label for="register-password">Password *</label>
          <input
            id="register-password"
            v-model="form.password"
            type="password"
            placeholder="Create a password"
            minlength="8"
            autocomplete="new-password"
            required
          />
          <p class="auth-hint">
            Use at least 8 characters, including uppercase, lowercase,
            a number, and a special character.
          </p>
        </div>
        <div class="form-field">
          <label for="confirm-password">Confirm Password *</label>
          <input
            id="confirm-password"
            v-model="form.confirmPassword"
            type="password"
            placeholder="Enter your password again"
            minlength="8"
            autocomplete="new-password"
            required
          />
        </div>
        <button
          type="submit"
          class="auth-button"
          :disabled="isSubmitting">
          {{ isSubmitting ? 'Creating Account...' : 'Create Account' }}
        </button>
      </form>
      <div class="auth-footer">
        Already have an account?
        <RouterLink to="/login">Log in</RouterLink>
      </div>
    </div>
  </div>
</template>
