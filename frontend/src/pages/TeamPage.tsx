import { Link } from 'react-router'
import { EmptyState, ErrorState, LoadingState } from '@/components/DataState'
import { PageHeader } from '@/components/layout/PageHeader'
import { Avatar } from '@/components/ui/avatar'
import { Card, CardContent } from '@/components/ui/card'
import { assigneeWorkload, isOpen } from '@/features/requests/requestStats'
import { useRequests } from '@/features/requests/useRequests'

export function TeamPage() {
  const { requests, status, error, reload } = useRequests()
  const workload = assigneeWorkload(requests)

  return (
    <>
      <PageHeader title="Team" subtitle="Who is working on what" />
      {(status === 'idle' || status === 'loading') && <LoadingState label="Loading team" />}
      {status === 'failed' && <ErrorState message={error ?? 'Unable to load the team.'} onRetry={reload} />}
      {status === 'succeeded' && workload.length === 0 && <EmptyState message="No requests have been assigned yet." />}
      {status === 'succeeded' && (
        <ul className="grid gap-6 md:grid-cols-2 xl:grid-cols-3">
          {workload.map((member) => (
            <li key={member.name}>
              <Card className="h-full rounded-xl">
                <CardContent className="p-4">
                  <div className="flex items-center gap-3">
                    <Avatar name={member.name} />
                    <div>
                      <h2 className="font-semibold">{member.name}</h2>
                      <p className="text-xs text-muted-foreground">
                        {member.open} open · {member.resolved} resolved
                      </p>
                    </div>
                  </div>
                  <ul className="mt-3 divide-y divide-border border-t border-border">
                    {requests
                      .filter((request) => request.assignedTo === member.name && isOpen(request))
                      .map((request) => (
                        <li key={request.id} className="py-2 text-sm">
                          <Link to={`/requests/${request.id}`} className="hover:text-primary hover:underline">
                            {request.title}
                          </Link>
                        </li>
                      ))}
                  </ul>
                  {member.open === 0 && <p className="pt-2 text-sm text-muted-foreground">Nothing open.</p>}
                </CardContent>
              </Card>
            </li>
          ))}
        </ul>
      )}
    </>
  )
}
