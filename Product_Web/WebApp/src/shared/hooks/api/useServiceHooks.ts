import { BaseService } from '@/shared/api/services/baseService'
import {
  useBaseServiceSearch,
  useBaseServiceDetail,
  useBaseServiceControl,
  useBaseServiceUpsert,
  useBaseServiceDelete,
  useBaseServiceDownloadTemplate,
  useBaseServiceUploadFile,
} from './useBaseServiceQuery'

interface UseServiceHooksProps {
  service: BaseService
  // Options có thể customize
  options?: {
    showLoading?: boolean
    showToast?: boolean
    enableControl?: boolean
  }
}

export type { UseServiceHooksProps }

/**
 * Hook tổng hợp tất cả BaseService operations
 * Một hook duy nhất để sử dụng cho mọi service extends BaseService
 *
 * Usage:
 * const { search, detail, upsert, delete: deleteData, ... } = useServiceHooks({ service: productService })
 */
export const useServiceHooks = ({
  service,
  options = {},
}: UseServiceHooksProps) => {
  const { showLoading = true, showToast = true, enableControl = true } = options

  // Search/List hook factory
  const createSearchHook = (
    criteria: Record<string, any>,
    pageIndex: number,
    pageSize: number,
    enabled = true
  ) => {
    return useBaseServiceSearch({
      service,
      criteria,
      pageIndex,
      pageSize,
      enabled,
    })
  }

  // Detail hook factory
  const createDetailHook = (id: string, enabled = true) => {
    return useBaseServiceDetail({
      service,
      id,
      enabled,
    })
  }

  // Control hook
  const control = useBaseServiceControl({ service, enabled: enableControl })

  // Upsert hook
  const upsert = useBaseServiceUpsert({
    service,
    showLoading,
    showToast,
  })

  // Delete hook
  const deleteData = useBaseServiceDelete({
    service,
    showLoading,
    showToast,
  })

  // Download template hook
  const downloadTemplate = useBaseServiceDownloadTemplate({
    service,
    showLoading,
    showToast,
  })

  // Upload file hook
  const uploadFile = useBaseServiceUploadFile({
    service,
    showLoading,
    showToast,
  })
  return {
    // Hook creators (functions that create hooks with parameters)
    search: createSearchHook,
    detail: createDetailHook,

    // Ready-to-use hooks (direct access)
    control,
    upsert,
    delete: deleteData,
    downloadTemplate,
    uploadFile,

    // Helper functions
    screenCode: service.getScreenCode(),
  }
}

export default useServiceHooks
