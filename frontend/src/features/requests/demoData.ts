import type { RequestStatus, ServiceRequest, StatusHistoryEntry } from './types'

type Seed = Omit<ServiceRequest, 'createdAt' | 'updatedAt' | 'history'> & {
  steps: [status: RequestStatus, changedBy: string, changedAt: string, note?: string][]
}

function fromSeed({ steps, ...request }: Seed): ServiceRequest {
  const history: StatusHistoryEntry[] = steps.map(([status, changedBy, changedAt, note], step) => ({
    id: `${request.id}-${step}`,
    status,
    changedBy,
    changedAt,
    note,
  }))
  return { ...request, history, createdAt: history[0].changedAt, updatedAt: history[history.length - 1].changedAt }
}

export const DEMO_REQUESTS: ServiceRequest[] = (
  [
    {
      id: 'SR-1001',
      title: 'VPN access for remote onboarding',
      description: 'Need VPN credentials provisioned before Monday start date.',
      category: 'Access',
      priority: 'High',
      status: 'In Progress',
      customerName: 'Demo Customer',
      assignedTo: 'Alex Rivera',
      steps: [
        ['Submitted', 'Demo Customer', '2026-12-14T09:15:00Z'],
        ['Assigned', 'Demo Admin', '2026-12-14T10:00:00Z', 'Assigned to Alex Rivera'],
        ['In Progress', 'Alex Rivera', '2026-12-15T11:30:00Z', 'Provisioning certificate'],
      ],
    },
    {
      id: 'SR-1002',
      title: 'Conference room projector flickering',
      description: 'Room 3B HDMI input drops every few minutes during presentations.',
      category: 'Facilities',
      priority: 'Medium',
      status: 'Submitted',
      customerName: 'Demo Customer',
      assignedTo: null,
      steps: [['Submitted', 'Demo Customer', '2026-12-15T14:20:00Z']],
    },
    {
      id: 'SR-1003',
      title: 'Duplicate invoice charge for November',
      description: 'Account #4421 shows two identical charges on the November statement.',
      category: 'Billing',
      priority: 'Urgent',
      status: 'Resolved',
      customerName: 'Jordan Lee',
      assignedTo: 'Demo Admin',
      steps: [
        ['Submitted', 'Jordan Lee', '2026-12-10T08:00:00Z'],
        ['Assigned', 'Demo Admin', '2026-12-10T09:10:00Z', 'Assigned to Demo Admin'],
        ['Resolved', 'Demo Admin', '2026-12-12T16:45:00Z', 'Refund issued and confirmed'],
      ],
    },
    {
      id: 'SR-1004',
      title: 'Payroll portal rejects my password',
      description: 'The portal reports an invalid password after the reset on Friday.',
      category: 'IT Support',
      priority: 'Urgent',
      status: 'Assigned',
      customerName: 'Amara Okafor',
      assignedTo: 'Priya Nair',
      steps: [
        ['Submitted', 'Amara Okafor', '2026-12-16T07:40:00Z'],
        ['Assigned', 'Demo Admin', '2026-12-16T08:05:00Z', 'Assigned to Priya Nair'],
      ],
    },
    {
      id: 'SR-1005',
      title: 'Air conditioning leak on second floor',
      description: 'Water is dripping onto the desks near the east windows.',
      category: 'Facilities',
      priority: 'High',
      status: 'Submitted',
      customerName: 'Tunde Bello',
      assignedTo: null,
      steps: [['Submitted', 'Tunde Bello', '2026-12-16T09:02:00Z']],
    },
    {
      id: 'SR-1006',
      title: 'Second monitor for design work',
      description: 'Requesting a 27 inch monitor for layout reviews.',
      category: 'General',
      priority: 'Low',
      status: 'Resolved',
      customerName: 'Demo Customer',
      assignedTo: 'Alex Rivera',
      steps: [
        ['Submitted', 'Demo Customer', '2026-12-08T10:30:00Z'],
        ['Assigned', 'Demo Admin', '2026-12-08T11:00:00Z', 'Assigned to Alex Rivera'],
        ['Resolved', 'Alex Rivera', '2026-12-11T13:20:00Z', 'Monitor delivered'],
      ],
    },
  ] satisfies Seed[]
).map(fromSeed)
