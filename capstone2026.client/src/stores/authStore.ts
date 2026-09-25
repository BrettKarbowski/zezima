import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { AuthUser } from '@/models/AuthUser'

export const useAuthStore = defineStore('auth', () => {
  const user = ref<AuthUser | null>(null)
  const loading = ref(false)
  
  async function login(username: string, password: string) {
    loading.value = true
    try {
      const response = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'include',
        body: JSON.stringify({ username, password })
      })
      if (!response.ok) {
        return false
      }
      user.value = await response.json()
      return true
    } finally {
      loading.value = false
    }
  }


  async function register(username: string, email: string, password: string) {
    loading.value = true
    try {
      const response = await fetch('/api/auth/register', {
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
    } finally {
      loading.value = false
    }
  }

  async function logout() {
    await fetch('/api/auth/logout', {
      method: 'POST',
      credentials: 'include'
    })
    user.value = null
  }

  async function fetchCurrentUser() {
    const response = await fetch('/api/auth/me', {
      credentials: 'include'
    })
    if (!response.ok) {
      user.value = null
      return
    }
    user.value = await response.json()
  }

  return { user, loading, login, register, logout, fetchCurrentUser }
})
