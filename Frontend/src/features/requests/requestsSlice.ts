import { createAsyncThunk, createSlice } from '@reduxjs/toolkit'
import { isAxiosError } from 'axios'
import { logout, signedOut, type User } from '@/features/auth/authSlice'
import { api } from '@/lib/api'
import type {
  AssignRequestInput,
  CreateRequestInput,
  ServiceRequest,
  UpdateStatusInput,
} from './types'

type LoadState = 'idle' | 'loading' | 'succeeded' | 'failed'

type RequestsState = {
  items: ServiceRequest[]
  selected: ServiceRequest | null
  listStatus: LoadState
  listError: string | null
  detailStatus: LoadState
  detailError: string | null
  mutationPending: boolean
  mutationError: string | null
}

const DEMO_REQUESTS: ServiceRequest[] = [
  {
    id: 'SR-1001',
    title: 'VPN access for remote onboarding',
    description: 'Need VPN credentials provisioned before Monday start date.',
    category: 'Access',
    priority: 'High',
    status: 'In Progress',
    customerName: 'Demo Customer',
    assignedTo: 'Alex Rivera',
    createdAt: '2026-12-14T09:15:00Z',
    updatedAt: '2026-12-15T11:30:00Z',
    history: [
      { id: 'h-1', status: 'Submitted', changedBy: 'Demo Customer', changedAt: '2026-12-14T09:15:00Z' },
      { id: 'h-2', status: 'Assigned', changedBy: 'Demo Admin', changedAt: '2026-12-14T10:00:00Z', note: 'Assigned to Alex Rivera' },
      { id: 'h-3', status: 'In Progress', changedBy: 'Alex Rivera', changedAt: '2026-12-15T11:30:00Z', note: 'Provisioning certificate' },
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
    createdAt: '2026-12-15T14:20:00Z',
    updatedAt: '2026-12-15T14:20:00Z',
    history: [
      { id: 'h-4', status: 'Submitted', changedBy: 'Demo Customer', changedAt: '2026-12-15T14:20:00Z' },
    ],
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
    createdAt: '2026-12-10T08:00:00Z',
    updatedAt: '2026-12-12T16:45:00Z',
    history: [
      { id: 'h-5', status: 'Submitted', changedBy: 'Jordan Lee', changedAt: '2026-12-10T08:00:00Z' },
      { id: 'h-6', status: 'Assigned', changedBy: 'Demo Admin', changedAt: '2026-12-10T09:10:00Z', note: 'Assigned to Demo Admin' },
      { id: 'h-7', status: 'Resolved', changedBy: 'Demo Admin', changedAt: '2026-12-12T16:45:00Z', note: 'Refund issued and confirmed' },
    ],
  },
]

const initialState: RequestsState = {
  items: [],
  selected: null,
  listStatus: 'idle',
  listError: null,
  detailStatus: 'idle',
  detailError: null,
  mutationPending: false,
  mutationError: null,
}

type RootSliceShape = {
  auth: { user: User | null; isDemo: boolean }
  requests: RequestsState
}

function getApiError(error: unknown, fallback: string): string {
  if (!isAxiosError(error)) return fallback
  const serverMessage = (error.response?.data as { message?: string } | undefined)?.message
  if (serverMessage) return serverMessage
  if (!error.response) return 'Cannot reach the server. Check your connection and try again.'
  return fallback
}

export const fetchRequests = createAsyncThunk<ServiceRequest[], void, { rejectValue: string }>(
  'requests/fetchAll',
  async (_, { getState, rejectWithValue }) => {
    const state = getState() as RootSliceShape
    if (state.auth.isDemo) {
      const existing = state.requests.items.length > 0 ? state.requests.items : DEMO_REQUESTS
      if (state.auth.user?.role === 'Customer') {
        return existing.filter((r) => r.customerName === state.auth.user?.name)
      }
      return existing
    }
    try {
      return (await api.get<ServiceRequest[]>('/requests')).data
    } catch (error) {
      return rejectWithValue(getApiError(error, 'Failed to load service requests.'))
    }
  },
)

export const fetchRequestById = createAsyncThunk<ServiceRequest, string, { rejectValue: string }>(
  'requests/fetchById',
  async (id, { getState, rejectWithValue }) => {
    const state = getState() as RootSliceShape
    if (state.auth.isDemo) {
      const pool = state.requests.items.length > 0 ? state.requests.items : DEMO_REQUESTS
      const found = pool.find((item) => item.id === id)
      if (!found) return rejectWithValue('Service request not found.')
      return found
    }
    try {
      return (await api.get<ServiceRequest>(`/requests/${id}`)).data
    } catch (error) {
      if (isAxiosError(error) && error.response?.status === 404) {
        return rejectWithValue('Service request not found.')
      }
      return rejectWithValue(getApiError(error, 'Failed to load service request.'))
    }
  },
)

export const createRequest = createAsyncThunk<ServiceRequest, CreateRequestInput, { rejectValue: string }>(
  'requests/create',
  async (input, { getState, rejectWithValue }) => {
    const state = getState() as RootSliceShape
    if (state.auth.isDemo) {
      const now = new Date().toISOString()
      const author = state.auth.user?.name ?? 'Demo Customer'
      const nextNum = 1000 + state.requests.items.length + 1
      return {
        id: `SR-${nextNum}`,
        ...input,
        status: 'Submitted',
        customerName: author,
        assignedTo: null,
        createdAt: now,
        updatedAt: now,
        history: [{ id: `h-${Date.now()}`, status: 'Submitted', changedBy: author, changedAt: now }],
      }
    }
    try {
      return (await api.post<ServiceRequest>('/requests', input)).data
    } catch (error) {
      return rejectWithValue(getApiError(error, 'Failed to submit service request.'))
    }
  },
)

export const assignRequest = createAsyncThunk<ServiceRequest, AssignRequestInput, { rejectValue: string }>(
  'requests/assign',
  async ({ id, assignedTo }, { getState, rejectWithValue }) => {
    const state = getState() as RootSliceShape
    if (state.auth.isDemo) {
      const existing = state.requests.items.find((r) => r.id === id) ?? state.requests.selected
      if (!existing) return rejectWithValue('Service request not found.')
      const now = new Date().toISOString()
      const actor = state.auth.user?.name ?? 'Demo Admin'
      const nextStatus = existing.status === 'Submitted' ? 'Assigned' : existing.status
      return {
        ...existing,
        assignedTo,
        status: nextStatus,
        updatedAt: now,
        history: [
          ...existing.history,
          {
            id: `h-${Date.now()}`,
            status: nextStatus,
            changedBy: actor,
            changedAt: now,
            note: `Assigned to ${assignedTo}`,
          },
        ],
      }
    }
    try {
      return (await api.patch<ServiceRequest>(`/requests/${id}/assign`, { assignedTo })).data
    } catch (error) {
      return rejectWithValue(getApiError(error, 'Failed to assign service request.'))
    }
  },
)

export const updateRequestStatus = createAsyncThunk<ServiceRequest, UpdateStatusInput, { rejectValue: string }>(
  'requests/updateStatus',
  async ({ id, status, note }, { getState, rejectWithValue }) => {
    const state = getState() as RootSliceShape
    if (state.auth.isDemo) {
      const existing = state.requests.items.find((r) => r.id === id) ?? state.requests.selected
      if (!existing) return rejectWithValue('Service request not found.')
      const now = new Date().toISOString()
      const actor = state.auth.user?.name ?? 'Demo Admin'
      return {
        ...existing,
        status,
        updatedAt: now,
        history: [
          ...existing.history,
          {
            id: `h-${Date.now()}`,
            status,
            changedBy: actor,
            changedAt: now,
            note: note?.trim() || undefined,
          },
        ],
      }
    }
    try {
      return (await api.patch<ServiceRequest>(`/requests/${id}/status`, { status, note })).data
    } catch (error) {
      return rejectWithValue(getApiError(error, 'Failed to update status.'))
    }
  },
)

function upsertRequest(state: RequestsState, updated: ServiceRequest) {
  const index = state.items.findIndex((item) => item.id === updated.id)
  if (index >= 0) {
    state.items[index] = updated
  } else {
    state.items.unshift(updated)
  }
  if (state.selected?.id === updated.id) {
    state.selected = updated
  }
}

const requestsSlice = createSlice({
  name: 'requests',
  initialState,
  reducers: {
    clearMutationError: (state) => {
      state.mutationError = null
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchRequests.pending, (state) => {
        state.listStatus = 'loading'
        state.listError = null
      })
      .addCase(fetchRequests.fulfilled, (state, action) => {
        state.listStatus = 'succeeded'
        state.items = action.payload
      })
      .addCase(fetchRequests.rejected, (state, action) => {
        state.listStatus = 'failed'
        state.listError = action.payload ?? 'Failed to load service requests.'
      })
      .addCase(fetchRequestById.pending, (state) => {
        state.detailStatus = 'loading'
        state.detailError = null
      })
      .addCase(fetchRequestById.fulfilled, (state, action) => {
        state.detailStatus = 'succeeded'
        state.selected = action.payload
      })
      .addCase(fetchRequestById.rejected, (state, action) => {
        state.detailStatus = 'failed'
        state.detailError = action.payload ?? 'Failed to load service request.'
      })
      .addCase(createRequest.pending, (state) => {
        state.mutationPending = true
        state.mutationError = null
      })
      .addCase(createRequest.fulfilled, (state, action) => {
        state.mutationPending = false
        state.items.unshift(action.payload)
      })
      .addCase(createRequest.rejected, (state, action) => {
        state.mutationPending = false
        state.mutationError = action.payload ?? 'Failed to submit service request.'
      })
      .addCase(assignRequest.pending, (state) => {
        state.mutationPending = true
        state.mutationError = null
      })
      .addCase(assignRequest.fulfilled, (state, action) => {
        state.mutationPending = false
        upsertRequest(state, action.payload)
      })
      .addCase(assignRequest.rejected, (state, action) => {
        state.mutationPending = false
        state.mutationError = action.payload ?? 'Failed to assign service request.'
      })
      .addCase(updateRequestStatus.pending, (state) => {
        state.mutationPending = true
        state.mutationError = null
      })
      .addCase(updateRequestStatus.fulfilled, (state, action) => {
        state.mutationPending = false
        upsertRequest(state, action.payload)
      })
      .addCase(updateRequestStatus.rejected, (state, action) => {
        state.mutationPending = false
        state.mutationError = action.payload ?? 'Failed to update status.'
      })
      .addCase(signedOut, () => initialState)
      .addCase(logout.fulfilled, () => initialState)
  },
})

export const { clearMutationError } = requestsSlice.actions
export default requestsSlice.reducer
