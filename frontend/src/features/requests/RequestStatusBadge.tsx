import { Icon } from '@iconify/react'
import { Badge, type BadgeVariant } from '@/components/ui/badge'
import type { RequestPriority, RequestStatus } from './types'

const STATUS_STYLES: Record<RequestStatus, { icon: string; variant: BadgeVariant }> = {
  Submitted: { icon: 'lucide:circle-dot', variant: 'neutral' },
  Assigned: { icon: 'lucide:user-check', variant: 'info' },
  'In Progress': { icon: 'lucide:clock', variant: 'warning' },
  Resolved: { icon: 'lucide:circle-check', variant: 'success' },
}

const PRIORITY_VARIANT: Record<RequestPriority, BadgeVariant> = {
  Low: 'neutral',
  Medium: 'info',
  High: 'warning',
  Urgent: 'destructive',
}

export function RequestStatusBadge({ status }: { status: RequestStatus }) {
  const { icon, variant } = STATUS_STYLES[status]
  return (
    <Badge variant={variant}>
      <Icon icon={icon} aria-hidden />
      {status}
    </Badge>
  )
}

export function RequestPriorityBadge({ priority }: { priority: RequestPriority }) {
  return <Badge variant={PRIORITY_VARIANT[priority]}>{priority}</Badge>
}
