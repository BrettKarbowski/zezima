import type { TaskAssignment } from './TaskAssignment'

export interface Task {
  taskId: number
  backlogId: number
  boardId: number | null
  createdById: number

  title: string
  description: string

  taskDetails: {
    status?: string
    priority?: string
    taskType?: string
  } | null

  revisionHistory?: unknown 
  comments?: unknown
  attachments?: unknown

  createdAt: string
  lastUpdatedAt: string
  isArchived: boolean

  assignments: TaskAssignment[]
}
