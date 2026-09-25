import { defineStore } from 'pinia'
import type { Issue } from '../models/Issue'

export const useIssueStore = defineStore('issues', {
  state: () => ({
    issues: [] as Issue[],
    loading: false,
    error: null as string | null
  }),

  actions: {
    async fetchIssues() {
      this.loading = true
      this.error = null

      try {
        const response = await fetch('http://localhost:5000/api/issues')

        if (!response.ok) {
          throw new Error(
            `Failed to fetch issues: ${response.status}`
          )
        }

        this.issues = await response.json()
      } catch (error) {
        console.error('Error fetching issues:', error)

        this.error =
          error instanceof Error
            ? error.message
            : 'Failed to fetch issues'
      } finally {
        this.loading = false
      }
    }
  }
})
