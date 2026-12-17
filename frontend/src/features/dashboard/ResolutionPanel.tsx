import { motion, useReducedMotion } from 'framer-motion'
import { Link } from 'react-router'
import { RequestStatusBadge } from '@/features/requests/RequestStatusBadge'
import { formatDay } from '@/features/requests/format'
import { isOpen } from '@/features/requests/requestStats'
import type { ServiceRequest } from '@/features/requests/types'
import { Panel } from './Panel'

const ARC = 'M 14 100 A 86 86 0 0 1 186 100'

export function ResolutionPanel({ requests }: { requests: ServiceRequest[] }) {
  const reduceMotion = useReducedMotion()
  const resolved = requests.filter((request) => !isOpen(request)).length
  const share = requests.length ? (resolved / requests.length) * 100 : 0
  const latest = [...requests].sort((a, b) => b.createdAt.localeCompare(a.createdAt)).slice(0, 3)

  return (
    <Panel title="Resolution" icon="lucide:timer" seeAll="/requests">
      <div className="relative mx-auto max-w-56">
        <svg viewBox="0 0 200 108" role="img" aria-label={`${resolved} of ${requests.length} requests resolved`}>
          <path d={ARC} fill="none" strokeWidth="22" className="stroke-subtle" />
          {share > 0 && (
            <motion.path
              d={ARC}
              fill="none"
              strokeWidth="22"
              pathLength="100"
              initial={reduceMotion ? false : { strokeDasharray: '0 100' }}
              animate={{ strokeDasharray: `${share} 100` }}
              className="stroke-primary"
            />
          )}
        </svg>
        <div aria-hidden className="absolute inset-x-0 bottom-0 text-center">
          <span className="block text-4xl font-semibold tabular-nums">{resolved}</span>
          <span className="text-xs text-muted-foreground">resolved of {requests.length}</span>
        </div>
      </div>
      <ul className="mt-4 divide-y divide-border border-t border-border">
        {latest.map((request) => (
          <li key={request.id} className="flex items-center justify-between gap-3 py-3 text-sm">
            <Link to={`/requests/${request.id}`} className="min-w-0 truncate hover:text-primary">
              {formatDay(request.createdAt)} <span className="text-muted-foreground">({request.category})</span>
            </Link>
            <RequestStatusBadge status={request.status} />
          </li>
        ))}
      </ul>
    </Panel>
  )
}
