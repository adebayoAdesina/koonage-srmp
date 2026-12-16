import type { ComponentProps } from 'react'
import { cn } from '@/lib/utils'
import { inputClassName } from './input'

export function Select({ className, ...props }: ComponentProps<'select'>) {
  return <select className={cn(inputClassName, className)} {...props} />
}
