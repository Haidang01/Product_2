import { apiMethods } from '@/shared/lib'
import { PaginatedResult, ApiResponse } from '@/shared/types'
import { FieldValues } from 'react-hook-form'

const systemScreenService = {
  async search(
    data: any,
    pageIndex: number,
    pageSize: number
  ): Promise<PaginatedResult> {
    try {
      const response = await apiMethods.post(`/systemScreen/search`, data, {
        params: { pageIndex, pageSize },
      })
      return response
    } catch (error) {
      console.error('Error fetching mold list:', error)
      throw error
    }
  },
  async data(
    data: any,
    pageIndex: number,
    pageSize: number
  ): Promise<PaginatedResult> {
    try {
      const response = await apiMethods.post(`/systemScreen/search`, data, {
        params: { pageIndex, pageSize },
      })
      return response
    } catch (error) {
      console.error('Error fetching mold list:', error)
      throw error
    }
  },

  async getDetail(
    id: string
  ): Promise<{ data: Record<string, unknown>; screenCodes: any[] }> {
    try {
      const response = await apiMethods.get(`/systemScreen/${id}`)
      return response
    } catch (error) {
      console.error('Error in getDetail', error)
      throw error
    }
  },
  async getDictionaryCodes(): Promise<{ label: string; value: string }[]> {
    try {
      const response = await apiMethods.get(`/systemScreen/GetDictionaryCodes`)
      const data = response?.data || response

      return data.map((item: string) => ({
        label: item,
        value: item,
      }))
    } catch (error) {
      console.error('Error fetching dictionary codes:', error)
      return []
    }
  },

  async upsert(formData: FieldValues): Promise<ApiResponse<number>> {
    try {
      const response: ApiResponse<number> = await apiMethods.put(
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
      const response: ApiResponse<string> = await apiMethods.get(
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
      const response: ApiResponse<boolean> = await apiMethods.post(
        `/systemScreen/upload-data?uploadType=${uploadType}`,
        data
      )
      return response
    } catch (error) {
      console.error('Error uploading file:', error)
      throw error
    }
  },

  async deleteById(ids: string[]): Promise<ApiResponse<void>> {
    try {
      const response: ApiResponse<void> = await apiMethods.delete(
        `/systemScreen/delete`,
        { data: ids }
      )
      return response
    } catch (error) {
      console.error('Error', error)
      throw error
    }
  },

  async getUpdateDetail(id: string): Promise<Record<string, unknown>> {
    try {
      const response = await apiMethods.get(
        `/systemScreen/update-detail?screenCode=${id}`
      )
      return response
    } catch (error) {
      console.error('Error', error)
      throw error
    }
  },
}

export default systemScreenService
