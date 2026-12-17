import { Link } from 'react-router'
import { Avatar } from '@/components/ui/avatar'
import { formatDay } from './format'
import { RequestPriorityBadge, RequestStatusBadge } from './RequestStatusBadge'
import type { ServiceRequest } from './types'

export function RequestTable({ requests }: { requests: ServiceRequest[] }) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full min-w-3xl text-left text-sm">
        <thead className="bg-subtle text-xs text-muted-foreground">
          <tr>
            {['Request', 'Category', 'Priority', 'Status', 'Assignee', 'Updated'].map((heading) => (
              <th key={heading} scope="col" className="px-4 py-3 font-medium">{heading}</th>
            ))}
          </tr>
        </thead>
        <tbody>
          {requests.map((request) => (
            <tr key={request.id} className="border-t border-border hover:bg-background">
              <td className="px-4 py-3">
                <Link to={`/requests/${request.id}`} className="font-medium hover:text-primary hover:underline">
                  {request.title}
                </Link>
                <div className="text-xs text-muted-foreground">
                  {request.id} · {request.customerName}
                </div>
              </td>
              <td className="px-4 py-3 text-muted-foreground">{request.category}</td>
              <td className="px-4 py-3"><RequestPriorityBadge priority={request.priority} /></td>
              <td className="px-4 py-3"><RequestStatusBadge status={request.status} /></td>
              <td className="px-4 py-3">
                {request.assignedTo ? (
                  <span className="flex items-center gap-2 whitespace-nowrap">
                    <Avatar name={request.assignedTo} className="size-6" />
                    {request.assignedTo}
                  </span>
                ) : (
                  <span className="text-muted-foreground">Unassigned</span>
                )}
              </td>
              <td className="px-4 py-3 whitespace-nowrap text-muted-foreground">{formatDay(request.updatedAt)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
