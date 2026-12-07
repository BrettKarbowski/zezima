export interface ProjectBoard {
  boardId: number
  name: string
  status: string | null
  startDate?: string | null
  endDate?: string | null
  sprintGoal?: string | null

  // Sprint Reporting Metrics
  plannedTaskCount?: number
  completedTaskCount?: number
  toDoTaskCount?: number
  inProgressTaskCount?: number
  inReviewTaskCount?: number
  addedTaskCount?: number
  removedTaskCount?: number
  completionRate?: number
  reportGeneratedAt?: string | null

  isArchived?: boolean
}
