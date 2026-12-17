import { REQUEST_PRIORITIES, type ServiceRequest } from './types'

export const isOpen = (request: ServiceRequest) => request.status !== 'Resolved'

export function openByPriority(requests: ServiceRequest[]) {
  const rank = (request: ServiceRequest) => REQUEST_PRIORITIES.indexOf(request.priority)
  return requests
    .filter(isOpen)
    .sort((a, b) => rank(b) - rank(a) || a.createdAt.localeCompare(b.createdAt))
}
