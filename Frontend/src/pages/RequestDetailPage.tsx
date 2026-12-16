import { Icon } from '@iconify/react'
import { ErrorMessage, Field, Form, Formik } from 'formik'
import { motion, useReducedMotion } from 'framer-motion'
import { useEffect } from 'react'
import { Link, useParams } from 'react-router'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { AppHeader } from '@/components/AppHeader'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { inputClassName } from '@/components/ui/input'
import {
  assignRequest,
  clearMutationError,
  fetchRequestById,
  updateRequestStatus,
} from '@/features/requests/requestsSlice'
import { RequestPriorityBadge, RequestStatusBadge } from '@/features/requests/RequestStatusBadge'
import { formatTimestamp, RequestTimeline } from '@/features/requests/RequestTimeline'
import { REQUEST_STATUSES, type RequestStatus } from '@/features/requests/types'

const assignSchema = Yup.object({
  assignedTo: Yup.string()
    .trim()
    .min(2, 'Assignee name must be at least 2 characters.')
    .required('Assignee is required.'),
})

const statusSchema = Yup.object({
  status: Yup.string().oneOf([...REQUEST_STATUSES]).required('Status is required.'),
  note: Yup.string().max(300, 'Note must be 300 characters or fewer.'),
})

export function RequestDetailPage() {
  const { id } = useParams<{ id: string }>()
  const dispatch = useAppDispatch()
  const user = useAppSelector((state) => state.auth.user)
  const { selected, detailStatus, detailError, mutationPending, mutationError } = useAppSelector(
    (state) => state.requests,
  )
  const reduceMotion = useReducedMotion()

  useEffect(() => {
    dispatch(clearMutationError())
    if (id) {
      dispatch(fetchRequestById(id))
    }
  }, [dispatch, id])

  const isAdmin = user?.role === 'Administrator'

  return (
    <>
      <AppHeader />
      <motion.main
        initial={reduceMotion ? false : { opacity: 0 }}
        animate={{ opacity: 1 }}
        transition={{ duration: 0.16 }}
        className="mx-auto max-w-5xl space-y-6 p-6"
      >
        <Link to="/" className="inline-flex items-center gap-1.5 text-sm text-muted-foreground hover:text-foreground">
          <Icon icon="lucide:arrow-left" aria-hidden />
          Back to dashboard
        </Link>

        {detailStatus === 'loading' && (
          <Card>
            <CardContent className="flex items-center justify-center gap-3 py-12 text-muted-foreground">
              <Icon icon="lucide:loader-2" className="animate-spin text-xl" aria-hidden />
              <span>Loading request details…</span>
            </CardContent>
          </Card>
        )}

        {detailStatus === 'failed' && (
          <Card>
            <CardContent className="space-y-3 py-10 text-center">
              <Icon icon="lucide:alert-circle" className="mx-auto text-3xl text-destructive" aria-hidden />
              <p role="alert" className="text-sm text-destructive">
                {detailError ?? 'Unable to load service request.'}
              </p>
              {id && (
                <Button variant="outline" onClick={() => dispatch(fetchRequestById(id))}>
                  Retry
                </Button>
              )}
            </CardContent>
          </Card>
        )}

        {detailStatus === 'succeeded' && selected && (
          <div className={`grid gap-6 ${isAdmin ? 'lg:grid-cols-3' : ''}`}>
            <div className={`space-y-6 ${isAdmin ? 'lg:col-span-2' : ''}`}>
              <Card>
                <CardHeader className="space-y-2">
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <span className="font-mono text-xs text-muted-foreground">{selected.id}</span>
                    <div className="flex items-center gap-2">
                      <RequestPriorityBadge priority={selected.priority} />
                      <RequestStatusBadge status={selected.status} />
                    </div>
                  </div>
                  <CardTitle className="text-xl">{selected.title}</CardTitle>
                </CardHeader>
                <CardContent className="space-y-4">
                  <p className="whitespace-pre-line text-sm text-foreground">{selected.description}</p>
                  <dl className="grid gap-3 border-t border-border pt-4 text-sm sm:grid-cols-2">
                    <div>
                      <dt className="text-xs text-muted-foreground">Customer</dt>
                      <dd className="font-medium">{selected.customerName}</dd>
                    </div>
                    <div>
                      <dt className="text-xs text-muted-foreground">Category</dt>
                      <dd className="font-medium">{selected.category}</dd>
                    </div>
                    <div>
                      <dt className="text-xs text-muted-foreground">Assigned to</dt>
                      <dd className="font-medium">{selected.assignedTo ?? 'Unassigned'}</dd>
                    </div>
                    <div>
                      <dt className="text-xs text-muted-foreground">Created</dt>
                      <dd className="font-medium">{formatTimestamp(selected.createdAt)}</dd>
                    </div>
                  </dl>
                </CardContent>
              </Card>

              <RequestTimeline currentStatus={selected.status} history={selected.history} />
            </div>

            {isAdmin && (
              <aside className="space-y-6">
                <Card>
                  <CardHeader>
                    <CardTitle>Assign request</CardTitle>
                  </CardHeader>
                  <CardContent>
                    <Formik
                      enableReinitialize
                      initialValues={{ assignedTo: selected.assignedTo ?? '' }}
                      validationSchema={assignSchema}
                      onSubmit={(values) =>
                        dispatch(assignRequest({ id: selected.id, assignedTo: values.assignedTo.trim() }))
                      }
                    >
                      <Form noValidate className="space-y-3">
                        <label className="block text-sm font-medium">
                          Assignee
                          <Field
                            name="assignedTo"
                            type="text"
                            placeholder="e.g. Alex Rivera"
                            className={`mt-1 ${inputClassName}`}
                          />
                          <ErrorMessage
                            name="assignedTo"
                            component="span"
                            className="mt-1 block text-xs text-destructive"
                          />
                        </label>
                        <Button type="submit" className="w-full" disabled={mutationPending}>
                          {mutationPending ? 'Saving…' : 'Save assignment'}
                        </Button>
                      </Form>
                    </Formik>
                  </CardContent>
                </Card>

                <Card>
                  <CardHeader>
                    <CardTitle>Update status</CardTitle>
                  </CardHeader>
                  <CardContent>
                    <Formik
                      enableReinitialize
                      initialValues={{ status: selected.status as RequestStatus, note: '' }}
                      validationSchema={statusSchema}
                      onSubmit={async (values, { resetForm }) => {
                        const result = await dispatch(
                          updateRequestStatus({
                            id: selected.id,
                            status: values.status,
                            note: values.note,
                          }),
                        )
                        if (updateRequestStatus.fulfilled.match(result)) {
                          resetForm({ values: { status: result.payload.status, note: '' } })
                        }
                      }}
                    >
                      <Form noValidate className="space-y-3">
                        <label className="block text-sm font-medium">
                          Status
                          <Field as="select" name="status" className={`mt-1 ${inputClassName}`}>
                            {REQUEST_STATUSES.map((status) => (
                              <option key={status} value={status}>
                                {status}
                              </option>
                            ))}
                          </Field>
                          <ErrorMessage name="status" component="span" className="mt-1 block text-xs text-destructive" />
                        </label>

                        <label className="block text-sm font-medium">
                          Note (optional)
                          <Field
                            as="textarea"
                            name="note"
                            rows={3}
                            placeholder="Context for this status change…"
                            className="mt-1 w-full rounded-md border border-input bg-card p-3 text-sm text-foreground placeholder:text-muted-foreground focus:outline-2 focus:outline-ring"
                          />
                          <ErrorMessage name="note" component="span" className="mt-1 block text-xs text-destructive" />
                        </label>

                        {mutationError && (
                          <p role="alert" className="text-sm text-destructive">
                            {mutationError}
                          </p>
                        )}

                        <Button type="submit" className="w-full" disabled={mutationPending}>
                          {mutationPending ? 'Updating…' : 'Update status'}
                        </Button>
                      </Form>
                    </Formik>
                  </CardContent>
                </Card>
              </aside>
            )}
          </div>
        )}
      </motion.main>
    </>
  )
}
