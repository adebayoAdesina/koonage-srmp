import { Form, Formik } from 'formik'
import { useEffect } from 'react'
import { Link, Navigate } from 'react-router'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { Button } from '@/components/ui/button'
import { AuthLayout } from '@/features/auth/AuthLayout'
import { clearAuthError, demoSignedIn, login } from '@/features/auth/authSlice'

const schema = Yup.object({
  email: Yup.string().email('Enter a valid email address.').required('Email is required.'),
  password: Yup.string().required('Password is required.'),
})

export function LoginPage() {
  const dispatch = useAppDispatch()
  const { user, pending, error } = useAppSelector((state) => state.auth)

  useEffect(() => {
    dispatch(clearAuthError())
  }, [dispatch])

  if (user) return <Navigate to="/" replace />

  return (
    <AuthLayout title="Sign in" subtitle="Track service requests and their progress.">
      <Formik
        initialValues={{ email: '', password: '' }}
        validationSchema={schema}
        onSubmit={(credentials) => dispatch(login(credentials))}
      >
        <Form noValidate className="space-y-4">
          <FormField label="Email" name="email" type="email" autoComplete="email" />
          <FormField label="Password" name="password" type="password" autoComplete="current-password" />
          <p className="text-right text-sm">
            <Link to="/forgot-password" className="font-medium text-primary hover:underline">Forgot password?</Link>
          </p>
          {error && <p role="alert" className="text-sm text-destructive">{error}</p>}
          <Button type="submit" className="w-full" disabled={pending}>
            {pending ? 'Signing in…' : 'Sign in'}
          </Button>
        </Form>
      </Formik>

      <p className="mt-5 text-center text-sm text-muted-foreground">
        New to Koonage?{' '}
        <Link to="/register" className="font-medium text-primary hover:underline">Create an account</Link>
      </p>

      {import.meta.env.DEV && (
        <div className="mt-6 space-y-2 border-t border-border pt-4">
          <p className="text-xs text-muted-foreground">Development shortcuts</p>
          <div className="grid grid-cols-2 gap-2">
            <Button variant="outline" type="button" onClick={() => dispatch(demoSignedIn('Customer'))}>
              Demo customer
            </Button>
            <Button variant="outline" type="button" onClick={() => dispatch(demoSignedIn('Administrator'))}>
              Demo admin
            </Button>
          </div>
        </div>
      )}
    </AuthLayout>
  )
}
