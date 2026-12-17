import { Icon } from '@iconify/react'
import type { ReactNode } from 'react'
import { Button } from '@/components/ui/button'
import { Card } from '@/components/ui/card'

export function LoadingState({ label }: { label: string }) {
  return (
    <Card role="status" aria-label={label} className="space-y-3 p-6">
      {['w-1/3', 'w-full', 'w-full', 'w-2/3'].map((width, row) => (
        <div key={row} className={`h-4 rounded bg-subtle motion-safe:animate-pulse ${width}`} />
      ))}
    </Card>
  )
}

export function ErrorState({ message, onRetry }: { message: string; onRetry: () => void }) {
  return (
    <Card className="flex flex-col items-center gap-3 px-6 py-10 text-center">
      <Icon icon="lucide:circle-alert" className="text-3xl text-destructive" aria-hidden />
      <p role="alert" className="text-sm text-destructive">{message}</p>
      <Button variant="outline" onClick={onRetry}>Try again</Button>
    </Card>
  )
}

export function EmptyState({ message, action }: { message: string; action?: ReactNode }) {
  return (
    <div className="flex flex-col items-center gap-3 px-6 py-10 text-center">
      <Icon icon="lucide:inbox" className="text-3xl text-muted-foreground" aria-hidden />
      <p className="text-sm text-muted-foreground">{message}</p>
      {action}
    </div>
  )
}
