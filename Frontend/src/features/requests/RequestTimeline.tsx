import { Icon } from '@iconify/react'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { REQUEST_STATUSES, type RequestStatus, type StatusHistoryEntry } from './types'

export function formatTimestamp(iso: string) {
  return new Date(iso).toLocaleString(undefined, {
    dateStyle: 'medium',
    timeStyle: 'short',
  })
}

export function RequestTimeline({
  currentStatus,
  history,
}: {
  currentStatus: RequestStatus
  history: StatusHistoryEntry[]
}) {
  const activeStep = REQUEST_STATUSES.indexOf(currentStatus)

  return (
    <div className="space-y-6">
      <Card>
        <CardHeader>
          <CardTitle>Progress</CardTitle>
        </CardHeader>
        <CardContent>
          <ol className="grid gap-3 sm:grid-cols-4">
            {REQUEST_STATUSES.map((step, index) => {
              const completed = index <= activeStep
              return (
                <li
                  key={step}
                  className={`flex items-center gap-2 rounded-md border px-3 py-2 text-sm ${
                    completed
                      ? 'border-primary bg-primary/10 font-medium text-primary'
                      : 'border-border bg-background text-muted-foreground'
                  }`}
                >
                  <Icon
                    icon={completed ? 'lucide:check-circle-2' : 'lucide:circle'}
                    className="shrink-0"
                    aria-hidden
                  />
                  <span>{step}</span>
                </li>
              )
            })}
          </ol>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Status history</CardTitle>
        </CardHeader>
        <CardContent>
          {history.length === 0 ? (
            <p className="text-sm text-muted-foreground">No status updates recorded yet.</p>
          ) : (
            <ol className="space-y-4">
              {history.map((entry) => (
                <li key={entry.id} className="flex gap-3 border-b border-border pb-3 last:border-0 last:pb-0">
                  <Icon icon="lucide:history" className="mt-0.5 shrink-0 text-muted-foreground" aria-hidden />
                  <div className="min-w-0 flex-1">
                    <div className="flex flex-wrap items-baseline justify-between gap-2">
                      <span className="font-medium text-foreground">{entry.status}</span>
                      <span className="text-xs text-muted-foreground">{formatTimestamp(entry.changedAt)}</span>
                    </div>
                    <p className="text-sm text-muted-foreground">Updated by {entry.changedBy}</p>
                    {entry.note && <p className="mt-1 text-sm text-foreground">{entry.note}</p>}
                  </div>
                </li>
              ))}
            </ol>
          )}
        </CardContent>
      </Card>
    </div>
  )
}
