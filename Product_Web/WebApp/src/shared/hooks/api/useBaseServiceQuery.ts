import {
  useQuery,
  useMutation,
  useQueryClient,
  keepPreviousData,
} from '@tanstack/react-query'
import { toast } from 'sonner'
import { BaseService } from '@/shared/api/services/baseService'
import { globalLoading } from '@/app/store'
import { FieldValues } from 'react-hook-form'
import { QUERY_KEYS } from '@/shared/constants/queryKeys'

/**
 * Custom React Query hooks cho BaseService
 * Tái sử dụng cho tất cả services extend từ BaseService
 */

interface UseBaseServiceSearchProps {
  service: BaseService
  criteria: Record<string, any>
  pageIndex: number
  pageSize: number
  enabled?: boolean
}

/**
 * Hook để search/list data với pagination
 */
export const useBaseServiceSearch = ({
  service,
  criteria,
  pageIndex,
  pageSize,
  enabled = true,
}: UseBaseServiceSearchProps) => {
  const screenCode = service.getScreenCode()

  return useQuery({
    queryKey: [
      QUERY_KEYS.BASE_SERVICE.SEARCH,
      screenCode,
      pageIndex,
      pageSize,
      criteria,
    ],
    queryFn: () => service.search(criteria, pageIndex, pageSize),
    placeholderData: keepPreviousData,
    enabled,
    gcTime: 0,
  })
}

interface UseBaseServiceDetailProps {
  service: BaseService
  id: string
  enabled?: boolean
}

/**
 * Hook để get detail một record
 */
export const useBaseServiceDetail = ({
  service,
  id,
  enabled = true,
}: UseBaseServiceDetailProps) => {
  const screenCode = service.getScreenCode()

  return useQuery({
    queryKey: [QUERY_KEYS.BASE_SERVICE.DETAIL, screenCode, id],
    queryFn: () => service.getDetail(id),
    enabled: enabled && !!id,
  })
}

interface UseBaseServiceControlProps {
  service: BaseService
  enabled?: boolean
}

/**
 * Hook để get control config
 */
export const useBaseServiceControl = ({
  service,
  enabled = true,
}: UseBaseServiceControlProps) => {
  const screenCode = service.getScreenCode()

  return useQuery({
    queryKey: [QUERY_KEYS.BASE_SERVICE.CONTROL, screenCode],
    queryFn: () => service.getControl(),
    enabled,
    staleTime: 5 * 60 * 1000, // 5 minutes - control config ít thay đổi,
    gcTime: 10 * 60 * 1000, // 30 minutes - giữ lâu hơn vì ít thay đổi
  })
}

interface UseBaseServiceUpsertProps {
  service: BaseService
  onSuccess?: (data: any) => void
  onError?: (error: any) => void
  showLoading?: boolean
  showToast?: boolean
}

/**
 * Hook để upsert (create/update) data
 */
export const useBaseServiceUpsert = ({
  service,
  onSuccess,
  onError,
  showLoading = true,
  showToast = true,
}: UseBaseServiceUpsertProps) => {
  const queryClient = useQueryClient()
  const screenCode = service.getScreenCode()

  return useMutation({
    mutationKey: [QUERY_KEYS.BASE_SERVICE.UPSERT, screenCode],
    mutationFn: (formData: FieldValues) => service.upsert(formData),
    onMutate: () => {
      if (showLoading) {
        globalLoading.show('Đang lưu...')
      }
    },
    onSuccess: data => {
      if (showLoading) {
        globalLoading.hide()
      }

      // Invalidate related queries
      queryClient.invalidateQueries({
        queryKey: [QUERY_KEYS.BASE_SERVICE.SEARCH, screenCode],
      })

      if (showToast) {
        toast.success('Lưu thành công!')
      }

      onSuccess?.(data)
    },
    onError: error => {
      if (showLoading) {
        globalLoading.hide()
      }

      if (showToast) {
        toast.error('Lỗi khi lưu dữ liệu!')
      }

      onError?.(error)
    },
  })
}

