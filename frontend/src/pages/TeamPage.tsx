import { useCallback, useEffect } from 'react'
import { Link } from 'react-router'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { EmptyState, ErrorState, LoadingState } from '@/components/DataState'
import { PageHeader } from '@/components/layout/PageHeader'
import { Avatar } from '@/components/ui/avatar'
import { Card, CardContent } from '@/components/ui/card'
import { isOpen } from '@/features/requests/requestStats'
import { useRequests } from '@/features/requests/useRequests'
import { fetchTeam } from '@/features/team/teamSlice'

export function TeamPage() {
  const dispatch = useAppDispatch()
  const team = useAppSelector((state) => state.team)
  const { requests, status: listStatus, error, reload: reloadList } = useRequests()

  const loadTeam = useCallback(() => {
    dispatch(fetchTeam())
  }, [dispatch])
  useEffect(loadTeam, [loadTeam])

  const { members } = team
  const failed = listStatus === 'failed' || team.status === 'failed'
  const ready = listStatus === 'succeeded' && team.status === 'succeeded'
  const reload = () => {
    reloadList()
    loadTeam()
  }

  return (
    <>
      <PageHeader title="Team" subtitle="Who is working on what" />
      {!ready && !failed && <LoadingState label="Loading team" />}
      {failed && <ErrorState message={error ?? 'Unable to load the team.'} onRetry={reload} />}
      {ready && !failed && members.length === 0 && <EmptyState message="There is nobody on the team yet." />}
      {ready && !failed && (
        <ul className="grid gap-6 md:grid-cols-2 xl:grid-cols-3">
          {members.map((member) => (
            <li key={member.id}>
              <Card className="h-full rounded-xl">
                <CardContent className="p-4">
                  <div className="flex items-center gap-3">
                    <Avatar name={member.name} />
                    <div className="min-w-0">
                      <h2 className="truncate font-semibold">{member.name}</h2>
                      {member.email && <p className="truncate text-xs text-muted-foreground">{member.email}</p>}
                      <p className="text-xs text-muted-foreground">
                        {member.open} open · {member.resolved} resolved
                      </p>
                    </div>
                  </div>
                  <ul className="mt-3 divide-y divide-border border-t border-border">
                    {requests
                      .filter((request) => request.assignedToId === member.id && isOpen(request))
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
