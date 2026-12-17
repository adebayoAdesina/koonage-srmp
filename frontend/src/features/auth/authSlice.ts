import { createAsyncThunk, createSlice } from '@reduxjs/toolkit'
import { isAxiosError } from 'axios'
import { api, type ApiResponse } from '@/lib/api'
import { clearSession, readSession, saveSession } from '@/lib/session'

export type UserRole = 'Customer' | 'Administrator'
export type User = { id?: string; name: string; email?: string; role: UserRole }
export type Credentials = { email: string; password: string }
export type RegisterInput = { name: string; email: string; password: string; confirmPassword: string }

type AuthState = {
  user: User | null
  // true only straight after signing in, never for a session restored by a reload
  justSignedIn: boolean
  pending: boolean
  error: string | null
}

const signedOutState: AuthState = {
  user: null,
  justSignedIn: false,
  pending: false,
  error: null,
}

const initialState: AuthState = { ...signedOutState, user: readSession()?.user ?? null }

type LoginResult = {
  accessToken: string
  refreshToken: string
  fullName: string
  email: string
  role: UserRole
}

function getAuthErrorMessage(error: unknown, fallback: string): string {
  if (!isAxiosError(error)) return fallback
  if (!error.response) return 'Cannot reach the server. Try again shortly.'
  const body = error.response.data as { message?: string; errors?: Record<string, string[]> } | undefined
  // validation failures carry one list per field; the first message says what to fix
  return Object.values(body?.errors ?? {})[0]?.[0] ?? body?.message ?? fallback
}

async function signIn(credentials: Credentials): Promise<User> {
  const { data } = (await api.post<ApiResponse<LoginResult>>('/auth/login', credentials)).data
  const user: User = { name: data.fullName, email: data.email, role: data.role }
  saveSession({ user, accessToken: data.accessToken, refreshToken: data.refreshToken })
  return user
}

export const login = createAsyncThunk<User, Credentials, { rejectValue: string }>(
  'auth/login',
  async (credentials, { rejectWithValue }) => {
    try {
      return await signIn(credentials)
    } catch (error) {
      return rejectWithValue(getAuthErrorMessage(error, 'Sign in failed.'))
    }
  },
)

export const register = createAsyncThunk<User, RegisterInput, { rejectValue: string }>(
  'auth/register',
  async ({ name, email, password, confirmPassword }, { rejectWithValue }) => {
    try {
      await api.post('/auth/register', { fullName: name, email, password, confirmPassword })
    } catch (error) {
      return rejectWithValue(getAuthErrorMessage(error, 'Registration failed.'))
    }

    // registering does not return tokens, so sign in with the same details
    try {
      return await signIn({ email, password })
    } catch {
      return rejectWithValue('Your account was created. Sign in to continue.')
    }
  },
)

export const requestPasswordReset = createAsyncThunk<string | null, { email: string }, { rejectValue: string }>(
  'auth/requestPasswordReset',
  async (payload, { rejectWithValue }) => {
    try {
      const response = await api.post<ApiResponse<{ resetToken: string | null }>>('/auth/forgot-password', payload)
      return response.data.data.resetToken
    } catch (error) {
      return rejectWithValue(getAuthErrorMessage(error, 'Could not send the reset link.'))
    }
  },
)

export const resetPassword = createAsyncThunk<
  void,
  { email: string; token: string; password: string; confirmPassword: string },
  { rejectValue: string }
>('auth/resetPassword', async (payload, { rejectWithValue }) => {
  try {
    await api.post('/auth/reset-password', payload)
  } catch (error) {
    return rejectWithValue(getAuthErrorMessage(error, 'Could not change the password. Request a new link.'))
  }
})

export const logout = createAsyncThunk('auth/logout', async () => {
  try {
    await api.post('/auth/logout')
  } catch {
    // Clear local session even if the server is unreachable
  }
  clearSession()
})

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    clearAuthError: (state) => {
      state.error = null
    },
    welcomed: (state) => {
      state.justSignedIn = false
    },
    signedOut: () => signedOutState,
  },
  extraReducers: (builder) => {
    builder
      .addCase(login.pending, (state) => {
        state.pending = true
        state.error = null
      })
      .addCase(login.fulfilled, (state, action) => {
        state.pending = false
        state.user = action.payload
        state.justSignedIn = true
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
        state.user = action.payload
        state.justSignedIn = true
      })
      .addCase(register.rejected, (state, action) => {
        state.pending = false
        state.error = action.payload ?? 'Registration failed.'
      })
      .addCase(requestPasswordReset.pending, (state) => {
        state.pending = true
        state.error = null
      })
      .addCase(requestPasswordReset.fulfilled, (state) => {
        state.pending = false
      })
      .addCase(requestPasswordReset.rejected, (state, action) => {
        state.pending = false
        state.error = action.payload ?? 'Could not send the reset link.'
      })
      .addCase(resetPassword.pending, (state) => {
        state.pending = true
        state.error = null
      })
      .addCase(resetPassword.fulfilled, (state) => {
        state.pending = false
      })
      .addCase(resetPassword.rejected, (state, action) => {
        state.pending = false
        state.error = action.payload ?? 'Could not change the password.'
      })
      .addCase(logout.fulfilled, () => signedOutState)
  },
})

export const { clearAuthError, welcomed, signedOut } = authSlice.actions
export default authSlice.reducer
