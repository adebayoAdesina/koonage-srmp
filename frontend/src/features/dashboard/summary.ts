import type { RequestCategory, RequestStatus } from '@/features/requests/types'

export type Workload = { id: string; name: string; open: number; resolved: number }

export type Activity = {
  id: string
  requestId: string
  title: string
  status: RequestStatus
  changedBy: string
  changedAt: string
}

export type DashboardSummary = {
  total: number
  pending: number
  unassigned: number
  byStatus: Record<RequestStatus, number>
  byCategory: { category: RequestCategory; count: number }[]
  workload: Workload[]
  activity: Activity[]
}
