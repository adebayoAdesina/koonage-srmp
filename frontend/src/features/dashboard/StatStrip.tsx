import { Link } from 'react-router'
import type { DashboardSummary } from './summary'

export function StatStrip({ summary }: { summary: DashboardSummary }) {
  const stats = [
    { label: 'Total requests', value: summary.total, to: '/requests' },
    { label: 'Pending', value: summary.pending, to: '/requests?status=Open' },
    ...Object.entries(summary.byStatus).map(([status, value]) => ({
      label: status,
      value,
      to: `/requests?${new URLSearchParams({ status })}`,
    })),
  ]

  return (
    <ul className="grid grid-cols-2 gap-px overflow-hidden rounded-xl border border-border bg-border sm:grid-cols-3 xl:grid-cols-6">
      {stats.map(({ label, value, to }) => (
        <li key={label}>
          <Link to={to} className="block bg-card p-4 transition-colors hover:bg-primary-soft">
            <span className="block text-xs text-muted-foreground">{label}</span>
            <span className="mt-1 block text-3xl font-semibold tabular-nums">{value}</span>
          </Link>
        </li>
      ))}
    </ul>
  )
}
