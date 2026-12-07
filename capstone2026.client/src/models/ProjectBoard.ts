export interface ProjectBoard {
  boardId: number
  name: string
  status: string | null
  startDate?: string | null
  endDate?: string | null
  sprintGoal?: string | null
}
