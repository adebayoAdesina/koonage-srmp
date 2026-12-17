import type { RequestStatus } from './types'

// the moves the API accepts; a Submitted request only moves by being assigned
export const NEXT_STATUSES: Record<RequestStatus, RequestStatus[]> = {
  Submitted: [],
  Assigned: ['In Progress'],
  'In Progress': ['Resolved'],
  Resolved: ['In Progress'],
}
