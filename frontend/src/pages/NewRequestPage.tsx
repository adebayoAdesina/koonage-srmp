import { Icon } from '@iconify/react'
import { ErrorMessage, Field, Form, Formik } from 'formik'
import { motion, useReducedMotion } from 'framer-motion'
import { useEffect } from 'react'
import { Link, useNavigate } from 'react-router'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { AppHeader } from '@/components/AppHeader'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { inputClassName } from '@/components/ui/input'
import { clearMutationError, createRequest } from '@/features/requests/requestsSlice'
import {
  REQUEST_CATEGORIES,
  REQUEST_PRIORITIES,
  type RequestCategory,
  type RequestPriority,
} from '@/features/requests/types'

const schema = Yup.object({
  title: Yup.string()
    .trim()
    .min(5, 'Title must be at least 5 characters.')
    .max(120, 'Title must be 120 characters or fewer.')
    .required('Title is required.'),
  category: Yup.string().oneOf([...REQUEST_CATEGORIES]).required('Category is required.'),
  priority: Yup.string().oneOf([...REQUEST_PRIORITIES]).required('Priority is required.'),
  description: Yup.string()
    .trim()
    .min(10, 'Please provide at least 10 characters describing the issue.')
    .required('Description is required.'),
})

export function NewRequestPage() {
  const dispatch = useAppDispatch()
  const navigate = useNavigate()
  const { mutationPending, mutationError } = useAppSelector((state) => state.requests)
  const reduceMotion = useReducedMotion()

  useEffect(() => {
    dispatch(clearMutationError())
  }, [dispatch])

  return (
    <>
      <AppHeader />
      <motion.main
        initial={reduceMotion ? false : { opacity: 0 }}
        animate={{ opacity: 1 }}
        transition={{ duration: 0.16 }}
        className="mx-auto max-w-2xl space-y-6 p-6"
      >
        <Link to="/" className="inline-flex items-center gap-1.5 text-sm text-muted-foreground hover:text-foreground">
          <Icon icon="lucide:arrow-left" aria-hidden />
          Back to dashboard
        </Link>

        <Card>
          <CardHeader>
            <CardTitle>Submit a service request</CardTitle>
          </CardHeader>
          <CardContent>
            <Formik
              initialValues={{
                title: '',
                category: 'IT Support' as RequestCategory,
                priority: 'Medium' as RequestPriority,
                description: '',
              }}
              validationSchema={schema}
              onSubmit={async (values) => {
                const result = await dispatch(
                  createRequest({
                    title: values.title.trim(),
                    description: values.description.trim(),
                    category: values.category,
                    priority: values.priority,
                  }),
                )
                if (createRequest.fulfilled.match(result)) {
                  navigate(`/requests/${result.payload.id}`)
                }
              }}
            >
              <Form noValidate className="space-y-4">
                <label className="block text-sm font-medium">
                  Title
                  <Field
                    name="title"
                    type="text"
                    placeholder="Short summary of the request"
                    className={`mt-1 ${inputClassName}`}
                  />
                  <ErrorMessage name="title" component="span" className="mt-1 block text-xs text-destructive" />
                </label>

                <div className="grid gap-4 sm:grid-cols-2">
                  <label className="block text-sm font-medium">
                    Category
                    <Field as="select" name="category" className={`mt-1 ${inputClassName}`}>
                      {REQUEST_CATEGORIES.map((category) => (
                        <option key={category} value={category}>
                          {category}
                        </option>
                      ))}
                    </Field>
                    <ErrorMessage name="category" component="span" className="mt-1 block text-xs text-destructive" />
                  </label>

                  <label className="block text-sm font-medium">
                    Priority
                    <Field as="select" name="priority" className={`mt-1 ${inputClassName}`}>
                      {REQUEST_PRIORITIES.map((priority) => (
                        <option key={priority} value={priority}>
                          {priority}
                        </option>
                      ))}
                    </Field>
                    <ErrorMessage name="priority" component="span" className="mt-1 block text-xs text-destructive" />
                  </label>
                </div>

                <label className="block text-sm font-medium">
                  Description
                  <Field
                    as="textarea"
                    name="description"
                    rows={5}
                    placeholder="Include steps, affected systems, or deadlines…"
                    className="mt-1 min-h-28 w-full rounded-md border border-input bg-card p-3 text-sm text-foreground placeholder:text-muted-foreground focus:outline-2 focus:outline-ring"
                  />
                  <ErrorMessage name="description" component="span" className="mt-1 block text-xs text-destructive" />
                </label>

                {mutationError && (
                  <p role="alert" className="text-sm text-destructive">
                    {mutationError}
                  </p>
                )}

                <div className="flex justify-end gap-3 pt-2">
                  <Link
                    to="/"
                    className="inline-flex h-10 items-center justify-center rounded-md border border-input bg-card px-4 text-sm font-medium hover:bg-background"
                  >
                    Cancel
                  </Link>
                  <Button type="submit" disabled={mutationPending}>
                    {mutationPending ? 'Submitting…' : 'Submit request'}
                  </Button>
                </div>
              </Form>
            </Formik>
          </CardContent>
        </Card>
      </motion.main>
    </>
  )
}
