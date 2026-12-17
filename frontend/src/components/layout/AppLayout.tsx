import { Icon } from '@iconify/react'
import { motion, useReducedMotion } from 'framer-motion'
import { useEffect, useRef, useState } from 'react'
import { Outlet, useLocation } from 'react-router'
import { toast } from 'sonner'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { Button } from '@/components/ui/button'
import { welcomed } from '@/features/auth/authSlice'
import { Sidebar } from './Sidebar'
import { SignOutDialog } from './SignOutDialog'

export function AppLayout() {
  const drawer = useRef<HTMLDialogElement>(null)
  const { pathname } = useLocation()
  const reduceMotion = useReducedMotion()
  const [confirmingSignOut, setConfirmingSignOut] = useState(false)
  const userName = useAppSelector((state) => state.auth.user?.name)

  const justSignedIn = useAppSelector((state) => state.auth.justSignedIn)
  const dispatch = useAppDispatch()

  // the id stops StrictMode showing the greeting twice
  useEffect(() => {
    if (!justSignedIn) return
    toast.success(`Welcome, ${userName}`, { id: 'welcome', description: 'You are signed in to Koonage.' })
    dispatch(welcomed())
  }, [dispatch, justSignedIn, userName])

  // The drawer sits in the browser's top layer, so it must close or it would cover the confirmation
  function askToSignOut() {
    drawer.current?.close()
    setConfirmingSignOut(true)
  }

  return (
    <div className="min-h-screen lg:grid lg:grid-cols-[16rem_1fr]">
      <aside className="sticky top-0 hidden h-screen border-r border-border bg-card lg:block">
        <Sidebar onSignOut={askToSignOut} />
      </aside>

      <div className="min-w-0">
        <div className="flex items-center justify-between border-b border-border bg-card px-4 py-2 lg:hidden">
          <span className="font-semibold">Koonage</span>
          <Button variant="ghost" size="icon" aria-label="Open menu" onClick={() => drawer.current?.showModal()}>
            <Icon icon="lucide:menu" className="text-xl" aria-hidden />
          </Button>
        </div>

        <motion.main
          key={pathname}
          initial={reduceMotion ? false : { opacity: 0 }}
          animate={{ opacity: 1 }}
          transition={{ duration: 0.16 }}
          className="space-y-6 p-4 sm:p-6 lg:p-8"
        >
          <Outlet />
        </motion.main>
      </div>

      <dialog
        ref={drawer}
        aria-label="Menu"
        onClick={(event) => event.target === drawer.current && drawer.current?.close()}
        className="m-0 h-full max-h-none w-72 bg-card text-foreground backdrop:bg-foreground/40"
      >
        <Sidebar onNavigate={() => drawer.current?.close()} onSignOut={askToSignOut} />
      </dialog>

      <SignOutDialog open={confirmingSignOut} onOpenChange={setConfirmingSignOut} />
    </div>
  )
}
