export interface CreateTicketRequest {
  title: string
  description: string
  ticketType: TicketType
  priority: TicketPriority
}

export interface TicketDto {
  id: number | string
  createdAt: string
  updatedAt: string | null
  ticketNo: string
  title: string
  description: string
  status: string
  ticketType: string
  priority: string
  assignedAt: string | null
  closedAt: string | null
  creatorName: string | null
  assigneeId: number | string | null
  assigneeName: string | null
}

export interface AssignableUserDto {
  id: number | string
  userName: string
  displayName: string | null
}

export interface TicketCommentDto {
  id: number | string
  commenterId: number | string
  commenterName: string
  content: string
  isInternal: boolean
  createdAt: string
  createdBy: string
}

export interface TicketAuditDto {
  id: number | string
  ticketId: number | string
  operatorId: number | string
  ticketTitle: string
  operatorName: string
  action: string
  oldValue: string | null
  newValue: string | null
  businessNote: string | null
  createdAt: string
}

export interface TicketListRequest {
  pageIndex: number
  pageSize: number
  status?: TicketStatus
  priority?: TicketPriority
  assignedTo?: number
  searchKey?: string
}

export interface TicketListResponse {
  items: TicketDto[]
  totalItems: number
  pageIndex: number
  pageSize: number
  totalPages: number
}

export enum TicketStatus {
  Open = 1,
  InProgress = 2,
  PendingUser = 3,
  Resolved = 4,
  Closed = 5,
  Reopened = 6,
}

export enum TicketType {
  Bug = 0,
  FeatureRequest = 1,
  Question = 2,
  AccountData = 3,
  Other = 4,
}

export enum TicketPriority {
  Low = 0,
  Medium = 1,
  High = 2,
  Urgent = 3,
}
