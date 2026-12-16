import { ErrorMessage, Field, Form, Formik } from 'formik'
import { motion, useReducedMotion } from 'framer-motion'
import { useEffect } from 'react'
import { Link, Navigate } from 'react-router'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { Button } from '@/components/ui/button'
import { inputClassName } from '@/components/ui/input'
import { clearAuthError, demoSignedIn, login } from '@/features/auth/authSlice'

const schema = Yup.object({
  email: Yup.string().email('Enter a valid email address.').required('Email is required.'),
  password: Yup.string().required('Password is required.'),
})

const fields = [
  { name: 'email', label: 'Email', type: 'email', autoComplete: 'email' },
  { name: 'password', label: 'Password', type: 'password', autoComplete: 'current-password' },
]

export function LoginPage() {
  const dispatch = useAppDispatch()
  const { user, pending, error } = useAppSelector((state) => state.auth)
  const reduceMotion = useReducedMotion()

  useEffect(() => {
    dispatch(clearAuthError())
  }, [dispatch])

  if (user) return <Navigate to="/" replace />

  return (
    <main className="grid min-h-screen lg:grid-cols-2">
      <section className="hidden flex-col justify-center gap-8 bg-primary p-16 text-primary-foreground lg:flex">
        <h2 className="text-4xl font-semibold">Every request, from submitted to resolved.</h2>
        <ol className="max-w-sm rounded-lg bg-card p-6 text-foreground">
          {['Submitted', 'Assigned', 'In progress', 'Resolved'].map((status, step) => (
            <li key={status} className="flex gap-4 border-b border-border py-3 last:border-0">
              <span className="font-mono text-muted-foreground">{step + 1}</span>
              {status}
            </li>
          ))}
        </ol>
      </section>

      <motion.section
        initial={reduceMotion ? false : { opacity: 0 }}
        animate={{ opacity: 1 }}
        transition={{ duration: 0.2 }}
        className="m-auto w-full max-w-sm p-6"
      >
        <h1 className="mb-2 text-2xl font-semibold">Sign in to Koonage</h1>
        <p className="mb-6 text-sm text-muted-foreground">
          Track service requests and status updates.
        </p>

        <Formik
          initialValues={{ email: '', password: '' }}
          validationSchema={schema}
          onSubmit={(credentials) => dispatch(login(credentials))}
        >
          <Form noValidate className="space-y-4">
            {fields.map(({ label, ...input }) => (
              <label key={input.name} className="block text-sm font-medium">
                {label}
                <Field {...input} className={`mt-1 ${inputClassName}`} />
                <ErrorMessage name={input.name} component="span" className="mt-1 block text-xs text-destructive" />
              </label>
            ))}
            {error && <p role="alert" className="text-sm text-destructive">{error}</p>}
            <Button type="submit" className="w-full" disabled={pending}>
              {pending ? 'Signing in…' : 'Sign in'}
            </Button>
          </Form>
        </Formik>

        <p className="mt-5 text-center text-sm text-muted-foreground">
          New to Koonage?{' '}
          <Link to="/register" className="font-medium text-primary hover:underline">
            Create an account
          </Link>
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
      </motion.section>
    </main>
  )
}
