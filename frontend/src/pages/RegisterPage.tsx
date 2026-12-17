import { Form, Formik } from 'formik'
import { useEffect } from 'react'
import { Link, Navigate } from 'react-router'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { Button } from '@/components/ui/button'
import { AuthLayout } from '@/features/auth/AuthLayout'
import { clearAuthError, register } from '@/features/auth/authSlice'
import { newPasswordFields } from '@/features/auth/passwordSchema'

const schema = Yup.object({
  name: Yup.string().trim().min(2, 'Name must be at least 2 characters.').required('Full name is required.'),
  email: Yup.string().email('Enter a valid email address.').required('Email is required.'),
  ...newPasswordFields,
})

export function RegisterPage() {
  const dispatch = useAppDispatch()
  const { user, pending, error } = useAppSelector((state) => state.auth)

  useEffect(() => {
    dispatch(clearAuthError())
  }, [dispatch])

  if (user) return <Navigate to="/" replace />

  return (
    <AuthLayout title="Create your account" subtitle="Submit service requests and follow their progress.">
      <Formik
        initialValues={{ name: '', email: '', password: '', confirmPassword: '' }}
        validationSchema={schema}
        onSubmit={({ name, email, password, confirmPassword }) =>
          dispatch(register({ name: name.trim(), email: email.trim(), password, confirmPassword }))
        }
      >
        <Form noValidate className="space-y-4">
          <FormField label="Full name" name="name" autoComplete="name" />
          <FormField label="Email" name="email" type="email" autoComplete="email" />
          <FormField label="Password" name="password" type="password" autoComplete="new-password" />
          <FormField label="Confirm password" name="confirmPassword" type="password" autoComplete="new-password" />
          {error && <p role="alert" className="text-sm text-destructive">{error}</p>}
          <Button type="submit" className="w-full" disabled={pending}>
            {pending ? 'Creating account…' : 'Create account'}
          </Button>
        </Form>
      </Formik>

      <p className="mt-5 text-center text-sm text-muted-foreground">
        Already have an account?{' '}
        <Link to="/login" className="font-medium text-primary hover:underline">Sign in</Link>
      </p>
    </AuthLayout>
  )
}
