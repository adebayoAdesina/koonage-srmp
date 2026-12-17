import { Form, Formik } from 'formik'
import { useEffect, useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { Button, buttonVariants } from '@/components/ui/button'
import { AuthLayout } from '@/features/auth/AuthLayout'
import { clearAuthError, resetPassword } from '@/features/auth/authSlice'
import { newPasswordFields } from '@/features/auth/passwordSchema'

const schema = Yup.object(newPasswordFields)

export function ResetPasswordPage() {
  const dispatch = useAppDispatch()
  const { pending, error } = useAppSelector((state) => state.auth)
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
      <Formik
        initialValues={{ password: '', confirmPassword: '' }}
        validationSchema={schema}
        onSubmit={async ({ password }) => {
          const result = await dispatch(resetPassword({ email, token, password }))
          if (resetPassword.fulfilled.match(result)) setDone(true)
        }}
      >
        <Form noValidate className="space-y-4">
          <FormField label="New password" name="password" type="password" autoComplete="new-password" />
          <FormField label="Confirm new password" name="confirmPassword" type="password" autoComplete="new-password" />
          {error && <p role="alert" className="text-sm text-destructive">{error}</p>}
          <Button type="submit" className="w-full" disabled={pending}>
            {pending ? 'Saving…' : 'Change password'}
          </Button>
        </Form>
      </Formik>
      <p className="mt-5 text-center text-sm">
        <Link to="/forgot-password" className="font-medium text-primary hover:underline">Request a new link</Link>
      </p>
    </AuthLayout>
  )
}
