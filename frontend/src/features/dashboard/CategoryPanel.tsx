import { motion } from 'framer-motion'
import { Link } from 'react-router'
import { Panel } from './Panel'
import type { DashboardSummary } from './summary'

export function CategoryPanel({ categories }: { categories: DashboardSummary['byCategory'] }) {
  const largest = Math.max(1, ...categories.map(({ count }) => count))

  return (
    <Panel title="By category" icon="lucide:chart-bar">
      <ul className="space-y-4">
        {categories.map(({ category, count }) => (
          <li key={category}>
            <Link to={`/requests?${new URLSearchParams({ category })}`} className="group block text-sm">
              <span className="flex justify-between">
                <span className="group-hover:text-primary">{category}</span>
                <span className="tabular-nums">{count}</span>
              </span>
              <span className="mt-1.5 block h-2 rounded-sm bg-subtle">
                <motion.span
                  initial={{ scaleX: 0 }}
                  animate={{ scaleX: 1 }}
                  className="block h-2 origin-left rounded-sm bg-primary"
                  style={{ width: `${(count / largest) * 100}%` }}
                />
              </span>
            </Link>
          </li>
        ))}
      </ul>
    </Panel>
  )
}
