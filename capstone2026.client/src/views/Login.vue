<template>
  <main class="auth-page">
    <section class="auth-card">
      <h1>Welcome Back</h1>
      <p class="auth-subtitle">Log in to your Zezima account</p>

      <form @submit.prevent="handleLogin">
        <div class="form-group">
          <label for="username">Username</label>

          <input id="username"
                 v-model="username"
                 type="text"
                 autocomplete="username"
                 required />
        </div>

        <div class="form-group">
          <label for="password">Password</label>
          <input id="password"
                 v-model="password"
                 type="password"
                 autocomplete="current-password"
                 required />
        </div>

        <p v-if="errorMessage" class="error-message"> {{ errorMessage }} </p>

        <button type="submit"
                class="auth-button"
                :disabled="authStore.loading">
          {{ authStore.loading ? 'Logging in...' : 'Log In' }}
        </button>
      </form>

      <p class="auth-footer"> Don't have an account?
        <RouterLink to="/register"> Create one </RouterLink>
      </p>
    </section>
  </main>
</template>

<script setup lang="ts">
  import { ref } from 'vue'
  import { useRouter, RouterLink } from 'vue-router'
  import { useAuthStore } from '@/stores/authStore'

  const router = useRouter()
  const authStore = useAuthStore()

  const username = ref('')
  const password = ref('')
  const errorMessage = ref('')

  async function handleLogin() {
    errorMessage.value = ''
    const success = await authStore.login(username.value, password.value)
    if (!success) {
      errorMessage.value = 'Invalid username or password.'
      return
    }
    await router.push('/')
  }
</script>
