import { configureStore } from '@reduxjs/toolkit'
import { useDispatch, useSelector } from 'react-redux'
import auth, { signedOut } from '@/features/auth/authSlice'
import dashboard from '@/features/dashboard/dashboardSlice'
import requests from '@/features/requests/requestsSlice'
import team from '@/features/team/teamSlice'
import { onSessionExpired } from '@/lib/api'

export const store = configureStore({
  reducer: { auth, dashboard, requests, team },
})

onSessionExpired(() => store.dispatch(signedOut()))

export const useAppDispatch = useDispatch.withTypes<typeof store.dispatch>()
export const useAppSelector = useSelector.withTypes<ReturnType<typeof store.getState>>()
