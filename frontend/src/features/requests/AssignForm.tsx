import { Form, Formik } from 'formik'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { Button } from '@/components/ui/button'
import { assigneeWorkload } from './requestStats'
import { assignRequest } from './requestsSlice'
import type { ServiceRequest } from './types'

const schema = Yup.object({
  assignedTo: Yup.string().trim().min(2, 'Enter at least 2 characters.').required('Choose an assignee.'),
})

export function AssignForm({ request }: { request: ServiceRequest }) {
  const dispatch = useAppDispatch()
  const { items, mutationPending } = useAppSelector((state) => state.requests)

  return (
    <Formik
      enableReinitialize
      initialValues={{ assignedTo: request.assignedTo ?? '' }}
      validationSchema={schema}
      onSubmit={(values) => dispatch(assignRequest({ id: request.id, assignedTo: values.assignedTo.trim() }))}
    >
      <Form noValidate className="space-y-3">
        <FormField label="Assignee" name="assignedTo" list="known-assignees" placeholder="e.g. Alex Rivera" />
        <datalist id="known-assignees">
          {assigneeWorkload(items).map(({ name }) => (
            <option key={name} value={name} />
          ))}
        </datalist>
        <Button type="submit" className="w-full" disabled={mutationPending}>Save assignment</Button>
      </Form>
    </Formik>
  )
}
