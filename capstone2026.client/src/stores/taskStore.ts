import { defineStore } from 'pinia'
import type { Task } from '../models/Task'

const API_BASE_URL = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '')

export const useTaskStore = defineStore('tasks', {
  state: () => ({
    tasks: [] as Task[],
    loading: false,
    error: null as string | null
  }),

  actions: {
    async fetchTasks(projectId: number) {
      this.loading = true
      this.error = null

      try {
        const response = await fetch(`${ API_BASE_URL }/api/projects/${projectId}/tasks`, {
          credentials: 'include'
        })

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
    },
    async createTask(
      projectId: number,
      task: {
      title: string
      description: string
      taskDetails?: {
        status?: string
        priority?: string
        taskType?: string
      }
    }) {
      this.loading = true
      this.error = null

      try {
        const response = await fetch(`${API_BASE_URL}/api/projects/${projectId}/tasks`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          credentials: 'include',
          body: JSON.stringify(task)
        })

        if (!response.ok) {
          const errorText = await response.text()

          throw new Error(
            `Failed to create task: ${response.status} - ${errorText}`
          )
        }

        const createdTask = await response.json()

        this.tasks.push(createdTask)

        return createdTask
      } catch (error) {
        console.error('Error creating task:', error)

        this.error =
          error instanceof Error
            ? error.message
            : 'Failed to create task'

        throw error
      } finally {
        this.loading = false
      }
    },
    async updateTask(
      taskId: number,
      task: {
        title: string
        description: string
        boardId?: number | null
        taskDetails?: {
          status?: string
          priority?: string
          taskType?: string
        } | null
        assigneeIds?: number[]
      }
    ) {
      this.loading = true
      this.error = null

      try {
        const response = await fetch(`${API_BASE_URL}/api/tasks/${taskId}`, {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          credentials: 'include',
          body: JSON.stringify(task)
        })

        if (!response.ok) {
          const errorText = await response.text()

          throw new Error(
            `Failed to update task: ${response.status} - ${errorText}`
          )
        }

        const updatedTask = await response.json()

        const index = this.tasks.findIndex(
          task => task.taskId === taskId
        )

        if (index !== -1) {
          this.tasks[index] = updatedTask
        }

        return updatedTask
      } catch (error) {
        console.error('Error updating task:', error)

        this.error =
          error instanceof Error
            ? error.message
            : 'Failed to update task'

        throw error
      } finally {
        this.loading = false
      }
    },
    async deleteTask(taskId: number) {
      this.loading = true
      this.error = null

      try {
        const response = await fetch(`${API_BASE_URL}/api/tasks/${taskId}`, {
          method: 'DELETE',
          credentials: 'include'
        })

        if (!response.ok) {
          const errorText = await response.text()

          throw new Error(
            `Failed to delete task: ${response.status} - ${errorText}`
          )
        }

        this.tasks = this.tasks.filter(
          task => task.taskId !== taskId
        )
      } catch (error) {
        console.error('Error deleting task:', error)

        this.error =
          error instanceof Error
            ? error.message
            : 'Failed to delete task'

        throw error
      } finally {
        this.loading = false
      }
    },

    async fetchTask(taskId: number): Promise<Task | null> {
      this.loading = true
      this.error = null

      try {
        const response = await fetch(`${API_BASE_URL}/api/tasks/${taskId}`, {
          credentials: 'include'
        })

        if (!response.ok) {
          if (response.status === 404) {
            return null
          }

          throw new Error(`Failed to fetch task: ${response.status}`)
        }

        const task: Task = await response.json()

        const index = this.tasks.findIndex(item => item.taskId === taskId)

        if (index === -1) {
          this.tasks.push(task)
        } else {
          this.tasks[index] = task
        }

        return task
      } catch (error) {
        console.error('Error fetching task:', error)

        this.error = error instanceof Error
          ? error.message
          : 'Failed to fetch task'

        throw error
      } finally {
        this.loading = false
      }
    },

    async addComment(
      taskId: number,
      content: string,
      parentCommentId: string | null = null
    ) {
      this.loading = true
      this.error = null

      try {
        const response = await fetch(
          `${API_BASE_URL}/api/tasks/${taskId}/comments`,
          {
            method: 'POST',
            headers: {
              'Content-Type': 'application/json'
            },
            credentials: 'include',
            body: JSON.stringify({
              content,
              parentCommentId
            })
          }
        )

        if (!response.ok) {
          const errorText = await response.text()

          throw new Error(
            `Failed to add comment: ${response.status} - ${errorText}`
          )
        }

        const comment = await response.json()

        const task = this.tasks.find(
          task => task.taskId === taskId
        )

        if (task) {
          if (!task.comments) {
            task.comments = []
          }

          task.comments.push(comment)
        }

        return comment
      } catch (error) {
        console.error(
          'Error adding comment:',
          error
        )

        this.error =
          error instanceof Error
            ? error.message
            : 'Failed to add comment'

        throw error
      } finally {
        this.loading = false
      }
    }
  }
})
