import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Issue } from '@/models/Issue'

export const useIssueStore = defineStore('issues', () => {
  const issues = ref<Issue[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function fetchIssues() {
    loading.value = true
    error.value = null

    try {
      const response = await fetch('/api/issues', {
        method: 'GET',
        credentials: 'include'
      })

      if (!response.ok) {
        throw new Error(`Failed to fetch issues: ${response.status}`)
      }

      issues.value = await response.json()
    } catch (err) {
      error.value =
        err instanceof Error
          ? err.message
          : 'Failed to fetch issues'
    } finally {
      loading.value = false
    }
  }

  return {
    issues,
    loading,
    error,
    fetchIssues
  }
})
