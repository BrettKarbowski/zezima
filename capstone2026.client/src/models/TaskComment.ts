export interface TaskComment {
  commentId: string
  userId: number
  username: string
  content: string
  parentCommentId: string | null
  createdAt: string
  updatedAt?: string
}
