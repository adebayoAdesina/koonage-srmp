import { Icon } from '@iconify/react'
import { Link } from 'react-router'
import { EmptyState } from '@/components/DataState'
import { formatTimestamp } from '@/features/requests/format'
import { recentActivity } from '@/features/requests/requestStats'
import type { ServiceRequest } from '@/features/requests/types'
import { Panel } from './Panel'

export function ActivityPanel({ requests, className }: { requests: ServiceRequest[]; className?: string }) {
  const activity = recentActivity(requests, 4)

  return (
    <Panel title="Recent activity" icon="lucide:history" className={className}>
      {activity.length === 0 ? (
        <EmptyState message="Updates appear here once a request is submitted." />
      ) : (
        <ul className="divide-y divide-border">
          {activity.map((entry) => (
            <li key={entry.id} className="flex gap-3 py-3 first:pt-0">
              <Icon
                icon={entry.status === 'Resolved' ? 'lucide:circle-check' : 'lucide:circle-dot'}
                className={`mt-0.5 shrink-0 text-lg ${entry.status === 'Resolved' ? 'text-success' : 'text-primary'}`}
                aria-hidden
              />
              <div className="min-w-0 text-sm">
                <Link to={`/requests/${entry.requestId}`} className="block truncate font-medium hover:text-primary">
                  {entry.title}
                </Link>
                <p className="truncate text-muted-foreground">
                  {entry.status} by {entry.changedBy}
                </p>
                <p className="text-xs text-muted-foreground">{formatTimestamp(entry.changedAt)}</p>
              </div>
            </li>
          ))}
        </ul>
      )}
    </Panel>
  )
}
