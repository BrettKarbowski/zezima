import type { IssueAssignment } from './IssueAssignment'

export interface Issue {
  issueId: number
  backlogId: number
  boardId: number | null
  createdById: number

  description: string

  issueDetails: {
    title?: string
    status?: string
    priority?: string
    issueType?: string
  } | null

  revisionHistory: unknown
  comments: unknown
  attachments: unknown

  createdAt: string
  lastUpdatedAt: string
  isArchived: boolean

  assignments: IssueAssignment[]
}
