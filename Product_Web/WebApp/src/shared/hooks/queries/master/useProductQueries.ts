import productService from '@/shared/api/services/productService'
import { SCREEN_CODES } from '@/shared/constants'
import {
  useListQuery,
  useDetailQuery,
  useCreateMutation,
  useUpdateMutation,
  useDeleteMutation,
} from '../useBaseQueries'
import { useMutation, useQuery } from '@tanstack/react-query'

// Types for the hook parameters
interface SearchCriteria {
  [key: string]: any
}

/**
 * Query Keys for Product API calls
 */
export const PRODUCT_QUERY_KEYS = {
  all: [SCREEN_CODES.MASTER.ITEM],
  lists: () => [...PRODUCT_QUERY_KEYS.all, 'list'],
  details: () => [...PRODUCT_QUERY_KEYS.all, 'detail'],
  control: () => [...PRODUCT_QUERY_KEYS.all, 'control'],
  detail: (id: string) => [...PRODUCT_QUERY_KEYS.details(), id],
}

/**
 * Hook for fetching paginated product list with search
 * Sử dụng useListQuery từ base hooks
 */
export const useProductSearch = (
  searchCriteria: SearchCriteria,
  page: number,
  pageSize: number,
  enabled = true
) => {
  return useListQuery(
    PRODUCT_QUERY_KEYS.lists(),
    productService.search.bind(productService),
    searchCriteria,
    page,
    pageSize,
    { enabled }
  )
}

/**
 * Hook for fetching single product detail
 * Sử dụng useDetailQuery từ base hooks
 */
export const useProductDetail = (id: string, enabled = true) => {
  return useDetailQuery(
    PRODUCT_QUERY_KEYS.details(),
    productService.getDetail.bind(productService),
    id,
    { enabled }
  )
}

/**
 * Hook for fetching product control configuration
 */
export const useProductControl = () => {
  return useQuery({
    queryKey: PRODUCT_QUERY_KEYS.control(),
    queryFn: () => productService.getControl(),
    staleTime: 10 * 60 * 1000, // Control config ít thay đổi
  })
}

/**
 * Hook for product upsert (create/update) mutation
 * Sử dụng useUpdateMutation từ base hooks
 */
export const useProductUpsert = () => {
  return useUpdateMutation(
    (data: any) => productService.upsert(data),
    [PRODUCT_QUERY_KEYS.all, PRODUCT_QUERY_KEYS.lists()]
  )
}

/**
 * Hook for product deletion mutation
 * Sử dụng useDeleteMutation từ base hooks
 */
export const useProductDelete = () => {
  return useDeleteMutation(
    (ids: string[]) => productService.deleteById(ids),
    [PRODUCT_QUERY_KEYS.lists()]
  )
}

/**
 * Hook for file upload operations
 * Sử dụng useCreateMutation cho upload operations
 */
export const useProductUpload = () => {
  return useCreateMutation(
    (base64Data: string) => productService.uploadFile(base64Data),
    [PRODUCT_QUERY_KEYS.lists()]
  )
}

/**
 * Hook for template download operations
 * Simple mutation for download (không cần invalidate cache)
 */
export const useProductDownloadTemplate = () => {
  return useMutation({
    mutationFn: () => productService.downloadTemplate(),
  })
}

/**
 * Hook for print label template download
 */
export const useProductDownloadPrintTemplate = () => {
  return useMutation({
    mutationFn: () => productService.downloadTemplatePrintLabel(),
  })
}

/**
 * Hook for print label upload
 */
export const useProductUploadPrintLabel = () => {
  return useCreateMutation(
    (base64Data: string) => productService.uploadFilePrintLabel(base64Data),
    [PRODUCT_QUERY_KEYS.lists()]
  )
}
