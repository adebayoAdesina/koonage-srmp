import { Form, Formik } from 'formik'
import { useEffect } from 'react'
import { toast } from 'sonner'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { Button } from '@/components/ui/button'
import { fetchTeam } from '@/features/team/teamSlice'
import { assignRequest } from './requestsSlice'
import type { ServiceRequest } from './types'

const schema = Yup.object({
  assigneeId: Yup.string().required('Choose an assignee.'),
})

export function AssignForm({ request }: { request: ServiceRequest }) {
  const dispatch = useAppDispatch()
  const mutationPending = useAppSelector((state) => state.requests.mutationPending)
  const team = useAppSelector((state) => state.team)

  useEffect(() => {
    dispatch(fetchTeam())
  }, [dispatch])


  if (request.status === 'Resolved') {
    return <p className="text-sm text-muted-foreground">Reopen this request to change who it is assigned to.</p>
  }

  return (
    <Formik
      enableReinitialize
      initialValues={{ assigneeId: request.assignedToId ?? '' }}
      validationSchema={schema}
      onSubmit={async ({ assigneeId }) => {
        const assigneeName = team.members.find((member) => member.id === assigneeId)?.name ?? ''
        const result = await dispatch(assignRequest({ id: request.id, assigneeId, assigneeName }))
        if (assignRequest.fulfilled.match(result)) toast.success(`Assigned to ${assigneeName}`)
        else toast.error('Not assigned', { description: result.payload })
      }}
    >
      <Form noValidate className="space-y-3">
        <FormField label="Assignee" name="assigneeId" as="select">
          <option value="">Choose a team member</option>
          {team.members.map((member) => (
            <option key={member.id} value={member.id}>{member.name}</option>
          ))}
        </FormField>
        {team.status === 'failed' && (
          <p role="alert" className="text-sm text-destructive">Unable to load the team. Reload the page to try again.</p>
        )}
        <Button type="submit" className="w-full" disabled={mutationPending}>Save assignment</Button>
      </Form>
    </Formik>
  )
}
