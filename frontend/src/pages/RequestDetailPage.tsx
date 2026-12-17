import { Icon } from '@iconify/react'
import { useEffect } from 'react'
import { Link, useParams } from 'react-router'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { ErrorState, LoadingState } from '@/components/DataState'
import { PageHeader } from '@/components/layout/PageHeader'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { AssignForm } from '@/features/requests/AssignForm'
import { RequestPriorityBadge, RequestStatusBadge } from '@/features/requests/RequestStatusBadge'
import { ProgressSteps, StatusHistory } from '@/features/requests/RequestTimeline'
import { StatusForm } from '@/features/requests/StatusForm'
import { formatTimestamp } from '@/features/requests/format'
import { clearMutationError, fetchRequestById } from '@/features/requests/requestsSlice'

export function RequestDetailPage() {
  const { id = '' } = useParams<{ id: string }>()
  const dispatch = useAppDispatch()
  const isAdmin = useAppSelector((state) => state.auth.user?.role === 'Administrator')
  const { selected, detailStatus, detailError, mutationError } = useAppSelector((state) => state.requests)

  useEffect(() => {
    dispatch(clearMutationError())
    dispatch(fetchRequestById(id))
  }, [dispatch, id])

  const backLink = (
    <Link to="/requests" className="inline-flex items-center gap-1.5 text-sm text-muted-foreground hover:text-foreground">
      <Icon icon="lucide:arrow-left" aria-hidden />
      Back to requests
    </Link>
  )

  if (detailStatus === 'failed') {
    return (
      <>
        {backLink}
        <ErrorState
          message={detailError ?? 'Unable to load this request.'}
          onRetry={() => dispatch(fetchRequestById(id))}
        />
      </>
    )
  }
  if (detailStatus !== 'succeeded' || selected?.id !== id) return <LoadingState label="Loading request" />

  const facts = [
    ['Customer', selected.customerName],
    ['Category', selected.category],
    ['Assignee', selected.assignedTo ?? 'Unassigned'],
    ['Created', formatTimestamp(selected.createdAt)],
  ]

  return (
    <>
      {backLink}
      <PageHeader
        title={selected.title}
        subtitle={selected.id}
        actions={
          <>
            <RequestPriorityBadge priority={selected.priority} />
            <RequestStatusBadge status={selected.status} />
          </>
        }
      />
      <ProgressSteps currentStatus={selected.status} />
      <div className="grid items-start gap-6 xl:grid-cols-3">
        <div className={`space-y-6 ${isAdmin ? 'xl:col-span-2' : 'xl:col-span-3'}`}>
          <Card className="rounded-xl">
            <CardContent>
              <p className="text-sm whitespace-pre-line">{selected.description}</p>
              <dl className="mt-4 grid gap-3 border-t border-border pt-4 text-sm sm:grid-cols-2">
                {facts.map(([label, value]) => (
                  <div key={label}>
                    <dt className="text-xs text-muted-foreground">{label}</dt>
                    <dd className="font-medium">{value}</dd>
                  </div>
                ))}
              </dl>
            </CardContent>
          </Card>
          <StatusHistory history={selected.history} />
        </div>

        {isAdmin && (
          <Card className="rounded-xl">
            <CardHeader>
              <CardTitle>Manage request</CardTitle>
            </CardHeader>
            <CardContent className="space-y-6">
              <AssignForm request={selected} />
              <div className="border-t border-border pt-4">
                <StatusForm request={selected} />
              </div>
              {mutationError && <p role="alert" className="text-sm text-destructive">{mutationError}</p>}
            </CardContent>
          </Card>
        )}
      </div>
    </>
  )
}
