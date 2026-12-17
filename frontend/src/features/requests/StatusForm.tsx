import { Form, Formik } from 'formik'
import { toast } from 'sonner'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { Button } from '@/components/ui/button'
import { updateRequestStatus } from './requestsSlice'
import type { ServiceRequest } from './types'
import { NEXT_STATUSES } from './workflow'

export function StatusForm({ request }: { request: ServiceRequest }) {
  const dispatch = useAppDispatch()
  const pending = useAppSelector((state) => state.requests.mutationPending)
  const options = NEXT_STATUSES[request.status]

  if (options.length === 0) {
    return <p className="text-sm text-muted-foreground">Assign this request before changing its status.</p>
  }

  const schema = Yup.object({
    status: Yup.string().oneOf(options).required('Status is required.'),
    note: Yup.string().max(300, 'Note must be 300 characters or fewer.'),
  })

  return (
    <Formik
      enableReinitialize
      initialValues={{ status: options[0], note: '' }}
      validationSchema={schema}
      onSubmit={async (values, { resetForm }) => {
        const result = await dispatch(updateRequestStatus({ id: request.id, ...values }))
        if (updateRequestStatus.fulfilled.match(result)) {
          resetForm()
          toast.success(`Status changed to ${result.payload.status}`)
        } else {
          toast.error('Status not changed', { description: result.payload })
        }
      }}
    >
      <Form noValidate className="space-y-3">
        <FormField label="Move to" name="status" as="select">
          {options.map((status) => (
            <option key={status} value={status}>{status}</option>
          ))}
        </FormField>
        <FormField label="Note (optional, the customer can read it)" name="note" as="textarea" rows={3} />
        <Button type="submit" className="w-full" disabled={pending}>Update status</Button>
      </Form>
    </Formik>
  )
}
