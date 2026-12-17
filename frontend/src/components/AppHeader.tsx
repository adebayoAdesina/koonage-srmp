import { Icon } from '@iconify/react'
import { Link } from 'react-router'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { logout } from '@/features/auth/authSlice'

export function AppHeader() {
  const dispatch = useAppDispatch()
  const { user, isDemo } = useAppSelector((state) => state.auth)

  return (
    <header className="border-b border-border bg-card">
      <div className="mx-auto flex max-w-6xl items-center justify-between gap-4 px-6 py-3">
        <div className="flex items-center gap-6">
          <Link to="/" className="flex items-center gap-2 font-semibold text-foreground">
            <Icon icon="lucide:layers" className="text-lg text-primary" aria-hidden />
            <span>Koonage</span>
          </Link>
          <nav aria-label="Primary" className="flex items-center gap-4 text-sm">
            <Link to="/" className="text-muted-foreground hover:text-foreground">
              Dashboard
            </Link>
            {user?.role === 'Customer' && (
              <Link to="/requests/new" className="text-muted-foreground hover:text-foreground">
                New request
              </Link>
            )}
          </nav>
        </div>

        <div className="flex items-center gap-3">
          {user && (
            <div className="hidden items-center gap-2 text-sm sm:flex">
              <span className="font-medium text-foreground">{user.name}</span>
              <Badge variant={user.role === 'Administrator' ? 'primary' : 'neutral'}>{user.role}</Badge>
              {isDemo && <Badge variant="muted">Demo</Badge>}
            </div>
          )}
          <Button variant="outline" onClick={() => dispatch(logout())}>
            <Icon icon="lucide:log-out" aria-hidden />
            Sign out
          </Button>
        </div>
      </div>
    </header>
  )
}
