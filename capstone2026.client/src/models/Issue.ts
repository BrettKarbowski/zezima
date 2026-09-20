export interface Issue {
  issueId: number
  title: string
  description?: string
  projectId: number
  boardId?: number
  status: string
  priority?: string
  assignedToId?: number
}
