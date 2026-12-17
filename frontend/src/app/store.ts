import { configureStore } from '@reduxjs/toolkit'
import { useDispatch, useSelector } from 'react-redux'
import auth from '@/features/auth/authSlice'
import requests from '@/features/requests/requestsSlice'

export const store = configureStore({
  reducer: { auth, requests },
})

export const useAppDispatch = useDispatch.withTypes<typeof store.dispatch>()
export const useAppSelector = useSelector.withTypes<ReturnType<typeof store.getState>>()
