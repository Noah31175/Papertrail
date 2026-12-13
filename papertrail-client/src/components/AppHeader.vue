<script setup>import { ref, computed, onMounted } from 'vue'
  import { getCurrentUser } from '../services/authService'

  const user = ref({
    businessName: '',
    email: '',
  })

  const displayName = computed(() =>
    user.value?.businessName?.trim() ||
    user.value?.email ||
    'Business Owner'
  )

  const initials = computed(() => {
    const name = user.value?.businessName?.trim() ||
      user.value?.email?.split('@')[0] ||
      'Business Owner'

    const words = name.trim().split(/\s+/)

    if (words.length > 1) {
      return `${words[0][0]}${words[1][0]}`.toUpperCase()
    }

    return name.slice(0, 2).toUpperCase()
  })

  onMounted(async () => {
    try {
      user.value = await getCurrentUser()
    } catch (error) {
      console.error('Could not load account information:', error)
    }
  })
</script>

<template>
  <header class="topbar">
    <div class="user-info">
      <div class="avatar">{{ initials }}</div>
      <h1>Welcome, {{ displayName }}</h1>
    </div>
  </header>
</template>
