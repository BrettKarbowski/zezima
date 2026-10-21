//<reference path="projectstore.ts" />
import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { AuthUser } from '@/models/AuthUser'

const API_BASE_URL = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '')

export const useAuthStore = defineStore('auth', () => {
  const user = ref<AuthUser | null>(null)
  const loading = ref(false)
  
  async function login(username: string, password: string): Promise<boolean> {
    loading.value = true
    try {
      const response = await fetch(`${API_BASE_URL}/api/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'include',
        body: JSON.stringify({ username, password })
      })
      if (!response.ok) {
        user.value = null
        return false
      }
      user.value = await response.json()
      return true
    } catch (error) {
      console.error('Login request failed:', error)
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

  async function fetchCurrentUser(): Promise<void> {
    try {
      const response = await fetch(`${API_BASE_URL}/api/auth/me`, {
        credentials: 'include'
      })
      if (!response.ok) {
        user.value = null
        return
      }
      user.value = await response.json()
    } catch (error) {
      console.error('Fetching current user failed:', error)
      user.value = null
    }
  }

  return { user, loading, login, register, logout, fetchCurrentUser }
})
