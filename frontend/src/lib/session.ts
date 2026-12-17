import type { User } from '@/features/auth/authSlice'

export type Session = { user: User; accessToken: string; refreshToken: string }

const KEY = 'koonage.session'

// sessionStorage survives a reload and is cleared when the tab closes. Scripts on the page can read it.
export function readSession(): Session | null {
  const stored = sessionStorage.getItem(KEY)
  return stored ? (JSON.parse(stored) as Session) : null
}

export const saveSession = (session: Session) => sessionStorage.setItem(KEY, JSON.stringify(session))

export const clearSession = () => sessionStorage.removeItem(KEY)
