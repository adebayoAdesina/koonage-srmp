import type { ComponentProps } from 'react'
import { cn } from '@/lib/utils'

export const inputClassName =
  'h-10 w-full rounded-md border border-input bg-card px-3 text-sm text-foreground placeholder:text-muted-foreground focus:outline-2 focus:outline-ring disabled:opacity-60'

export function Input({ className, ...props }: ComponentProps<'input'>) {
  return <input className={cn(inputClassName, className)} {...props} />
}
