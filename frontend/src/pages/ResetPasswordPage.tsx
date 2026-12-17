import { useEffect, useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import { useAppDispatch } from '@/app/store'
import { buttonVariants } from '@/components/ui/button'
import { AuthLayout } from '@/features/auth/AuthLayout'
import { clearAuthError } from '@/features/auth/authSlice'
import { NewPasswordForm } from '@/features/auth/NewPasswordForm'

export function ResetPasswordPage() {
  const dispatch = useAppDispatch()
  const [params] = useSearchParams()
  const [done, setDone] = useState(false)
  const email = params.get('email')
  const token = params.get('token')

  useEffect(() => {
    dispatch(clearAuthError())
  }, [dispatch])

  if (done) {
    return (
      <AuthLayout title="Password changed" subtitle="Sign in with your new password.">
        <Link to="/login" className={buttonVariants({ className: 'w-full' })}>Go to sign in</Link>
      </AuthLayout>
    )
  }

  if (!email || !token) {
    return (
      <AuthLayout title="This link is not valid" subtitle="It may be incomplete. Request a new one.">
        <Link to="/forgot-password" className={buttonVariants({ className: 'w-full' })}>Request a new link</Link>
      </AuthLayout>
    )
  }

  return (
    <AuthLayout title="Choose a new password" subtitle={`For ${email}`}>
      <NewPasswordForm email={email} token={token} onDone={() => setDone(true)} />
      <p className="mt-5 text-center text-sm">
        <Link to="/forgot-password" className="font-medium text-primary hover:underline">Request a new link</Link>
      </p>
    </AuthLayout>
  )
}
