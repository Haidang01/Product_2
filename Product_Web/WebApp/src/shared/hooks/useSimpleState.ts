import { useState, useCallback, useMemo } from 'react'

/**
 * 🎯 SIÊU ĐỠN GIẢN - Modal Manager Hook
 * Chỉ quản lý đóng/mở modal, không ép logic khác
 *
 * @example
 * const modals = useModals()
 * modals.open('add')
 * modals.close('edit')
 * modals.toggle('search')
 * modals.isOpen('upload') // true/false
 */
export const useModals = () => {
  const [state, setState] = useState<Record<string, boolean>>({})

  const open = useCallback((key: string) => {
    setState(prev => ({ ...prev, [key]: true }))
  }, [])

  const close = useCallback((key: string) => {
    setState(prev => ({ ...prev, [key]: false }))
  }, [])

  const toggle = useCallback((key: string) => {
    setState(prev => ({ ...prev, [key]: !prev[key] }))
  }, [])

  const isOpen = useCallback((key: string) => !!state[key], [state])

  const closeAll = useCallback(() => {
    setState({})
  }, [])

  return useMemo(
    () => ({
      open,
      close,
      toggle,
      isOpen,
      closeAll,
      state,
    }),
    [open, close, toggle, isOpen, closeAll, state]
  )
}

/**
 * 🎯 SIÊU ĐỠN GIẢN - Pagination Hook
 */
export const usePagination = (initialPage = 0, initialSize = 10) => {
  const [pagination, setPagination] = useState({
    pageIndex: initialPage,
    pageSize: initialSize,
  })

  const setPage = useCallback((pageIndex: number) => {
    setPagination(prev => ({ ...prev, pageIndex }))
  }, [])

  const setSize = useCallback((pageSize: number) => {
    setPagination(prev => ({ ...prev, pageSize }))
  }, [])

  const reset = useCallback(() => {
    setPagination({ pageIndex: initialPage, pageSize: initialSize })
  }, [initialPage, initialSize])

  return useMemo(
    () => ({
      pagination,
      setPagination,
      setPage,
      setSize,
      reset,
    }),
    [pagination, setPagination, setPage, setSize, reset]
  )
}

// Stable empty object to prevent re-renders
const EMPTY_CRITERIA = {} as any

/**
 * 🎯 SIÊU ĐỠN GIẢN - Search Hook
 */
export const useSearch = <T = Record<string, any>>(
  initialCriteria: T = EMPTY_CRITERIA
) => {
  const [criteria, setCriteria] = useState<T>(initialCriteria)

  const updateCriteria = useCallback((newCriteria: Partial<T>) => {
    setCriteria(prev => ({ ...prev, ...newCriteria }))
  }, [])

  const resetCriteria = useCallback(() => {
    setCriteria(initialCriteria)
  }, [initialCriteria])

  return useMemo(
    () => ({
      criteria,
      setCriteria,
      updateCriteria,
      resetCriteria,
    }),
    [criteria, setCriteria, updateCriteria, resetCriteria]
  )
}

/**
 * 🎯 SIÊU ĐỠN GIẢN - Form Hook
 */
export const useFormData = <T = any>() => {
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [formData, setFormData] = useState<T | null>(null)
  const [fields, setFields] = useState<any[]>([])

  const setForm = useCallback(
    (id: string | null, data: T | null, formFields: any[] = []) => {
      setSelectedId(id)
      setFormData(data)
      setFields(formFields)
    },
    []
  )

  const resetForm = useCallback(() => {
    setSelectedId(null)
    setFormData(null)
    setFields([])
  }, [])

  return useMemo(
    () => ({
      selectedId,
      formData,
      fields,
      setSelectedId,
      setFormData,
      setFields,
      setForm,
      resetForm,
    }),
    [
      selectedId,
      formData,
      fields,
      setSelectedId,
      setFormData,
      setFields,
      setForm,
      resetForm,
    ]
  )
}
