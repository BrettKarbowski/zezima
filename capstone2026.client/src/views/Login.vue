<template>
  <main class="auth-page">
    <section class="auth-card">

      <h1>Welcome Back</h1>
      <p class="auth-subtitle">Log in to your Zezima account</p>

      <form @submit.prevent="handleLogin">
        
          <label for="username">Username</label>
          <input id="username"
                 v-model="username"
                 type="text"
                 autocomplete="username"
                 placeholder="Enter your username"
                 required />
        
          <label for="password">Password</label>
          <input id="password"
                 v-model="password"
                 type="password"
                 autocomplete="current-password"
                 placeholder="Enter your password"
                 required />

        <div class="forgot-password-link">
          <RouterLink to="/forgot-password">
            Forgot password?
          </RouterLink>
        </div>
        
        <p v-if="errorMessage" class="error-message">
          {{ errorMessage }}
        </p>

        <div class="form-actions">
          <button type="submit"
                  class="auth-button save-btn"
                  :disabled="authStore.loading">
            {{ authStore.loading ? 'Logging in...' : 'Log In' }}
          </button>
        </div>
      </form>

      <p class="auth-footer">Don't have an account?
        <RouterLink to="/register"> Create one </RouterLink>
      </p>

    </section>
  </main>
</template>

<script setup lang="ts">
  import { ref } from 'vue'
  import { useRouter, RouterLink } from 'vue-router'
  import { useAuthStore } from '@/stores/authStore'
  import '@/assets/auth.css'

  const router = useRouter()
  const authStore = useAuthStore()

  const username = ref('')
  const password = ref('')
  const errorMessage = ref('')
  const showError = ref(false)

  async function handleLogin() {
    errorMessage.value = ''

    const success = await authStore.login(username.value, password.value)

    if (!success) {
      errorMessage.value = authStore.error ?? 'Unable to log in. Please try again.'
      return
    }

    await router.push('/projects')
  }
</script>

<style scoped>
  .forgot-password-link {
    text-align: right;
    margin-top: 8px;
    margin-bottom: 12px;
  }

  .forgot-password-link a {
    color: #1976d2;
    text-decoration: none;
    font-size: 0.9rem;
  }

  .forgot-password-link a:hover {
    text-decoration: underline;
  }
</style>