interface UseBaseServiceDeleteProps {
  service: BaseService
  onSuccess?: (data: any) => void
  onError?: (error: any) => void
  showLoading?: boolean
  showToast?: boolean
}

/**
 * Hook để delete data
 */
export const useBaseServiceDelete = ({
  service,
  onSuccess,
  onError,
  showLoading = true,
  showToast = true,
}: UseBaseServiceDeleteProps) => {
  const queryClient = useQueryClient()
  const screenCode = service.getScreenCode()

  return useMutation({
    mutationKey: [QUERY_KEYS.BASE_SERVICE.DELETE, screenCode],
    mutationFn: (ids: string[]) => service.deleteById(ids),
    onMutate: () => {
      if (showLoading) {
        globalLoading.show('Đang xóa...')
      }
    },
    onSuccess: data => {
      if (showLoading) {
        globalLoading.hide()
      }

      // Invalidate related queries
      queryClient.invalidateQueries({
        queryKey: [QUERY_KEYS.BASE_SERVICE.SEARCH, screenCode],
      })

      if (showToast) {
        toast.success('Xóa thành công!')
      }

      onSuccess?.(data)
    },
    onError: error => {
      if (showLoading) {
        globalLoading.hide()
      }

      if (showToast) {
        toast.error('Lỗi khi xóa dữ liệu!')
      }

      onError?.(error)
    },
  })
}

interface UseBaseServiceDownloadTemplateProps {
  service: BaseService
  onSuccess?: (data: any) => void
  onError?: (error: any) => void
  showLoading?: boolean
  showToast?: boolean
}

/**
 * Hook để download template
 */
export const useBaseServiceDownloadTemplate = ({
  service,
  onSuccess,
  onError,
  showLoading = true,
  showToast = true,
}: UseBaseServiceDownloadTemplateProps) => {
  const screenCode = service.getScreenCode()

  return useMutation({
    mutationKey: [QUERY_KEYS.BASE_SERVICE.DOWNLOAD_TEMPLATE, screenCode],
    mutationFn: () => service.downloadTemplate(),
    onMutate: () => {
      if (showLoading) {
        globalLoading.show('Đang tải file mẫu...')
      }
    },
    onSuccess: data => {
      if (showLoading) {
        globalLoading.hide()
      }

      if (showToast) {
        toast.success('Tải file mẫu thành công!')
      }

      onSuccess?.(data)
    },
    onError: error => {
      if (showLoading) {
        globalLoading.hide()
      }

      if (showToast) {
        toast.error('Lỗi khi tải file mẫu!')
      }

      onError?.(error)
    },
  })
}

interface UseBaseServiceUploadFileProps {
  service: BaseService
  onSuccess?: (data: any) => void
  onError?: (error: any) => void
  showLoading?: boolean
  showToast?: boolean
}

/**
 * Hook để upload file
 */
export const useBaseServiceUploadFile = ({
  service,
  onSuccess,
  onError,
  showLoading = true,
  showToast = true,
}: UseBaseServiceUploadFileProps) => {
  const queryClient = useQueryClient()
  const screenCode = service.getScreenCode()

  return useMutation({
    mutationKey: [QUERY_KEYS.BASE_SERVICE.UPLOAD_FILE, screenCode],
    mutationFn: (base64: string) => service.uploadFile(base64),
    onMutate: () => {
      if (showLoading) {
        globalLoading.show('Đang upload file...')
      }
    },
    onSuccess: data => {
      if (showLoading) {
        globalLoading.hide()
      }

      // Invalidate related queries để refresh data
      queryClient.invalidateQueries({
        queryKey: [QUERY_KEYS.BASE_SERVICE.SEARCH, screenCode],
      })

      if (showToast) {
        toast.success('Upload thành công!')
      }

      onSuccess?.(data)
    },
    onError: error => {
      if (showLoading) {
        globalLoading.hide()
      }

      if (showToast) {
        toast.error('Lỗi khi upload file!')
      }

      onError?.(error)
    },
  })
}
