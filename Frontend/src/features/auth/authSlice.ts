import { createAsyncThunk, createSlice, type PayloadAction } from '@reduxjs/toolkit'
import { isAxiosError } from 'axios'
import { api } from '@/lib/api'

export type UserRole = 'Customer' | 'Administrator'
export type User = { id?: string; name: string; email?: string; role: UserRole }
export type Credentials = { email: string; password: string }
export type RegisterInput = { name: string; email: string; password: string; role: UserRole }

type AuthState = {
  user: User | null
  isDemo: boolean
  pending: boolean
  error: string | null
}

const initialState: AuthState = {
  user: null,
  isDemo: false,
  pending: false,
  error: null,
}

function getAuthErrorMessage(error: unknown, fallback: string, conflictMessage?: string): string {
  if (!isAxiosError(error)) return fallback
  if (error.response?.status === 401) return 'Email or password is incorrect.'
  if (error.response?.status === 409 && conflictMessage) return conflictMessage
  const serverMessage = (error.response?.data as { message?: string } | undefined)?.message
  if (serverMessage) return serverMessage
  if (!error.response) return 'Cannot reach the server. Try again shortly.'
  return fallback
}

export const login = createAsyncThunk<User, Credentials, { rejectValue: string }>(
  'auth/login',
  async (credentials, { rejectWithValue }) => {
    try {
      return (await api.post<User>('/auth/login', credentials)).data
    } catch (error) {
      return rejectWithValue(getAuthErrorMessage(error, 'Sign in failed.'))
    }
  },
)

export const register = createAsyncThunk<User, RegisterInput, { rejectValue: string }>(
  'auth/register',
  async (payload, { rejectWithValue }) => {
    try {
      return (await api.post<User>('/auth/register', payload)).data
    } catch (error) {
      return rejectWithValue(
        getAuthErrorMessage(error, 'Registration failed.', 'An account with this email already exists.'),
      )
    }
  },
)

export const logout = createAsyncThunk('auth/logout', async (_, { getState }) => {
  const { auth } = getState() as { auth: AuthState }
  if (auth.isDemo) return
  try {
    await api.post('/auth/logout')
  } catch {
    // Clear local session even if the server is unreachable
  }
})

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    demoSignedIn: (state, action: PayloadAction<UserRole | undefined>) => {
      const role = action.payload ?? 'Administrator'
      state.user = {
        id: role === 'Administrator' ? 'demo-admin' : 'demo-customer',
        name: role === 'Administrator' ? 'Demo Admin' : 'Demo Customer',
        email: role === 'Administrator' ? 'admin@koonage.local' : 'customer@koonage.local',
        role,
      }
      state.isDemo = true
      state.error = null
    },
    clearAuthError: (state) => {
      state.error = null
    },
    signedOut: () => initialState,
  },
  extraReducers: (builder) => {
    builder
      .addCase(login.pending, (state) => {
        state.pending = true
        state.error = null
      })
      .addCase(login.fulfilled, (state, action) => {
        state.pending = false
        state.isDemo = false
        state.user = action.payload
      })
      .addCase(login.rejected, (state, action) => {
        state.pending = false
        state.error = action.payload ?? 'Sign in failed.'
      })
      .addCase(register.pending, (state) => {
        state.pending = true
        state.error = null
      })
      .addCase(register.fulfilled, (state, action) => {
        state.pending = false
        state.isDemo = false
        state.user = action.payload
      })
      .addCase(register.rejected, (state, action) => {
        state.pending = false
        state.error = action.payload ?? 'Registration failed.'
      })
      .addCase(logout.fulfilled, () => initialState)
  },
})

export const { demoSignedIn, clearAuthError, signedOut } = authSlice.actions
export default authSlice.reducer
