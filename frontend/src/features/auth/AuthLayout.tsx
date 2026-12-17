import { Icon } from '@iconify/react'
import { motion, useReducedMotion } from 'framer-motion'
import type { ReactNode } from 'react'
import { RequestStatusBadge } from '@/features/requests/RequestStatusBadge'

// decoration only, so visitors can see what the app tracks
const EXAMPLES = [
  { title: 'VPN access for remote onboarding', status: 'In Progress' },
  { title: 'Conference room projector flickering', status: 'Submitted' },
  { title: 'Duplicate invoice charge for November', status: 'Resolved' },
] as const

export function AuthLayout({ title, subtitle, children }: { title: string; subtitle: string; children: ReactNode }) {
  const reduceMotion = useReducedMotion()

  return (
    <main className="grid min-h-screen lg:grid-cols-2">
      <section className="hidden flex-col justify-center gap-8 bg-primary p-16 text-primary-foreground lg:flex">
        <p className="flex items-center gap-2 font-semibold">
          <Icon icon="lucide:layers" className="text-xl" aria-hidden />
          Koonage
        </p>
        <h2 className="max-w-md text-4xl font-semibold">Follow every request from submitted to resolved.</h2>
        <ul aria-label="Example requests" className="max-w-md divide-y divide-border rounded-xl bg-card px-4 text-foreground">
          {EXAMPLES.map((request) => (
            <li key={request.title} className="flex items-center justify-between gap-3 py-3">
              <span className="min-w-0 truncate text-sm">{request.title}</span>
              <RequestStatusBadge status={request.status} />
            </li>
          ))}
        </ul>
      </section>

      <motion.section
        initial={reduceMotion ? false : { opacity: 0 }}
        animate={{ opacity: 1 }}
        transition={{ duration: 0.2 }}
        className="m-auto w-full max-w-sm p-6"
      >
        <h1 className="text-2xl font-semibold">{title}</h1>
        <p className="mt-1 mb-6 text-sm text-muted-foreground">{subtitle}</p>
        {children}
      </motion.section>
    </main>
  )
}
