import { Form, Formik } from 'formik'
import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { toast } from 'sonner'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { PageHeader } from '@/components/layout/PageHeader'
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogTitle,
} from '@/components/ui/alert-dialog'
import { Button, buttonVariants } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { clearMutationError, createRequest } from '@/features/requests/requestsSlice'
import {
  REQUEST_CATEGORIES,
  REQUEST_PRIORITIES,
  type CreateRequestInput,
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
    .min(10, 'Describe the issue in at least 10 characters.')
    .max(4000, 'Description must be 4000 characters or fewer.')
    .required('Description is required.'),
})

const NEXT_STEPS = [
  { title: 'Submitted', detail: 'Your request joins the administrators’ queue.' },
  { title: 'Assigned', detail: 'An administrator takes ownership of it.' },
  { title: 'In progress', detail: 'Work is under way. Notes appear in the history.' },
  { title: 'Resolved', detail: 'The request is closed with a record of every change.' },
]

export function NewRequestPage() {
  const dispatch = useAppDispatch()
  const navigate = useNavigate()
  const { mutationPending, mutationError } = useAppSelector((state) => state.requests)

  const [draft, setDraft] = useState<CreateRequestInput | null>(null)

  useEffect(() => {
    dispatch(clearMutationError())
  }, [dispatch])

  async function send(input: CreateRequestInput) {
    const result = await dispatch(createRequest(input))
    if (createRequest.fulfilled.match(result)) {
      toast.success('Request sent', { description: `“${result.payload.title}” is now in the queue.` })
      navigate(`/requests/${result.payload.id}`)
    } else {
      toast.error('Request not sent', { description: result.payload })
    }
  }

  return (
    <>
      <PageHeader title="Create a request" subtitle="Tell us what you need and how urgent it is" />
      <div className="grid items-start gap-6 xl:grid-cols-3">
        <Card className="rounded-xl xl:col-span-2">
          <CardContent>
            <Formik
              initialValues={{
                title: '',
                category: 'IT Support' as RequestCategory,
                priority: 'Medium' as RequestPriority,
                description: '',
              }}
              validationSchema={schema}
              onSubmit={(values) =>
                setDraft({ ...values, title: values.title.trim(), description: values.description.trim() })
              }
            >
              <Form noValidate className="space-y-4">
                <FormField label="Title" name="title" placeholder="Short summary of the request" />
                <div className="grid gap-4 sm:grid-cols-2">
                  <FormField label="Category" name="category" as="select">
                    {REQUEST_CATEGORIES.map((category) => (
                      <option key={category} value={category}>{category}</option>
                    ))}
                  </FormField>
                  <FormField label="Priority" name="priority" as="select">
                    {REQUEST_PRIORITIES.map((priority) => (
                      <option key={priority} value={priority}>{priority}</option>
                    ))}
                  </FormField>
                </div>
                <FormField
                  label="Description"
                  name="description"
                  as="textarea"
                  rows={6}
                  placeholder="Include steps, affected systems or deadlines"
                />
                {mutationError && <p role="alert" className="text-sm text-destructive">{mutationError}</p>}
                <div className="flex justify-end gap-3">
                  <Link to="/requests" className={buttonVariants({ variant: 'outline' })}>Cancel</Link>
                  <Button type="submit" disabled={mutationPending}>
                    {mutationPending ? 'Submitting…' : 'Submit request'}
                  </Button>
                </div>
              </Form>
            </Formik>
          </CardContent>
        </Card>

        <AlertDialog open={draft !== null} onOpenChange={(open) => !open && setDraft(null)}>
          <AlertDialogContent>
            <AlertDialogTitle>Send this request?</AlertDialogTitle>
            <AlertDialogDescription className="break-words">
              “{draft?.title}” will be sent to the administrators with {draft?.priority.toLowerCase()} priority.
            </AlertDialogDescription>
            <AlertDialogFooter>
              <AlertDialogCancel>Cancel</AlertDialogCancel>
              <AlertDialogAction onClick={() => draft && send(draft)}>Send request</AlertDialogAction>
            </AlertDialogFooter>
          </AlertDialogContent>
        </AlertDialog>

        <Card className="rounded-xl">
          <CardHeader>
            <CardTitle>What happens next</CardTitle>
          </CardHeader>
          <CardContent>
            <ol className="space-y-4">
              {NEXT_STEPS.map((step, index) => (
                <li key={step.title} className="flex gap-3">
                  <span className="flex size-7 shrink-0 items-center justify-center rounded-full bg-primary-soft text-sm font-semibold text-primary-hover">
                    {index + 1}
                  </span>
                  <div className="text-sm">
                    <p className="font-medium">{step.title}</p>
                    <p className="text-muted-foreground">{step.detail}</p>
                  </div>
                </li>
              ))}
            </ol>
          </CardContent>
        </Card>
      </div>
    </>
  )
}
