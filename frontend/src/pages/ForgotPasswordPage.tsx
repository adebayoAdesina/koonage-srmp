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

const schema = Yup.object({
  email: Yup.string().email('Enter a valid email address.').required('Email is required.'),
})

export function ForgotPasswordPage() {
  const dispatch = useAppDispatch()
  const { pending, error } = useAppSelector((state) => state.auth)
  const [sentTo, setSentTo] = useState<string | null>(null)

  useEffect(() => {
    dispatch(clearAuthError())
  }, [dispatch])

  const backToSignIn = (
    <p className="mt-5 text-center text-sm">
      <Link to="/login" className="font-medium text-primary hover:underline">Back to sign in</Link>
    </p>
  )

  if (sentTo) {
    return (
      <AuthLayout title="Check your email" subtitle="The link lets you choose a new password.">
        <div role="status" className="flex gap-3 rounded-lg bg-primary-soft p-4 text-sm">
          <Icon icon="lucide:mail-check" className="shrink-0 text-xl text-primary" aria-hidden />
          {/* Same wording for unknown addresses, so this form cannot reveal who has an account */}
          <p>If an account exists for <strong>{sentTo}</strong>, a reset link is on its way.</p>
        </div>
        <Button variant="outline" className="mt-4 w-full" onClick={() => setSentTo(null)}>
          Use a different email
        </Button>
        {import.meta.env.DEV && (
          <Link to="/reset-password?email=demo@koonage.local&token=demo" className={buttonVariants({ variant: 'ghost', className: 'mt-2 w-full' })}>
            Development: open the reset screen
          </Link>
        )}
        {backToSignIn}
      </AuthLayout>
    )
  }

  return (
    <AuthLayout title="Forgot your password?" subtitle="Enter your email and we will send you a reset link.">
      <Formik
        initialValues={{ email: '' }}
        validationSchema={schema}
        onSubmit={async ({ email }) => {
          const result = await dispatch(requestPasswordReset({ email: email.trim() }))
          if (requestPasswordReset.fulfilled.match(result)) setSentTo(email.trim())
        }}
      >
        {({ values }) => (
          <Form noValidate className="space-y-4">
            <FormField label="Email" name="email" type="email" autoComplete="email" />
            {error && <p role="alert" className="text-sm text-destructive">{error}</p>}
            <Button type="submit" className="w-full" disabled={pending}>
              {pending ? 'Sending…' : 'Send reset link'}
            </Button>
            {import.meta.env.DEV && (
              <Button variant="ghost" type="button" className="w-full" onClick={() => setSentTo(values.email || 'demo@koonage.local')}>
                Development: preview the sent screen
              </Button>
            )}
          </Form>
        )}
      </Formik>
      {backToSignIn}
    </AuthLayout>
  )
}
