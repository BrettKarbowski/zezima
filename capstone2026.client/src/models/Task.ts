import type { TaskAssignment } from './TaskAssignment'
import type { TaskComment } from './TaskComment'
import type { TaskAttachment } from './TaskAttachment'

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
  comments?: TaskComment[]
  attachments?: TaskAttachment[]

  createdAt: string
  lastUpdatedAt: string
  isArchived: boolean

  assignments: TaskAssignment[]
}
