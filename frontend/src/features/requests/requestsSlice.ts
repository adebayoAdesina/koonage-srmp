import { createAsyncThunk, createSlice } from '@reduxjs/toolkit'
import { isAxiosError } from 'axios'
import { logout, signedOut, type User } from '@/features/auth/authSlice'
import * as requestsApi from './requestsApi'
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
  auth: { user: User | null }
}

function getApiError(error: unknown, fallback: string): string {
  if (!isAxiosError(error)) return fallback
  const body = error.response?.data as { message?: string; errors?: Record<string, string[]> } | undefined
  // validation failures carry one list per field; the first message says what to fix
  const serverMessage = Object.values(body?.errors ?? {})[0]?.[0] ?? body?.message
  if (serverMessage) return serverMessage
  if (!error.response) return 'Cannot reach the server. Check your connection and try again.'
  return fallback
}

export const fetchRequests = createAsyncThunk<ServiceRequest[], void, { rejectValue: string }>(
  'requests/fetchAll',
  async (_, { getState, rejectWithValue }) => {
    const state = getState() as RootSliceShape
    try {
      return await requestsApi.listRequests(state.auth.user!.role)
    } catch (error) {
      return rejectWithValue(getApiError(error, 'Failed to load service requests.'))
    }
  },
)

export const fetchRequestById = createAsyncThunk<ServiceRequest, string, { rejectValue: string }>(
  'requests/fetchById',
  async (id, { rejectWithValue }) => {
    try {
      return await requestsApi.getRequest(id)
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
  async (input, { rejectWithValue }) => {
    try {
      return await requestsApi.createRequest(input)
    } catch (error) {
      return rejectWithValue(getApiError(error, 'Failed to submit service request.'))
    }
  },
)

export const assignRequest = createAsyncThunk<ServiceRequest, AssignRequestInput, { rejectValue: string }>(
  'requests/assign',
  async ({ id, assigneeId }, { rejectWithValue }) => {
    try {
      return await requestsApi.assignRequest(id, assigneeId)
    } catch (error) {
      return rejectWithValue(getApiError(error, 'Failed to assign service request.'))
    }
  },
)

export const updateRequestStatus = createAsyncThunk<ServiceRequest, UpdateStatusInput, { rejectValue: string }>(
  'requests/updateStatus',
  async ({ id, status, note }, { rejectWithValue }) => {
    try {
      return await requestsApi.changeStatus({ id, status, note })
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
