import { Icon } from '@iconify/react'
import { Link, useSearchParams } from 'react-router'
import { useAppSelector } from '@/app/store'
import { EmptyState, ErrorState, LoadingState } from '@/components/DataState'
import { PageHeader } from '@/components/layout/PageHeader'
import { Button, buttonVariants } from '@/components/ui/button'
import { Card } from '@/components/ui/card'
import { RequestFilters } from '@/features/requests/RequestFilters'
import { RequestTable } from '@/features/requests/RequestTable'
import { filterRequests } from '@/features/requests/filterRequests'
import { useRequests } from '@/features/requests/useRequests'

export function RequestsPage() {
  const isAdmin = useAppSelector((state) => state.auth.user?.role === 'Administrator')
  const { requests, status, error, reload } = useRequests()
  // Filters live in the URL so sidebar views and dashboard tiles can link to them
  const [params, setParams] = useSearchParams()
  const matches = filterRequests(requests, params)

  function setFilter(key: string, value: string) {
    const next = new URLSearchParams(params)
    if (value) next.set(key, value)
    else next.delete(key)
    setParams(next, { replace: true })
  }

  return (
    <>
      <PageHeader
        title={isAdmin ? 'All requests' : 'My requests'}
        subtitle={status === 'succeeded' ? `${matches.length} of ${requests.length} shown` : 'Search and filter requests'}
        actions={
          !isAdmin && (
            <Link to="/requests/new" className={buttonVariants()}>
              <Icon icon="lucide:plus" aria-hidden />
              Create a request
            </Link>
          )
        }
      />

      {(status === 'idle' || status === 'loading') && <LoadingState label="Loading requests" />}
      {status === 'failed' && <ErrorState message={error ?? 'Unable to load requests.'} onRetry={reload} />}
      {status === 'succeeded' && (
        <Card className="overflow-hidden rounded-xl">
          <RequestFilters params={params} onChange={setFilter} onClear={() => setParams({})} />
          {matches.length > 0 ? (
            <RequestTable requests={matches} />
          ) : (
            <EmptyState
              message={requests.length ? 'No requests match these filters.' : 'No service requests yet.'}
              action={params.size > 0 && <Button variant="outline" onClick={() => setParams({})}>Clear filters</Button>}
            />
          )}
        </Card>
      )}
    </>
  )
}
