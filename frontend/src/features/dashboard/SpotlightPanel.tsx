import { Link } from 'react-router'
import { EmptyState } from '@/components/DataState'
import { Avatar } from '@/components/ui/avatar'
import { RequestPriorityBadge, RequestStatusBadge } from '@/features/requests/RequestStatusBadge'
import { formatTimestamp } from '@/features/requests/format'
import { openByPriority } from '@/features/requests/requestStats'
import type { ServiceRequest } from '@/features/requests/types'
import { Panel } from './Panel'

function Person({ label, name }: { label: string; name: string | null }) {
  return (
    <div>
      <dt className="text-xs text-muted-foreground">{label}</dt>
      <dd className="mt-1 flex items-center gap-2">
        {name && <Avatar name={name} className="size-7" />}
        {name ?? 'Unassigned'}
      </dd>
    </div>
  )
}

export function SpotlightPanel({ requests }: { requests: ServiceRequest[] }) {
  const [request] = openByPriority(requests)

  return (
    <Panel title="Needs attention" icon="lucide:zap" seeAll="/requests?status=Open">
      {!request ? (
        <EmptyState message="Nothing is waiting. Every request is resolved." />
      ) : (
        <dl className="space-y-4 text-sm">
          <div>
            <dt className="text-xs text-muted-foreground">{request.id}</dt>
            <dd className="mt-1">
              <Link to={`/requests/${request.id}`} className="text-base font-medium hover:text-primary hover:underline">
                {request.title}
              </Link>
              <div className="mt-2 flex flex-wrap gap-2">
                <RequestStatusBadge status={request.status} />
                <RequestPriorityBadge priority={request.priority} />
              </div>
            </dd>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <Person label="Customer" name={request.customerName} />
            <Person label="Assignee" name={request.assignedTo} />
          </div>
          <div>
            <dt className="text-xs text-muted-foreground">Opened</dt>
            <dd className="mt-1">{formatTimestamp(request.createdAt)}</dd>
          </div>
          <div>
            <dt className="text-xs text-muted-foreground">Description</dt>
            <dd className="mt-1 line-clamp-2">{request.description}</dd>
          </div>
        </dl>
      )}
    </Panel>
  )
}
