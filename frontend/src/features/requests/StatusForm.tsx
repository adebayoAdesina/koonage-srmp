import { Form, Formik } from 'formik'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { Button } from '@/components/ui/button'
import { updateRequestStatus } from './requestsSlice'
import { REQUEST_STATUSES, type ServiceRequest } from './types'

const schema = Yup.object({
  status: Yup.string().oneOf([...REQUEST_STATUSES]).required('Status is required.'),
  note: Yup.string().max(300, 'Note must be 300 characters or fewer.'),
})

export function StatusForm({ request }: { request: ServiceRequest }) {
  const dispatch = useAppDispatch()
  const pending = useAppSelector((state) => state.requests.mutationPending)

  return (
    <Formik
      enableReinitialize
      initialValues={{ status: request.status, note: '' }}
      validationSchema={schema}
      onSubmit={async (values, { resetForm }) => {
        const result = await dispatch(updateRequestStatus({ id: request.id, ...values }))
        if (updateRequestStatus.fulfilled.match(result)) {
          resetForm({ values: { status: result.payload.status, note: '' } })
        }
      }}
    >
      <Form noValidate className="space-y-3">
        <FormField label="Status" name="status" as="select">
          {REQUEST_STATUSES.map((status) => (
            <option key={status} value={status}>{status}</option>
          ))}
        </FormField>
        <FormField label="Note (optional)" name="note" as="textarea" rows={3} />
        <Button type="submit" className="w-full" disabled={pending}>Update status</Button>
      </Form>
    </Formik>
  )
}
