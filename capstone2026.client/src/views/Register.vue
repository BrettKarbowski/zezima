<template>
  <main class="auth-page">
    <section class="auth-card">

      <h1>Create Account</h1>
      <p class="auth-subtitle">Create your Zezima account</p>

      <form @submit.prevent="handleRegister">

          <label for="username">Username</label>
          <input id="username"
                 v-model="username"
                 type="text"
                 autocomplete="username"
                 placeholder="Enter username"
                 required />

          <label for="email">Email</label>
          <input id="email"
                 v-model="email"
                 type="email"
                 autocomplete="email"
                 placeholder="Enter email"
                 required />

          <label for="password">Password</label>
          <input id="password"
                 v-model="password"
                 type="password"
                 autocomplete="new-password"
                 placeholder="Enter password"
                 required />

          <label for="confirmPassword">Confirm Password</label>
          <input id="confirmPassword"
                 v-model="confirmPassword"
                 type="password"
                 autocomplete="new-password"
                 placeholder="Re-Enter password"
                 required />

        <p v-if="errorMessage" class="error-message">{{ errorMessage }}</p>

        <div class="form-actions">
          <button type="submit"
                  class="auth-button save-btn"
                  :disabled="authStore.loading">
            {{ authStore.loading ? 'Creating Account...' : 'Register' }}
          </button>
        </div>
      </form>

      <p class="auth-footer">Already have an account?
        <RouterLink to="/login">Login</RouterLink>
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
  const email = ref('')
  const password = ref('')
  const confirmPassword = ref('')
  const errorMessage = ref('')

  async function handleRegister() {
    errorMessage.value = ''

    if (password.value !== confirmPassword.value) {
      errorMessage.value = 'Passwords do not match.'
      return
    }

    const success = await authStore.register(
      username.value,
      email.value,
      password.value
    )

    if (!success) {
      errorMessage.value = 'Unable to create account.'
      return
    }

    await router.push('/projects')
  }
</script>
