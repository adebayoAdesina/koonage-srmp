import axios, { isAxiosError, type InternalAxiosRequestConfig } from 'axios'
import { clearSession, readSession, saveSession } from './session'

export type ApiResponse<T> = { statusCode: number; success: boolean; message: string; data: T }

export const api = axios.create({ baseURL: '/api/v1', timeout: 10_000 })

// a 401 from these means the input was wrong, not that the access token expired
const ANONYMOUS_URLS = ['/auth/login', '/auth/register', '/auth/refresh-token', '/auth/forgot-password', '/auth/reset-password']

let sessionExpired = () => {}
export const onSessionExpired = (handler: () => void) => {
  sessionExpired = handler
}

api.interceptors.request.use((config) => {
  const token = readSession()?.accessToken
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

// shared, because a refresh token only works once
let refreshing: Promise<void> | null = null

async function refreshTokens() {
  const session = readSession()
  if (!session) throw new Error('Not signed in.')

  const { accessToken, refreshToken } = session
  const response = await api.post<ApiResponse<{ accessToken: string; refreshToken: string }>>('/auth/refresh-token', {
    accessToken,
    refreshToken,
  })
  saveSession({ ...session, ...response.data.data })
}

api.interceptors.response.use(undefined, async (error: unknown) => {
  if (!isAxiosError(error) || error.response?.status !== 401) throw error

  const config = error.config as (InternalAxiosRequestConfig & { retried?: boolean }) | undefined
  if (!config || config.retried || ANONYMOUS_URLS.includes(config.url ?? '') || !readSession()) throw error

  try {
    refreshing ??= refreshTokens().finally(() => {
      refreshing = null
    })
    await refreshing
  } catch (refreshError) {
    // keep the session if the server was only unreachable
    if (isAxiosError(refreshError) && refreshError.response?.status === 401) {
      clearSession()
      sessionExpired()
    }
    throw error
  }

  return api({ ...config, retried: true } as InternalAxiosRequestConfig)
})
