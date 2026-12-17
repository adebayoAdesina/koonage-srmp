import { Icon } from '@iconify/react'
import { Link, NavLink } from 'react-router'
import { useAppSelector } from '@/app/store'
import { Avatar } from '@/components/ui/avatar'
import type { UserRole } from '@/features/auth/authSlice'
import { cn } from '@/lib/utils'

const NAV_ITEMS: { to: string; label: string; icon: string; role?: UserRole }[] = [
  { to: '/', label: 'Dashboard', icon: 'lucide:layout-dashboard' },
  { to: '/requests', label: 'Requests', icon: 'lucide:inbox' },
  { to: '/requests/new', label: 'New request', icon: 'lucide:square-plus', role: 'Customer' },
  { to: '/team', label: 'Team', icon: 'lucide:users', role: 'Administrator' },
  { to: '/account', label: 'Account', icon: 'lucide:circle-user' },
]

const SAVED_VIEWS = [
  { to: '/requests?priority=Urgent', label: 'Urgent', dot: 'bg-destructive' },
  { to: '/requests?assignee=unassigned', label: 'Unassigned', dot: 'bg-warning' },
  { to: '/requests?status=Resolved', label: 'Resolved', dot: 'bg-success' },
]

export function Sidebar({ onNavigate, onSignOut }: { onNavigate?: () => void; onSignOut: () => void }) {
  const { user, isDemo } = useAppSelector((state) => state.auth)
  if (!user) return null

  return (
    <div className="flex h-full flex-col gap-6 overflow-y-auto p-4">
      <Link to="/" onClick={onNavigate} className="flex items-center gap-3 border-b border-border pb-4">
        <span className="flex size-10 items-center justify-center rounded-lg bg-primary text-xl text-primary-foreground">
          <Icon icon="lucide:layers" aria-hidden />
        </span>
        <span>
          <span className="block font-semibold">Koonage</span>
          <span className="block text-xs text-muted-foreground">Service desk</span>
        </span>
      </Link>

      <nav aria-label="Primary" className="space-y-1">
        {NAV_ITEMS.filter((item) => !item.role || item.role === user.role).map((item) => (
          <NavLink
            key={item.to}
            to={item.to}
            end={item.to === '/' || item.to === '/requests'}
            onClick={onNavigate}
            className={({ isActive }) =>
              cn(
                'flex h-10 items-center gap-3 rounded-md border-l-2 px-3 text-sm transition-colors',
                isActive
                  ? 'border-primary bg-primary-soft font-medium text-primary-hover'
                  : 'border-transparent text-muted-foreground hover:bg-subtle hover:text-foreground',
              )
            }
          >
            <Icon icon={item.icon} className="text-lg" aria-hidden />
            {item.label}
          </NavLink>
        ))}
      </nav>

      <div>
        <p className="px-3 text-xs font-medium text-muted-foreground">Views</p>
        <ul className="mt-2">
          {SAVED_VIEWS.map((view) => (
            <li key={view.label}>
              <Link
                to={view.to}
                onClick={onNavigate}
                className="flex h-9 items-center gap-3 rounded-md px-3 text-sm text-muted-foreground hover:bg-subtle hover:text-foreground"
              >
                <span className={cn('size-2 rounded-full', view.dot)} />
                {view.label}
              </Link>
            </li>
          ))}
        </ul>
      </div>

      <div className="mt-auto space-y-3 border-t border-border pt-4">
        <div className="flex items-center gap-3">
          <Avatar name={user.name} />
          <div className="min-w-0">
            <p className="truncate text-sm font-medium">{user.name}</p>
            <p className="truncate text-xs text-muted-foreground">
              {user.role}
              {isDemo && ' · Demo data'}
            </p>
          </div>
        </div>
        <button
          type="button"
          onClick={onSignOut}
          className="flex h-9 w-full items-center gap-3 rounded-md px-3 text-sm text-muted-foreground hover:bg-subtle hover:text-foreground"
        >
          <Icon icon="lucide:log-out" aria-hidden />
          Sign out
        </button>
      </div>
    </div>
  )
}
