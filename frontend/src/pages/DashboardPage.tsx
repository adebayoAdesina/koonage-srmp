import { Icon } from '@iconify/react'
import { Link } from 'react-router'
import { useAppSelector } from '@/app/store'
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
import { useRequests } from '@/features/requests/useRequests'

export function DashboardPage() {
  const user = useAppSelector((state) => state.auth.user)!
  const { requests, status, error, reload } = useRequests()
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

      {(status === 'idle' || status === 'loading') && <LoadingState label="Loading dashboard" />}
      {status === 'failed' && <ErrorState message={error ?? 'Unable to load the dashboard.'} onRetry={reload} />}
      {status === 'succeeded' && (
        <>
          <StatStrip requests={requests} />
          <div className="grid items-start gap-6 md:grid-cols-2 xl:grid-cols-3">
            <ResolutionPanel requests={requests} />
            <SpotlightPanel requests={requests} />
            <QueuePanel requests={requests} className="md:col-span-2 xl:col-span-1 xl:row-span-2 xl:self-stretch" />
            {isAdmin ? <WorkloadPanel requests={requests} /> : <CategoryPanel requests={requests} />}
            <ActivityPanel requests={requests} />
          </div>
        </>
      )}
    </>
  )
}
