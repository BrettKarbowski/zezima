//<reference path="projectstore.ts" />
import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { AuthUser } from '@/models/AuthUser'

const API_BASE_URL = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '')

export const useAuthStore = defineStore('auth', () => {
  const user = ref<AuthUser | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null);
  
  async function login(username: string, password: string): Promise<boolean> {
    loading.value = true
    error.value = null

    try {
      const response = await fetch(`${API_BASE_URL}/api/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'include',
        body: JSON.stringify({ username, password })
      })

      if (response.status === 429) {

        const data = await response.json().catch(() => ({}))

        error.value = data.message ?? 'Too many attempts. Please wait before trying again.'

        user.value = null
        return false
      }

      if (!response.ok) {
        error.value = 'Invalid username or password.'
        user.value = null
        return false
      }

      user.value = await response.json()
      return true

    } catch (requestError) {

      console.error('Login request failed:', requestError)
      error.value = 'Unable to connect to the server. Please try again.'
      user.value = null
      return false

    } finally {
      loading.value = false
    }
  }

  async function register(username: string, email: string, password: string): Promise<boolean> {
    loading.value = true
    try {
      const response = await fetch(`${API_BASE_URL}/api/auth/register`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'include',
        body: JSON.stringify({ username, email, password })
      })
      if (!response.ok) {
        return false
      }
      user.value = await response.json()
      return true
    } catch (error) {
      console.error('Registration request failed:', error)
      return false
    } finally {
      loading.value = false
    }
  }

  async function logout(): Promise<void> {
    try {
      await fetch(`${API_BASE_URL}/api/auth/logout`, {
        method: 'POST',
        credentials: 'include'
      })
    } catch (error) {
      console.error('Logout request failed:', error)
    } finally {
      user.value = null
    }
  }

  async function fetchCurrentUser(): Promise<boolean> {
    try {
      const response = await fetch(`${API_BASE_URL}/api/auth/me`, {
        credentials: 'include'
      })

      if (!response.ok) {
        user.value = null
        return false
      }

      user.value = await response.json()
      return true

    } catch (error) {
      console.error('Fetching current user failed:', error)
      user.value = null
      return false
    }
  }

  async function forgotPassword(email: string): Promise<boolean> {
    loading.value = true

    try {
      const response = await fetch(`${API_BASE_URL}/api/auth/forgot-password`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email })
      })

      return response.ok
    } catch {
      console.error('Forgot password request failed.')
      return false
    } finally {
      loading.value = false
    }
  }

  async function resetPassword(email: string, token: string, newPassword: string): Promise<{ success: boolean; message?: string }>
  {
    loading.value = true

    try {
      const response = await fetch(`${API_BASE_URL}/api/auth/reset-password`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, token, newPassword })
      })

      const data = await response.json().catch(() => ({})) as {
        message?: string
        errors?: string[]
      }

      if (!response.ok) {
        return {
          success: false,
          message: data.errors?.join(' ') ??
            data.message ??
            'Unable to reset your password.'
        }
      }

      return {
        success: true,
        message: data.message
      }
    } catch {
      console.error('Password reset request failed.')

      return {
        success: false,
        message: 'Unable to connect to the server. Please try again.'
      }
    } finally {
      loading.value = false
    }
  }

  return { user, loading, error, login, register, logout, fetchCurrentUser, forgotPassword, resetPassword }
})
