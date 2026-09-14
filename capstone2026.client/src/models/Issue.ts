export interface Issue {
  issueId: number
  title: string
  description?: string
  projectId: number
  boardId?: number
  statusId: number
  priorityId?: number
  assignedToId?: number
}
