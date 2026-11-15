<template>
  <main class="auth-page">
    <section class="auth-card">
      <h1>Forgot Password</h1>

      <p class="auth-subtitle">
        Enter the email address associated with your Zezima account.
      </p>

      <form v-if="!submitted" @submit.prevent="handleSubmit">
        <label for="email">Email</label>

        <input id="email"
               v-model="email"
               type="email"
               autocomplete="email"
               placeholder="Enter your email"
               required />

        <p v-if="errorMessage" class="error-message">
          {{ errorMessage }}
        </p>

        <div class="form-actions">
          <button type="submit"
                  class="auth-button save-btn"
                  :disabled="authStore.loading">
            {{ authStore.loading ? 'Sending...' : 'Send Reset Link' }}
          </button>
        </div>
      </form>

      <div v-else class="success-message">
        <p>
          If an account exists for that email address, a password reset
          link has been sent.
        </p>
      </div>

      <p class="auth-footer">
        <RouterLink to="/login">Back to Login</RouterLink>
      </p>
    </section>
  </main>
</template>

<script setup lang="ts">
  import { ref } from 'vue'
  import { RouterLink } from 'vue-router'
  import { useAuthStore } from '@/stores/authStore'
  import '@/assets/auth.css'

  const authStore = useAuthStore()

  const email = ref('')
  const submitted = ref(false)
  const errorMessage = ref('')

  async function handleSubmit() {
    errorMessage.value = ''

    const success = await authStore.forgotPassword(email.value)

    if (!success) {
      errorMessage.value =
        'Unable to process your request. Please try again.'
      return
    }

    submitted.value = true
  }
</script>
