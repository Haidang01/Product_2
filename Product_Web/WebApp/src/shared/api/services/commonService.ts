import { apiMethods } from '@/shared/lib/axios/apiClient'
import { ControlView, PaginatedResult } from '@/shared/types'
import { FieldValues } from 'react-hook-form'

// // Add deprecation warning
// if (process.env.NODE_ENV === 'development') {
//   console.warn(
//     '⚠️ commonService is deprecated. Please migrate to BaseService pattern.\n' +
//       'See: /shared/api/services/BaseService.ts for new implementation.'
//   )
// }

const getControl = async (screenCode: string): Promise<ControlView> => {
  return apiMethods.get(`/systemControl/getControl?screenCode=${screenCode}`)
}

const search = async (
  screenCode: string,
  criteria: Record<string, any>,
  pageIndex: number,
  pageSize: number
) => {
  return await apiMethods.post<PaginatedResult>(
    `/${screenCode}/search`,
    criteria,
    {
      params: { pageIndex, pageSize },
    }
  )
}

const getDetail = async (screenCode: string, id: string) => {
  return await apiMethods.get(`/${screenCode}/${id}`)
}

const upsert = async (screenCode: string, formData: FieldValues) => {
  return await apiMethods.put(`/${screenCode}`, formData)
}

const deleteById = async (screenCode: string, ids: string[]) => {
  return await apiMethods.delete<boolean>(`/${screenCode}`, {
    data: ids,
  })
}

const downloadTemplate = async (screenCode: string) => {
  const response = await apiMethods.get(`/${screenCode}/download-template`)
  return response
}

const uploadFile = async (screenCode: string, base64: string) => {
  return await apiMethods.post(`/${screenCode}/upload-data`, base64)
}

const commonService = {
  getControl,
  search,
  getDetail,
  upsert,
  deleteById,
  downloadTemplate,
  uploadFile,
}

export default commonService
