import { Form, Formik } from 'formik'
import * as Yup from 'yup'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { FormField } from '@/components/FormField'
import { Button } from '@/components/ui/button'
import { resetPassword } from './authSlice'
import { PasswordChecklist } from './PasswordChecklist'
import { newPasswordFields } from './passwordSchema'

const schema = Yup.object(newPasswordFields)

export function NewPasswordForm({ email, token, onDone }: { email: string; token: string; onDone: () => void }) {
  const dispatch = useAppDispatch()
  const { pending, error } = useAppSelector((state) => state.auth)

  return (
    <Formik
      initialValues={{ password: '', confirmPassword: '' }}
      validationSchema={schema}
      onSubmit={async (values) => {
        const result = await dispatch(resetPassword({ email, token, ...values }))
        if (resetPassword.fulfilled.match(result)) onDone()
      }}
    >
      {({ values }) => (
        <Form noValidate className="space-y-4">
          <FormField label="New password" name="password" type="password" autoComplete="new-password" />
          <PasswordChecklist password={values.password} />
          <FormField label="Confirm new password" name="confirmPassword" type="password" autoComplete="new-password" />
          {error && <p role="alert" className="text-sm text-destructive">{error}</p>}
          <Button type="submit" className="w-full" disabled={pending}>
            {pending ? 'Saving…' : 'Change password'}
          </Button>
        </Form>
      )}
    </Formik>
  )
}
