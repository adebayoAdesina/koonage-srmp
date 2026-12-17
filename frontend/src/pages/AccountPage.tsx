import { useAppSelector } from '@/app/store'
import { PageHeader } from '@/components/layout/PageHeader'
import { Avatar } from '@/components/ui/avatar'
import { Card, CardContent } from '@/components/ui/card'

const ROLE_ABILITIES = {
  Customer: ['Create service requests', 'View your own requests', 'Follow status history'],
  Administrator: ['View all requests', 'Assign requests', 'Update request statuses'],
}

export function AccountPage() {
  const user = useAppSelector((state) => state.auth.user)!

  return (
    <>
      <PageHeader title="Account" subtitle="Your profile and what your role allows" />
      <Card className="max-w-xl rounded-xl">
        <CardContent>
          <div className="flex items-center gap-4">
            <Avatar name={user.name} className="size-14 text-base" />
            <div>
              <p className="font-semibold">{user.name}</p>
              <p className="text-sm text-muted-foreground">{user.email}</p>
            </div>
          </div>
          <h2 className="mt-6 border-t border-border pt-4 text-sm font-semibold">{user.role}</h2>
          <ul className="mt-2 list-disc space-y-1 pl-5 text-sm text-muted-foreground">
            {ROLE_ABILITIES[user.role].map((ability) => (
              <li key={ability}>{ability}</li>
            ))}
          </ul>
        </CardContent>
      </Card>
    </>
  )
}
