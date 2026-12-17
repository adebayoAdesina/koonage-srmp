import { Icon } from '@iconify/react'
import { cn } from '@/lib/utils'
import { PASSWORD_RULES } from './passwordSchema'

export function PasswordChecklist({ password }: { password: string }) {
  return (
    <ul aria-label="Password requirements" className="space-y-1 text-xs">
      {PASSWORD_RULES.map(({ label, pattern }) => {
        const met = pattern.test(password)
        return (
          <li
            key={label}
            className={cn('flex items-center gap-2 transition-colors', met ? 'text-success' : 'text-muted-foreground')}
          >
            <Icon icon={met ? 'lucide:circle-check' : 'lucide:circle'} className="text-sm" aria-hidden />
            {label}
            <span className="sr-only">{met ? '(met)' : '(not met)'}</span>
          </li>
        )
      })}
    </ul>
  )
}
