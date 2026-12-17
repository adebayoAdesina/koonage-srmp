import { Icon } from '@iconify/react'
import type { ReactNode } from 'react'
import { Link } from 'react-router'
import { buttonVariants } from '@/components/ui/button'
import { Card } from '@/components/ui/card'
import { cn } from '@/lib/utils'

export function Panel({
  title,
  icon,
  seeAll,
  className,
  children,
}: {
  title: string
  icon: string
  seeAll?: string
  className?: string
  children: ReactNode
}) {
  return (
    <Card className={cn('flex min-w-0 flex-col rounded-xl', className)}>
      <div className="mx-4 flex min-h-16 items-center justify-between gap-3 border-b border-border">
        <h2 className="flex items-center gap-2 font-semibold">
          <Icon icon={icon} className="text-lg text-muted-foreground" aria-hidden />
          {title}
        </h2>
        {seeAll && (
          <Link to={seeAll} className={buttonVariants({ variant: 'outline', size: 'sm' })} aria-label={`See all: ${title}`}>
            See all
          </Link>
        )}
      </div>
      <div className="flex-1 p-4">{children}</div>
    </Card>
  )
}
