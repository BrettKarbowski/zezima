<template>
  <main class="auth-page">
    <section class="auth-card">
      <h1>Reset Password</h1>

      <p class="auth-subtitle">
        Choose a new password for your Zezima account.
      </p>

      <form v-if="!resetComplete" @submit.prevent="handleSubmit">
        <label for="password">New Password</label>

        <input id="password"
               v-model="password"
               type="password"
               autocomplete="new-password"
               placeholder="Enter your new password"
               required />

        <label for="confirmPassword">Confirm Password</label>

        <input id="confirmPassword"
               v-model="confirmPassword"
               type="password"
               autocomplete="new-password"
               placeholder="Confirm your new password"
               required />

        <p class="password-requirements">
          Password must contain at least 8 characters and one number.
        </p>

        <p v-if="errorMessage" class="error-message">
          {{ errorMessage }}
        </p>

        <div class="form-actions">
          <button type="submit"
                  class="auth-button save-btn"
                  :disabled="authStore.loading">
            {{ authStore.loading ? 'Resetting...' : 'Reset Password' }}
          </button>
        </div>
      </form>

      <div v-else class="success-message">
        <p>Your password has been reset successfully.</p>

        <RouterLink to="/login">
          Return to Login
        </RouterLink>
      </div>

      <p v-if="!resetComplete" class="auth-footer">
        <RouterLink to="/login">Back to Login</RouterLink>
      </p>
    </section>
  </main>
</template>

<script setup lang="ts">
  import { ref } from 'vue'
  import { useRoute, RouterLink } from 'vue-router'
  import { useAuthStore } from '@/stores/authStore'
  import '@/assets/auth.css'

  const route = useRoute()
  const authStore = useAuthStore()

  const email = typeof route.query.email === 'string' ? route.query.email : ''

  const token = typeof route.query.token === 'string' ? route.query.token : ''

  const password = ref('')
  const confirmPassword = ref('')
  const errorMessage = ref('')
  const resetComplete = ref(false)

  async function handleSubmit() {
    errorMessage.value = ''

    if (!email || !token) {
      errorMessage.value =
        'This password reset link is invalid or incomplete.'
      return
    }

    if (password.value.length < 8 || !/\d/.test(password.value)) {
      errorMessage.value =
        'Password must contain at least 8 characters and one number.'
      return
    }

    if (password.value !== confirmPassword.value) {
      errorMessage.value = 'Passwords do not match.'
      return
    }

    const result = await authStore.resetPassword(
      email,
      token,
      password.value
    )

    if (!result.success) {
      errorMessage.value = result.message ??
        'Unable to reset your password.'
      return
    }

    resetComplete.value = true
  }
</script>
