import { Icon } from '@iconify/react'
import { motion, useReducedMotion } from 'framer-motion'
import { useEffect, useMemo, useState } from 'react'
import { Link } from 'react-router'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { AppHeader } from '@/components/AppHeader'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Select } from '@/components/ui/select'
import { fetchRequests } from '@/features/requests/requestsSlice'
import { RequestPriorityBadge, RequestStatusBadge } from '@/features/requests/RequestStatusBadge'
import { formatTimestamp } from '@/features/requests/RequestTimeline'
import {
  REQUEST_CATEGORIES,
  REQUEST_PRIORITIES,
  REQUEST_STATUSES,
  type RequestCategory,
  type RequestPriority,
  type RequestStatus,
} from '@/features/requests/types'

export function DashboardPage() {
  const dispatch = useAppDispatch()
  const user = useAppSelector((state) => state.auth.user)
  const { items, listStatus, listError } = useAppSelector((state) => state.requests)
  const reduceMotion = useReducedMotion()

  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState<'All' | RequestStatus>('All')
  const [priorityFilter, setPriorityFilter] = useState<'All' | RequestPriority>('All')
  const [categoryFilter, setCategoryFilter] = useState<'All' | RequestCategory>('All')

  useEffect(() => {
    dispatch(fetchRequests())
  }, [dispatch])

  const counts = useMemo(() => {
    const byStatus: Record<RequestStatus, number> = {
      Submitted: 0,
      Assigned: 0,
      'In Progress': 0,
      Resolved: 0,
    }
    for (const item of items) {
      byStatus[item.status] += 1
    }
    const resolved = byStatus.Resolved
    const pending = items.length - resolved
    return { total: items.length, pending, resolved, byStatus }
  }, [items])

  const filteredItems = useMemo(() => {
    const query = search.trim().toLowerCase()
    return items.filter((item) => {
      if (statusFilter !== 'All' && item.status !== statusFilter) return false
      if (priorityFilter !== 'All' && item.priority !== priorityFilter) return false
      if (categoryFilter !== 'All' && item.category !== categoryFilter) return false
      if (!query) return true
      return (
        item.title.toLowerCase().includes(query) ||
        item.description.toLowerCase().includes(query) ||
        item.id.toLowerCase().includes(query)
      )
    })
  }, [items, search, statusFilter, priorityFilter, categoryFilter])

  const hasActiveFilters =
    search.trim() !== '' ||
    statusFilter !== 'All' ||
    priorityFilter !== 'All' ||
    categoryFilter !== 'All'

  function clearFilters() {
    setSearch('')
    setStatusFilter('All')
    setPriorityFilter('All')
    setCategoryFilter('All')
  }

  return (
    <>
      <AppHeader />
      <motion.main
        initial={reduceMotion ? false : { opacity: 0 }}
        animate={{ opacity: 1 }}
        transition={{ duration: 0.16 }}
        className="mx-auto max-w-6xl space-y-6 p-6"
      >
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-2xl font-semibold">Dashboard</h1>
            <p className="text-sm text-muted-foreground">
              {user?.role === 'Administrator'
                ? 'All customer service requests across Koonage.'
                : 'Your submitted service requests and current progress.'}
            </p>
          </div>
          {user?.role === 'Customer' && (
            <Link
              to="/requests/new"
              className="inline-flex h-10 items-center justify-center gap-2 rounded-md bg-primary px-4 text-sm font-medium text-primary-foreground hover:bg-primary/90 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-ring"
            >
              <Icon icon="lucide:plus" aria-hidden />
              New request
            </Link>
          )}
        </div>

        <dl className="grid gap-px overflow-hidden rounded-lg border border-border bg-border sm:grid-cols-3">
          {[
            { label: 'Total requests', value: counts.total },
            { label: 'Pending', value: counts.pending },
            { label: 'Resolved', value: counts.resolved },
          ].map(({ label, value }) => (
            <div key={label} className="bg-card p-5">
              <dt className="text-sm text-muted-foreground">{label}</dt>
              <dd className="mt-1 font-mono text-3xl font-semibold">{value}</dd>
            </div>
          ))}
        </dl>

        <section aria-label="Requests by status" className="grid grid-cols-2 gap-3 sm:grid-cols-4">
          {REQUEST_STATUSES.map((status) => {
            const active = statusFilter === status
            return (
              <button
                key={status}
                type="button"
                onClick={() => setStatusFilter(active ? 'All' : status)}
                className={`rounded-lg border p-4 text-left transition-colors ${active
                    ? 'border-primary bg-primary/10'
                    : 'border-border bg-card hover:bg-background'
                  }`}
              >
                <div className="text-xs font-medium text-muted-foreground">{status}</div>
                <div className="mt-1 font-mono text-2xl font-semibold">{counts.byStatus[status]}</div>
              </button>
            )
          })}
        </section>

        <Card>
          <CardContent className="grid gap-3 p-4 sm:grid-cols-2 lg:grid-cols-5">
            <div className="relative lg:col-span-2">
              <Icon
                icon="lucide:search"
                className="pointer-events-none absolute top-3 left-3 text-muted-foreground"
                aria-hidden
              />
              <Input
                type="search"
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder="Search by title, description, or ID…"
                aria-label="Search service requests"
                className="pl-9"
              />
            </div>

            <Select
              aria-label="Filter by status"
              value={statusFilter}
              onChange={(e) => setStatusFilter(e.target.value as 'All' | RequestStatus)}
            >
              <option value="All">All statuses</option>
              {REQUEST_STATUSES.map((status) => (
                <option key={status} value={status}>
                  {status}
                </option>
              ))}
            </Select>

            <Select
              aria-label="Filter by priority"
              value={priorityFilter}
              onChange={(e) => setPriorityFilter(e.target.value as 'All' | RequestPriority)}
            >
              <option value="All">All priorities</option>
              {REQUEST_PRIORITIES.map((priority) => (
                <option key={priority} value={priority}>
                  {priority}
                </option>
              ))}
            </Select>

            <div className="flex gap-2">
              <Select
                aria-label="Filter by category"
                value={categoryFilter}
                onChange={(e) => setCategoryFilter(e.target.value as 'All' | RequestCategory)}
              >
                <option value="All">All categories</option>
                {REQUEST_CATEGORIES.map((category) => (
                  <option key={category} value={category}>
                    {category}
                  </option>
                ))}
              </Select>
              {hasActiveFilters && (
                <Button variant="outline" type="button" onClick={clearFilters} title="Clear filters">
                  <Icon icon="lucide:x" aria-hidden />
                </Button>
              )}
            </div>
          </CardContent>
        </Card>

        {listStatus === 'loading' && (
          <Card>
            <CardContent className="flex items-center justify-center gap-3 py-12 text-muted-foreground">
              <Icon icon="lucide:loader-2" className="animate-spin text-xl" aria-hidden />
              <span>Loading service requests…</span>
            </CardContent>
          </Card>
        )}

        {listStatus === 'failed' && (
          <Card>
            <CardContent className="space-y-3 py-10 text-center">
              <Icon icon="lucide:alert-circle" className="mx-auto text-3xl text-destructive" aria-hidden />
              <p className="text-sm text-destructive" role="alert">
                {listError ?? 'Unable to load service requests.'}
              </p>
              <Button variant="outline" onClick={() => dispatch(fetchRequests())}>
                Retry
              </Button>
            </CardContent>
          </Card>
        )}

        {listStatus === 'succeeded' && filteredItems.length === 0 && (
          <Card>
            <CardContent className="space-y-3 py-12 text-center">
              <Icon icon="lucide:inbox" className="mx-auto text-3xl text-muted-foreground" aria-hidden />
              <p className="text-foreground">
                {items.length === 0 ? 'No service requests yet.' : 'No requests match your current filters.'}
              </p>
              {items.length > 0 && hasActiveFilters && (
                <Button variant="outline" onClick={clearFilters}>
                  Clear filters
                </Button>
              )}
            </CardContent>
          </Card>
        )}

        {listStatus === 'succeeded' && filteredItems.length > 0 && (
          <div className="overflow-x-auto rounded-lg border border-border bg-card">
            <table className="w-full border-collapse text-left text-sm">
              <thead>
                <tr className="border-b border-border bg-background text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Request</th>
                  <th className="px-4 py-3">Category</th>
                  <th className="px-4 py-3">Priority</th>
                  <th className="px-4 py-3">Status</th>
                  <th className="px-4 py-3">Assigned to</th>
                  <th className="px-4 py-3">Updated</th>
                </tr>
              </thead>
              <tbody>
                {filteredItems.map((req) => (
                  <tr key={req.id} className="border-b border-border last:border-0 hover:bg-background/60">
                    <td className="px-4 py-3">
                      <Link to={`/requests/${req.id}`} className="font-medium text-foreground hover:text-primary hover:underline">
                        {req.title}
                      </Link>
                      <div className="mt-0.5 font-mono text-xs text-muted-foreground">
                        {req.id} · {req.customerName}
                      </div>
                    </td>
                    <td className="px-4 py-3 text-muted-foreground">{req.category}</td>
                    <td className="px-4 py-3">
                      <RequestPriorityBadge priority={req.priority} />
                    </td>
                    <td className="px-4 py-3">
                      <RequestStatusBadge status={req.status} />
                    </td>
                    <td className="px-4 py-3 text-muted-foreground">
                      {req.assignedTo ?? 'Unassigned'}
                    </td>
                    <td className="px-4 py-3 text-xs text-muted-foreground whitespace-nowrap">
                      {formatTimestamp(req.updatedAt)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </motion.main>
    </>
  )
}
