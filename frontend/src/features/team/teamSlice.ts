import { createAsyncThunk, createSlice } from '@reduxjs/toolkit'
import { logout, signedOut } from '@/features/auth/authSlice'
import { api, type ApiResponse } from '@/lib/api'

export type TeamMember = { id: string; name: string; email?: string; open: number; resolved: number }

type TeamMemberDto = { id: string; fullName: string; email: string; open: number; resolved: number }

type TeamState = {
  members: TeamMember[]
  status: 'idle' | 'loading' | 'succeeded' | 'failed'
}

const initialState: TeamState = { members: [], status: 'idle' }

export const fetchTeam = createAsyncThunk('team/fetch', async (): Promise<TeamMember[]> => {
  const response = await api.get<ApiResponse<TeamMemberDto[]>>('/users/team')
  return response.data.data.map(({ fullName, ...member }) => ({ ...member, name: fullName }))
})

const teamSlice = createSlice({
  name: 'team',
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(fetchTeam.pending, (state) => {
        state.status = 'loading'
      })
      .addCase(fetchTeam.fulfilled, (state, action) => {
        state.status = 'succeeded'
        state.members = action.payload
      })
      .addCase(fetchTeam.rejected, (state) => {
        state.status = 'failed'
      })
      .addCase(signedOut, () => initialState)
      .addCase(logout.fulfilled, () => initialState)
  },
})

export default teamSlice.reducer
