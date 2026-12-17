import { useCallback, useEffect } from 'react'
import { useAppDispatch, useAppSelector } from '@/app/store'
import { fetchRequests } from './requestsSlice'

export function useRequests() {
  const dispatch = useAppDispatch()
  const { items, listStatus, listError } = useAppSelector((state) => state.requests)
  const reload = useCallback(() => {
    dispatch(fetchRequests())
  }, [dispatch])

  useEffect(reload, [reload])

  return { requests: items, status: listStatus, error: listError, reload }
}
