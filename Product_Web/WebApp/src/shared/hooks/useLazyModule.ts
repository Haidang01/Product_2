import { useEffect, useState, useCallback } from 'react'

interface ModuleState<T> {
  loading: boolean
  error: Error | null
  module: T | null
}

/**
 * Hook để load module theo yêu cầu
 * Hữu ích cho các features phức tạp chỉ cần load khi người dùng tương tác
 *
 * @param factory Function để import module
 */
export function useModuleLoader<T>(factory: () => Promise<{ default: T }>) {
  const [state, setState] = useState<ModuleState<T>>({
    loading: false,
    error: null,
    module: null,
  })

  const load = useCallback(async () => {
    if (state.module) return

    setState(prev => ({ ...prev, loading: true }))
    try {
      const { default: module } = await factory()
      setState({
        loading: false,
        error: null,
        module,
      })
    } catch (error) {
      setState({
        loading: false,
        error: error instanceof Error ? error : new Error(String(error)),
        module: null,
      })
    }
  }, [factory, state.module])

  return {
    ...state,
    load,
  }
}

/**
 * Hook để preload các module khi idle
 *
 * @param factories Danh sách các factory functions để preload
 * @param timeout Thời gian chờ trước khi preload (ms)
 */
export function usePreloadModules(
  factories: (() => Promise<any>)[],
  timeout = 2000
) {
  useEffect(() => {
    // Không thực hiện nếu không có factories hoặc không có window
    if (!factories.length || typeof window === 'undefined') {
      return
    }

    // Sử dụng any để tránh lỗi kiểu giữa Node.js và trình duyệt
    let timeoutId: any

    // Tạo request idle callback để preload khi browser rảnh
    const preload = () => {
      // Sử dụng requestIdleCallback nếu có hoặc setTimeout nếu không
      if ('requestIdleCallback' in window) {
        ;(window as any).requestIdleCallback(() => {
          factories.forEach(factory => {
            factory().catch(() => {
              // Xử lý lỗi nếu cần
            })
          })
        })
      } else {
        // Phải sử dụng setTimeout của trình duyệt
        timeoutId = setTimeout(() => {
          factories.forEach(factory => {
            factory().catch(() => {
              // Xử lý lỗi nếu cần
            })
          })
        }, 200) // 200ms để đảm bảo không block main thread
      }
    }

    // Sử dụng setTimeout để delay preload
    timeoutId = setTimeout(preload, timeout)

    return () => {
      if (timeoutId) {
        clearTimeout(timeoutId)
      }
    }
  }, [factories, timeout])
}

/**
 * Hook để tự động sử dụng preload cho dynamic import
 *
 * @param dynamicImport Import động cần được preload
 */
export function useDynamicImport<T>(
  dynamicImport: () => Promise<{ default: T }>
) {
  usePreloadModules([dynamicImport], 1000)
}
