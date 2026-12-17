import { EmptyState } from '@/components/DataState'
import { Avatar } from '@/components/ui/avatar'
import { Badge } from '@/components/ui/badge'
import { assigneeWorkload, isOpen } from '@/features/requests/requestStats'
import type { ServiceRequest } from '@/features/requests/types'
import { Panel } from './Panel'

export function WorkloadPanel({ requests }: { requests: ServiceRequest[] }) {
  const workload = assigneeWorkload(requests)
  const unassigned = requests.filter((request) => isOpen(request) && !request.assignedTo).length

  return (
    <Panel title="Team workload" icon="lucide:users" seeAll="/team">
      <p className="flex items-center justify-between rounded-lg bg-subtle px-3 py-2 text-sm">
        Waiting for an assignee
        <span className="font-semibold tabular-nums">{unassigned}</span>
      </p>
      {workload.length === 0 ? (
        <EmptyState message="No requests have been assigned yet." />
      ) : (
        <ul className="mt-2 divide-y divide-border">
          {workload.slice(0, 4).map((member) => (
            <li key={member.name} className="flex items-center gap-3 py-3">
              <Avatar name={member.name} />
              <div className="min-w-0 flex-1">
                <p className="truncate text-sm font-medium">{member.name}</p>
                <p className="text-xs text-muted-foreground">{member.resolved} resolved</p>
              </div>
              <Badge variant={member.open ? 'warning' : 'success'}>{member.open} open</Badge>
            </li>
          ))}
        </ul>
      )}
    </Panel>
  )
}
