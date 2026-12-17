import { Icon } from '@iconify/react'
import { Form, Formik } from 'formik'
import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { Button, buttonVariants } from '@/components/ui/button'
import { AuthLayout } from '@/features/auth/AuthLayout'
import { clearAuthError, requestPasswordReset } from '@/features/auth/authSlice'
import { NewPasswordForm } from '@/features/auth/NewPasswordForm'

const schema = Yup.object({
  email: Yup.string().email('Enter a valid email address.').required('Email is required.'),
})

export function ForgotPasswordPage() {
  const dispatch = useAppDispatch()
  const { pending, error } = useAppSelector((state) => state.auth)
  // token is only returned when the API allows resetting without email
  const [found, setFound] = useState<{ email: string; token: string | null } | null>(null)
  const [done, setDone] = useState(false)

  useEffect(() => {
    dispatch(clearAuthError())
  }, [dispatch])

  const backToSignIn = (
    <p className="mt-5 text-center text-sm">
      <Link to="/login" className="font-medium text-primary hover:underline">Back to sign in</Link>
    </p>
  )

  if (done) {
    return (
      <AuthLayout title="Password changed" subtitle="Sign in with your new password.">
        <Link to="/login" className={buttonVariants({ className: 'w-full' })}>Go to sign in</Link>
      </AuthLayout>
    )
  }

  if (found?.token) {
    return (
      <AuthLayout title="Choose a new password" subtitle={`For ${found.email}`}>
        <NewPasswordForm email={found.email} token={found.token} onDone={() => setDone(true)} />
        {backToSignIn}
      </AuthLayout>
    )
  }

  if (found) {
    return (
      <AuthLayout title="Check your email" subtitle="The link lets you choose a new password.">
        <div role="status" className="flex gap-3 rounded-lg bg-primary-soft p-4 text-sm">
          <Icon icon="lucide:mail-check" className="shrink-0 text-xl text-primary" aria-hidden />
          {/* Same wording for unknown addresses, so this form cannot reveal who has an account */}
          <p>If an account exists for <strong>{found.email}</strong>, a reset link is on its way.</p>
        </div>
        <Button variant="outline" className="mt-4 w-full" onClick={() => setFound(null)}>
          Use a different email
        </Button>
        {backToSignIn}
      </AuthLayout>
    )
  }

  return (
    <AuthLayout title="Forgot your password?" subtitle="Enter the email on your account.">
      <Formik
        initialValues={{ email: '' }}
        validationSchema={schema}
        onSubmit={async (values) => {
          const email = values.email.trim()
          const result = await dispatch(requestPasswordReset({ email }))
          if (requestPasswordReset.fulfilled.match(result)) setFound({ email, token: result.payload })
        }}
      >
        <Form noValidate className="space-y-4">
          <FormField label="Email" name="email" type="email" autoComplete="email" />
          {error && <p role="alert" className="text-sm text-destructive">{error}</p>}
          <Button type="submit" className="w-full" disabled={pending}>
            {pending ? 'Checking…' : 'Continue'}
          </Button>
        </Form>
      </Formik>
      {backToSignIn}
    </AuthLayout>
  )
}
