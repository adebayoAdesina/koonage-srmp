import { ErrorMessage, Field, Form, Formik } from 'formik'
import { motion, useReducedMotion } from 'framer-motion'
import { useEffect } from 'react'
import { Link, Navigate } from 'react-router'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { Button } from '@/components/ui/button'
import { inputClassName } from '@/components/ui/input'
import { clearAuthError, register, type UserRole } from '@/features/auth/authSlice'

const schema = Yup.object({
  name: Yup.string().trim().min(2, 'Name must be at least 2 characters.').required('Full name is required.'),
  email: Yup.string().email('Enter a valid email address.').required('Email is required.'),
  password: Yup.string().min(8, 'Password must be at least 8 characters.').required('Password is required.'),
  confirmPassword: Yup.string()
    .oneOf([Yup.ref('password')], 'Passwords do not match.')
    .required('Please confirm your password.'),
  role: Yup.string().oneOf(['Customer', 'Administrator']).required('Role is required.'),
})

const textFields = [
  { name: 'name', label: 'Full name', type: 'text', autoComplete: 'name' },
  { name: 'email', label: 'Email', type: 'email', autoComplete: 'email' },
  { name: 'password', label: 'Password', type: 'password', autoComplete: 'new-password' },
  { name: 'confirmPassword', label: 'Confirm password', type: 'password', autoComplete: 'new-password' },
]

export function RegisterPage() {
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
        <h2 className="text-4xl font-semibold">Clear ownership and transparent progress.</h2>
        <p className="max-w-md text-primary-foreground/90">
          Customers submit and track requests in real time. Administrators assign work, update statuses, and maintain a complete audit trail.
        </p>
      </section>

      <motion.section
        initial={reduceMotion ? false : { opacity: 0 }}
        animate={{ opacity: 1 }}
        transition={{ duration: 0.2 }}
        className="m-auto w-full max-w-sm p-6"
      >
        <h1 className="mb-2 text-2xl font-semibold">Create your account</h1>
        <p className="mb-6 text-sm text-muted-foreground">Register to submit or manage service requests.</p>

        <Formik
          initialValues={{
            name: '',
            email: '',
            password: '',
            confirmPassword: '',
            role: 'Customer' as UserRole,
          }}
          validationSchema={schema}
          onSubmit={({ name, email, password, role }) =>
            dispatch(register({ name: name.trim(), email: email.trim(), password, role }))
          }
        >
          <Form noValidate className="space-y-4">
            {textFields.map(({ label, ...input }) => (
              <label key={input.name} className="block text-sm font-medium">
                {label}
                <Field {...input} className={`mt-1 ${inputClassName}`} />
                <ErrorMessage name={input.name} component="span" className="mt-1 block text-xs text-destructive" />
              </label>
            ))}

            <label className="block text-sm font-medium">
              Role
              <Field as="select" name="role" className={`mt-1 ${inputClassName}`}>
                <option value="Customer">Customer</option>
                <option value="Administrator">Administrator</option>
              </Field>
              <ErrorMessage name="role" component="span" className="mt-1 block text-xs text-destructive" />
            </label>

            {error && <p role="alert" className="text-sm text-destructive">{error}</p>}

            <Button type="submit" className="w-full" disabled={pending}>
              {pending ? 'Creating account…' : 'Create account'}
            </Button>
          </Form>
        </Formik>

        <p className="mt-5 text-center text-sm text-muted-foreground">
          Already have an account?{' '}
          <Link to="/login" className="font-medium text-primary hover:underline">
            Sign in
          </Link>
        </p>
      </motion.section>
    </main>
  )
}
