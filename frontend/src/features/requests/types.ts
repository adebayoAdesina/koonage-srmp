export const REQUEST_STATUSES = ['Submitted', 'Assigned', 'In Progress', 'Resolved'] as const
export type RequestStatus = (typeof REQUEST_STATUSES)[number]

export const REQUEST_PRIORITIES = ['Low', 'Medium', 'High', 'Urgent'] as const
export type RequestPriority = (typeof REQUEST_PRIORITIES)[number]

export const REQUEST_CATEGORIES = ['IT Support', 'Facilities', 'Billing', 'Access', 'General'] as const
export type RequestCategory = (typeof REQUEST_CATEGORIES)[number]

export type StatusHistoryEntry = {
  id: string
  status: RequestStatus
  changedBy: string
  changedAt: string
  note?: string
}

export type ServiceRequest = {
  id: string
  title: string
  description: string
  category: RequestCategory
  priority: RequestPriority
  status: RequestStatus
  customerName: string
  assignedTo: string | null
  assignedToId?: string
  createdAt: string
  updatedAt: string
  history: StatusHistoryEntry[]
}

export type CreateRequestInput = {
  title: string
  description: string
  category: RequestCategory
  priority: RequestPriority
}

export type AssignRequestInput = {
  id: string
  assigneeId: string
  assigneeName: string
}

export type UpdateStatusInput = {
  id: string
  status: RequestStatus
  note?: string
}
