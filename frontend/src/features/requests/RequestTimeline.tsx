import { Icon } from '@iconify/react'
import { AnimatePresence, motion } from 'framer-motion'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { formatTimestamp } from './format'
import { REQUEST_STATUSES, type RequestStatus, type StatusHistoryEntry } from './types'

export function ProgressSteps({ currentStatus }: { currentStatus: RequestStatus }) {
  const activeStep = REQUEST_STATUSES.indexOf(currentStatus)

  return (
    <Card>
      <CardContent>
        <ol aria-label="Progress" className="grid grid-cols-4">
          {REQUEST_STATUSES.map((step, index) => {
            const reached = index <= activeStep
            return (
              <li key={step} aria-current={index === activeStep ? 'step' : undefined} className="text-center">
                <div className="flex items-center">
                  <span className={`h-0.5 flex-1 ${index === 0 ? '' : reached ? 'bg-primary' : 'bg-border'}`} />
                  <span
                    className={`flex size-8 items-center justify-center rounded-full border-2 text-sm font-semibold ${
                      reached ? 'border-primary bg-primary text-primary-foreground' : 'border-border text-muted-foreground'
                    }`}
                  >
                    {reached ? <Icon icon="lucide:check" aria-hidden /> : index + 1}
                  </span>
                  <span
                    className={`h-0.5 flex-1 ${
                      index === REQUEST_STATUSES.length - 1 ? '' : index < activeStep ? 'bg-primary' : 'bg-border'
                    }`}
                  />
                </div>
                <span className={`mt-2 block text-xs sm:text-sm ${reached ? 'font-medium' : 'text-muted-foreground'}`}>
                  {step}
                </span>
              </li>
            )
          })}
        </ol>
      </CardContent>
    </Card>
  )
}

export function StatusHistory({ history }: { history: StatusHistoryEntry[] }) {
  return (
    <Card>
      <CardHeader>
        <CardTitle>Status history</CardTitle>
      </CardHeader>
      <CardContent>
        {history.length === 0 ? (
          <p className="text-sm text-muted-foreground">No status updates recorded yet.</p>
        ) : (
          <ol className="space-y-4 border-l border-border pl-4">
            <AnimatePresence initial={false}>
              {history.map((entry) => (
              <motion.li key={entry.id} initial={{ opacity: 0, y: -8 }} animate={{ opacity: 1, y: 0 }}>
                <div className="flex flex-wrap items-baseline justify-between gap-2">
                  <span className="text-sm font-medium">{entry.status}</span>
                  <time dateTime={entry.changedAt} className="text-xs text-muted-foreground">
                    {formatTimestamp(entry.changedAt)}
                  </time>
                </div>
                <p className="text-sm text-muted-foreground">Updated by {entry.changedBy}</p>
                {entry.note && <p className="mt-1 rounded-md bg-subtle px-3 py-2 text-sm">{entry.note}</p>}
              </motion.li>
              ))}
            </AnimatePresence>
          </ol>
        )}
      </CardContent>
    </Card>
  )
}
