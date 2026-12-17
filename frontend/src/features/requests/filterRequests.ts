import { isOpen } from './requestStats'
import type { ServiceRequest } from './types'

export function filterRequests(requests: ServiceRequest[], params: URLSearchParams) {
  const query = params.get('q')?.trim().toLowerCase()
  const status = params.get('status')
  const priority = params.get('priority')
  const category = params.get('category')
  const unassignedOnly = params.get('assignee') === 'unassigned'

  return requests.filter(
    (request) =>
      (!status || (status === 'Open' ? isOpen(request) : request.status === status)) &&
      (!priority || request.priority === priority) &&
      (!category || request.category === category) &&
      (!unassignedOnly || !request.assignedTo) &&
      (!query || [request.id, request.title, request.description].some((text) => text.toLowerCase().includes(query))),
  )
}
