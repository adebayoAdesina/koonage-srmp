import { motion } from 'framer-motion'
import { useState } from 'react'
import { Link } from 'react-router'
import { EmptyState } from '@/components/DataState'
import { Avatar } from '@/components/ui/avatar'
import { Input } from '@/components/ui/input'
import { formatTimestamp } from '@/features/requests/format'
import { isOpen, openByPriority } from '@/features/requests/requestStats'
import type { RequestPriority, ServiceRequest } from '@/features/requests/types'
import { cn } from '@/lib/utils'
import { Panel } from './Panel'

const TICKET_TINT: Record<RequestPriority, string> = {
  Urgent: 'bg-destructive-soft',
  High: 'bg-warning-soft',
  Medium: 'bg-info-soft',
  Low: 'bg-subtle',
}

const TABS = {
  Open: openByPriority,
  Unassigned: (requests: ServiceRequest[]) => openByPriority(requests).filter((request) => !request.assignedTo),
  Resolved: (requests: ServiceRequest[]) => requests.filter((request) => !isOpen(request)),
}

type Tab = keyof typeof TABS

export function QueuePanel({ requests, className }: { requests: ServiceRequest[]; className?: string }) {
  const [tab, setTab] = useState<Tab>('Open')
  const [search, setSearch] = useState('')
  const query = search.trim().toLowerCase()
  const tickets = TABS[tab](requests).filter((request) => request.title.toLowerCase().includes(query)).slice(0, 4)

  return (
    <Panel title="Queue" icon="lucide:list-todo" seeAll="/requests" className={className}>
      <Input
        type="search"
        aria-label="Search the queue"
        placeholder="Search by title"
        value={search}
        onChange={(event) => setSearch(event.target.value)}
      />
      <div role="group" aria-label="Queue view" className="mt-3 grid grid-cols-3 border-b border-border">
        {(Object.keys(TABS) as Tab[]).map((name) => (
          <button
            key={name}
            type="button"
            aria-pressed={tab === name}
            onClick={() => setTab(name)}
            className={cn(
              'relative py-2 text-sm font-medium focus-visible:outline-2 focus-visible:outline-ring',
              tab === name ? 'text-primary' : 'text-muted-foreground hover:text-foreground',
            )}
          >
            {name}
            {tab === name && <motion.span layoutId="queue-tab" className="absolute inset-x-0 -bottom-px h-0.5 bg-primary" />}
          </button>
        ))}
      </div>
      {tickets.length === 0 ? (
        <EmptyState message={query ? 'No title matches that search.' : 'No requests in this view.'} />
      ) : (
        <motion.ul key={tab} initial={{ opacity: 0, y: 4 }} animate={{ opacity: 1, y: 0 }} className="mt-3 space-y-3">
          {tickets.map((request) => (
            <li key={request.id}>
              <Link
                to={`/requests/${request.id}`}
                className={cn(
                  'block rounded-lg border border-transparent p-4 transition-colors hover:border-input',
                  TICKET_TINT[request.priority],
                )}
              >
                <span className="block text-sm font-medium">{request.title}</span>
                <span className="mt-1 block text-xs text-muted-foreground">{formatTimestamp(request.createdAt)}</span>
                <span className="mt-3 flex items-center justify-between gap-2">
                  <span className="flex min-w-0 items-center gap-2 text-xs">
                    <Avatar name={request.customerName} className="size-6 bg-card" />
                    <span className="truncate">{request.customerName}</span>
                  </span>
                  <span className="rounded-md border border-current px-2 py-0.5 text-[11px] font-medium uppercase">
                    {request.priority}
                  </span>
                </span>
              </Link>
            </li>
          ))}
        </motion.ul>
      )}
    </Panel>
  )
}
