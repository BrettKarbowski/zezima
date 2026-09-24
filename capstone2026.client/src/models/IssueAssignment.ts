export interface IssueAssignment {
  issueId: number
  userId: number
  user: {
    userId: number,
    username: string
  }
}
