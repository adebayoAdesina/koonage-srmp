import { Icon } from '@iconify/react'
import { Badge } from '@/components/ui/badge'
import type { RequestPriority, RequestStatus } from './types'

const STATUS_CONFIG: Record<RequestStatus, { icon: string; variant: 'neutral' | 'primary' | 'solid' | 'muted' }> = {
  Submitted: { icon: 'lucide:circle-dot', variant: 'neutral' },
  Assigned: { icon: 'lucide:user-check', variant: 'primary' },
  'In Progress': { icon: 'lucide:clock', variant: 'primary' },
  Resolved: { icon: 'lucide:check-circle-2', variant: 'solid' },
}

const PRIORITY_VARIANT: Record<RequestPriority, 'muted' | 'neutral' | 'primary' | 'destructive'> = {
  Low: 'muted',
  Medium: 'neutral',
  High: 'primary',
  Urgent: 'destructive',
}

export function RequestStatusBadge({ status }: { status: RequestStatus }) {
  const { icon, variant } = STATUS_CONFIG[status]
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
