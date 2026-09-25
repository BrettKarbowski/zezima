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
        
        <p v-if="errorMessage" class="error-message">
          {{ errorMessage }}
        </p>

        <div class="modal-actions">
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

<style scoped>
  .auth-page {
    min-height: calc(100vh - 70px);
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 40px 20px;
    box-sizing: border-box;
  }

  .auth-card {
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    padding: 26px;
    width: 90%;
    max-width: 420px;
    box-shadow: 0 8px 24px rgba(0, 0, 0, 0.35);
  }

  .auth-card h1 {
    margin: 0 0 8px;
    font-size: 22px;
    color: #eef1f8;
  }

  .auth-subtitle {
    font-size: 13px;
    color: #9aa4c2;
    margin: 0 0 16px;
  }

  .auth-card label {
    display: block;
    font-size: 12.5px;
    color: #9aa4c2;
    margin: 12px 0 6px;
  }

  .auth-card input {
    width: 100%;
    box-sizing: border-box;
    background: #232b45;
    border: 1px solid #2e3856;
    color: #eef1f8;
    padding: 10px 12px;
    border-radius: 5px;
    font-size: 13.5px;
  }

  .auth-card input::placeholder {
    color: #6f7895;
  }

  .auth-card input:focus {
    outline: 1px solid #8b7cf6;
  }

  .modal-actions {
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    margin-top: 22px;
  }

  .save-btn {
    border: none;
    border-radius: 5px;
    padding: 10px 16px;
    font-size: 13.5px;
    cursor: pointer;
    background: #8b7cf6;
    color: #ffffff;
  }

  .save-btn:hover {
    opacity: 0.9;
  }

  .save-btn:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }

  .error-message {
    color: #f87171;
    font-size: 12.5px;
    margin-top: 12px;
  }

  .auth-footer {
    font-size: 12.5px;
    color: #9aa4c2;
    text-align: center;
    margin: 18px 0 0;
  }

  .auth-footer a {
    color: #8b7cf6;
    text-decoration: none;
  }

  .auth-footer a:hover {
    text-decoration: underline;
  }
</style>
