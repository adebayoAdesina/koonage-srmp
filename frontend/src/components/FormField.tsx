import { ErrorMessage, Field, type FieldAttributes } from 'formik'
import { inputClassName } from '@/components/ui/input'
import { cn } from '@/lib/utils'

export function FormField({ label, name, className, ...props }: FieldAttributes<any> & { label: string; name: string }) {
  return (
    <label className="block text-sm font-medium">
      {label}
      <Field
        name={name}
        className={cn(inputClassName, 'mt-1', props.as === 'textarea' && 'h-auto py-2', className)}
        {...props}
      />
      <ErrorMessage name={name} component="span" className="mt-1 block text-xs font-normal text-destructive" />
    </label>
  )
}
