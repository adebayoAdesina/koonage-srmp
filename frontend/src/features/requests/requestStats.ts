import {
  REQUEST_CATEGORIES,
  REQUEST_PRIORITIES,
  REQUEST_STATUSES,
  type RequestStatus,
  type ServiceRequest,
} from './types'

export const isOpen = (request: ServiceRequest) => request.status !== 'Resolved'

export function countByStatus(requests: ServiceRequest[]) {
  return Object.fromEntries(
    REQUEST_STATUSES.map((status) => [status, requests.filter((request) => request.status === status).length]),
  ) as Record<RequestStatus, number>
}

export function countByCategory(requests: ServiceRequest[]) {
  return REQUEST_CATEGORIES.map((category) => ({
    category,
    count: requests.filter((request) => request.category === category).length,
  }))
}

export function openByPriority(requests: ServiceRequest[]) {
  const rank = (request: ServiceRequest) => REQUEST_PRIORITIES.indexOf(request.priority)
  return requests
    .filter(isOpen)
    .sort((a, b) => rank(b) - rank(a) || a.createdAt.localeCompare(b.createdAt))
}

export function recentActivity(requests: ServiceRequest[], limit: number) {
  return requests
    .flatMap((request) => request.history.map((entry) => ({ ...entry, requestId: request.id, title: request.title })))
    .sort((a, b) => b.changedAt.localeCompare(a.changedAt))
    .slice(0, limit)
}

export function assigneeWorkload(requests: ServiceRequest[]) {
  const workload = new Map<string, { name: string; open: number; resolved: number }>()
  for (const request of requests) {
    if (!request.assignedTo) continue
    const row = workload.get(request.assignedTo) ?? { name: request.assignedTo, open: 0, resolved: 0 }
    if (isOpen(request)) row.open += 1
    else row.resolved += 1
    workload.set(row.name, row)
  }
  return [...workload.values()].sort((a, b) => b.open - a.open)
}
