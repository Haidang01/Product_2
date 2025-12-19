import axiosInstance from '@/config/axios'
import { FieldValues } from 'react-hook-form'
import { PaginatedResult } from '@/components/ui/HDSViewTablePaginated'
import { FilterCriteria } from '@/@types'
import { ApiResponse } from '@/@types/api'

const systemScreenService = {
  async search(
    data: FilterCriteria,
    pageIndex: number,
    pageSize: number
  ): Promise<PaginatedResult> {
    try {
      const response: ApiResponse<PaginatedResult> = await axiosInstance.post(
        `/systemScreen/search`,
        data,
        {
          params: { pageIndex, pageSize },
        }
      )
      return response.data
    } catch (error) {
      console.error('Error fetching mold list:', error)
      throw error
    }
  },
  async getDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> =
        await axiosInstance.get(`/systemScreen/${id}`)
      return response.data
    } catch (error) {
      console.error('Error', error)
      throw error
    }
  },
  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await axiosInstance.put(
        `/systemScreen`,
        formData
      )
      return response
    } catch (error) {
      console.error('Error', error)
      throw error
    }
  },
  async downloadTemplate(uploadType: string): Promise<string> {
    try {
      const response: ApiResponse<string> = await axiosInstance.get(
        `/systemScreen/download-template?uploadType=${uploadType}`
      )
      return response.data
    } catch (error) {
      console.error('Error downloading template:', error)
      throw error
    }
  },
  async uploadFile(
    data: string,
    uploadType: string
  ): Promise<ApiResponse<boolean>> {
    try {
      const response: ApiResponse<boolean> = await axiosInstance.post(
        `/systemScreen/upload-data?uploadType=${uploadType}`,
        data
      )
      return response
    } catch (error) {
      console.error('Error uploading file:', error)
      throw error
    }
  },

  async deleteById(id: string): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await axiosInstance.delete(
        `/systemScreen/${id}`
      )
      return response
    } catch (error) {
      console.error('Error', error)
      throw error
    }
  },

  async getUpdateDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response: ApiResponse<Record<string, unknown>> =
        await axiosInstance.get(`/systemScreen/update-detail?screenCode=${id}`)
      return response.data
    } catch (error) {
      console.error('Error', error)
      throw error
    }
  },
}

export default systemScreenService
