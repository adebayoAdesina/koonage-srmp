import { createAsyncThunk, createSlice } from '@reduxjs/toolkit'
import { logout, signedOut } from '@/features/auth/authSlice'
import { CATEGORY_LABELS, STATUS_LABELS, type ApiCategory, type ApiStatus } from '@/features/requests/apiLabels'
import { api, type ApiResponse } from '@/lib/api'
import type { DashboardSummary } from './summary'

type SummaryDto = {
  total: number
  pending: number
  submitted: number
  assigned: number
  inProgress: number
  resolved: number
  unassigned: number
  byCategory: { category: ApiCategory; count: number }[]
  workload: { assigneeId: string; name: string; open: number; resolved: number }[]
  recentActivity: {
    id: string
    requestId: string
    title: string
    status: ApiStatus
    changedByName: string
    changedAt: string
  }[]
}

type DashboardState = {
  summary: DashboardSummary | null
  status: 'idle' | 'loading' | 'succeeded' | 'failed'
}

const initialState: DashboardState = { summary: null, status: 'idle' }

export const fetchDashboard = createAsyncThunk('dashboard/fetch', async (): Promise<DashboardSummary> => {
  const dto = (await api.get<ApiResponse<SummaryDto>>('/dashboard/summary')).data.data

  return {
    total: dto.total,
    pending: dto.pending,
    unassigned: dto.unassigned,
    byStatus: {
      Submitted: dto.submitted,
      Assigned: dto.assigned,
      'In Progress': dto.inProgress,
      Resolved: dto.resolved,
    },
    byCategory: dto.byCategory.map(({ category, count }) => ({ category: CATEGORY_LABELS[category], count })),
    workload: dto.workload.map(({ assigneeId, ...member }) => ({ id: assigneeId, ...member })),
    activity: dto.recentActivity.map(({ status, changedByName, ...entry }) => ({
      ...entry,
      status: STATUS_LABELS[status],
      changedBy: changedByName,
    })),
  }
})

const dashboardSlice = createSlice({
  name: 'dashboard',
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(fetchDashboard.pending, (state) => {
        state.status = 'loading'
      })
      .addCase(fetchDashboard.fulfilled, (state, action) => {
        state.status = 'succeeded'
        state.summary = action.payload
      })
      .addCase(fetchDashboard.rejected, (state) => {
        state.status = 'failed'
      })
      .addCase(signedOut, () => initialState)
      .addCase(logout.fulfilled, () => initialState)
  },
})

export default dashboardSlice.reducer
