import type { RequestCategory, RequestStatus } from './types'

// the API sends enum names, the UI shows labels
export type ApiCategory = 'ItSupport' | 'Facilities' | 'Billing' | 'Access' | 'General'
export type ApiStatus = 'Submitted' | 'Assigned' | 'InProgress' | 'Resolved'

function invert<K extends string, V extends string>(labels: Record<K, V>) {
  return Object.fromEntries(Object.entries(labels).map(([key, label]) => [label, key])) as Record<V, K>
}

export const CATEGORY_LABELS: Record<ApiCategory, RequestCategory> = {
  ItSupport: 'IT Support',
  Facilities: 'Facilities',
  Billing: 'Billing',
  Access: 'Access',
  General: 'General',
}

// the reverse direction, for sending a choice back
export const API_CATEGORIES = invert(CATEGORY_LABELS)

export const STATUS_LABELS: Record<ApiStatus, RequestStatus> = {
  Submitted: 'Submitted',
  Assigned: 'Assigned',
  InProgress: 'In Progress',
  Resolved: 'Resolved',
}

export const API_STATUSES = invert(STATUS_LABELS)
