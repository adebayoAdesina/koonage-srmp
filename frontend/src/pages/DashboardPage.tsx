import { Icon } from '@iconify/react'
import { useCallback, useEffect } from 'react'
import { Link } from 'react-router'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { ErrorState, LoadingState } from '@/components/DataState'
import { PageHeader } from '@/components/layout/PageHeader'
import { Avatar } from '@/components/ui/avatar'
import { buttonVariants } from '@/components/ui/button'
import { ActivityPanel } from '@/features/dashboard/ActivityPanel'
import { CategoryPanel } from '@/features/dashboard/CategoryPanel'
import { QueuePanel } from '@/features/dashboard/QueuePanel'
import { ResolutionPanel } from '@/features/dashboard/ResolutionPanel'
import { SpotlightPanel } from '@/features/dashboard/SpotlightPanel'
import { StatStrip } from '@/features/dashboard/StatStrip'
import { WorkloadPanel } from '@/features/dashboard/WorkloadPanel'
import { fetchDashboard } from '@/features/dashboard/dashboardSlice'
import { useRequests } from '@/features/requests/useRequests'

export function DashboardPage() {
  const user = useAppSelector((state) => state.auth.user)!
  const { requests, status: listStatus, error, reload: reloadList } = useRequests()
  const dashboard = useAppSelector((state) => state.dashboard)
  const dispatch = useAppDispatch()

  const loadSummary = useCallback(() => {
    dispatch(fetchDashboard())
  }, [dispatch])
  useEffect(loadSummary, [loadSummary])

  // the figures come from the summary endpoint, the ticket lists from the request list
  const { summary } = dashboard
  const failed = listStatus === 'failed' || dashboard.status === 'failed'
  const ready = listStatus === 'succeeded' && dashboard.status === 'succeeded' && summary
  const reload = () => {
    reloadList()
    loadSummary()
  }
  const isAdmin = user.role === 'Administrator'

  return (
    <>
      <PageHeader
        title={user.name}
        subtitle={isAdmin ? 'All customer requests across Koonage' : 'Your requests and their progress'}
        leading={<Avatar name={user.name} className="size-12 text-sm" />}
        actions={
          <>
            <Link to="/requests" className={buttonVariants({ variant: 'outline' })}>
              <Icon icon="lucide:search" aria-hidden />
              Find a request
            </Link>
            <Link to={isAdmin ? '/requests?assignee=unassigned' : '/requests/new'} className={buttonVariants()}>
              <Icon icon={isAdmin ? 'lucide:user-plus' : 'lucide:plus'} aria-hidden />
              {isAdmin ? 'Assign requests' : 'Create a request'}
            </Link>
          </>
        }
      />

      {!ready && !failed && <LoadingState label="Loading dashboard" />}
      {failed && <ErrorState message={error ?? 'Unable to load the dashboard.'} onRetry={reload} />}
      {ready && !failed && (
        <>
          <StatStrip summary={summary} />
          <div className="grid items-start gap-6 md:grid-cols-2 xl:grid-cols-3">
            <ResolutionPanel summary={summary} requests={requests} />
            <SpotlightPanel requests={requests} />
            <QueuePanel requests={requests} className="md:col-span-2 xl:col-span-1 xl:row-span-2 xl:self-stretch" />
            {isAdmin ? (
              <WorkloadPanel workload={summary.workload} unassigned={summary.unassigned} />
            ) : (
              <CategoryPanel categories={summary.byCategory} />
            )}
            <ActivityPanel activity={summary.activity} />
          </div>
        </>
      )}
    </>
  )
}
