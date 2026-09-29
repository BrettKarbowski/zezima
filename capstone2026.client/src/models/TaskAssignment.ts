export interface TaskAssignment {
  taskId: number
  userId: number
  user: {
    userId: number,
    username: string
  }
}
