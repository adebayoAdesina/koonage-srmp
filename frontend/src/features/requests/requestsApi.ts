import type { UserRole } from '@/features/auth/authSlice'
import { api, type ApiResponse } from '@/lib/api'
import { API_CATEGORIES, API_STATUSES, CATEGORY_LABELS, STATUS_LABELS, type ApiCategory, type ApiStatus } from './apiLabels'
import type {
  CreateRequestInput,
  RequestPriority,
  ServiceRequest,
  StatusHistoryEntry,
  UpdateStatusInput,
} from './types'

type RequestDto = {
  id: string
  title: string
  description: string
  category: ApiCategory
  priority: RequestPriority
  status: ApiStatus
  customerName: string
  assignedToId: string | null
  assignedToName: string | null
  createdAt: string
  updatedAt: string | null
}

type HistoryDto = { status: ApiStatus; changedByName: string; changedAt: string; note: string | null }

type Page<T> = { data: T[]; meta: { last_page: number } }

function toRequest(dto: RequestDto, history: StatusHistoryEntry[] = []): ServiceRequest {
  return {
    id: dto.id,
    title: dto.title,
    description: dto.description,
    category: CATEGORY_LABELS[dto.category],
    priority: dto.priority,
    status: STATUS_LABELS[dto.status],
    customerName: dto.customerName,
    assignedTo: dto.assignedToName,
    assignedToId: dto.assignedToId ?? undefined,
    createdAt: dto.createdAt,
    updatedAt: dto.updatedAt ?? dto.createdAt,
    history,
  }
}

// The screens search and filter in the browser, so they need every page. 100 is the API's page limit.
export async function listRequests(role: UserRole): Promise<ServiceRequest[]> {
  const url = role === 'Administrator' ? '/requests' : '/requests/mine'
  const requests: ServiceRequest[] = []
  let page = 1
  let lastPage = 1

  do {
    const response = await api.get<ApiResponse<Page<RequestDto>>>(url, { params: { page, per_page: 100 } })
    const { data, meta } = response.data.data
    requests.push(...data.map((dto) => toRequest(dto)))
    lastPage = meta.last_page
    page += 1
  } while (page <= lastPage)

  return requests
}

export async function getRequest(id: string): Promise<ServiceRequest> {
  const [request, history] = await Promise.all([
    api.get<ApiResponse<RequestDto>>(`/requests/${id}`),
    api.get<ApiResponse<HistoryDto[]>>(`/requests/${id}/history`),
  ])

  return toRequest(
    request.data.data,
    history.data.data.map((entry, index) => ({
      id: `${id}-${index}`,
      status: STATUS_LABELS[entry.status],
      changedBy: entry.changedByName,
      changedAt: entry.changedAt,
      note: entry.note ?? undefined,
    })),
  )
}

export async function createRequest(input: CreateRequestInput): Promise<ServiceRequest> {
  const body = { ...input, category: API_CATEGORIES[input.category] }
  return toRequest((await api.post<ApiResponse<RequestDto>>('/requests', body)).data.data)
}

// both changes add to the history, so the request is read again afterwards
export async function assignRequest(id: string, assigneeId: string): Promise<ServiceRequest> {
  await api.patch(`/requests/${id}/assign`, { assigneeId })
  return getRequest(id)
}

export async function changeStatus({ id, status, note }: UpdateStatusInput): Promise<ServiceRequest> {
  await api.patch(`/requests/${id}/status`, { status: API_STATUSES[status], note })
  return getRequest(id)
}
