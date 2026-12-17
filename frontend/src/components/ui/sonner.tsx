import { Icon } from '@iconify/react'
import type { CSSProperties } from 'react'
import { Toaster as Sonner } from 'sonner'

export function Toaster() {
  return (
    <Sonner
      position="top-right"
      closeButton
      icons={{
        success: <Icon icon="lucide:circle-check" className="text-lg text-success" aria-hidden />,
        error: <Icon icon="lucide:circle-alert" className="text-lg text-destructive" aria-hidden />,
      }}
      style={
        {
          '--normal-bg': 'var(--card)',
          '--normal-text': 'var(--foreground)',
          '--normal-border': 'var(--border)',
        } as CSSProperties
      }
    />
  )
}
