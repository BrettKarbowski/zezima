import { defineStore } from 'pinia'
import type { Task } from '../models/Task'

export const useTaskStore = defineStore('tasks', {
  state: () => ({
    tasks: [] as Task[],
    loading: false,
    error: null as string | null
  }),

  actions: {
    async fetchTasks() {
      this.loading = true
      this.error = null

      try {
        const response = await fetch('/api/tasks')

        if (!response.ok) {
          throw new Error(
            `Failed to fetch tasks: ${response.status}`
          )
        }

        this.tasks = await response.json()
      } catch (error) {
        console.error('Error fetching tasks:', error)

        this.error =
          error instanceof Error
            ? error.message
            : 'Failed to fetch tasks'
      } finally {
        this.loading = false
      }
    }
  }
})
