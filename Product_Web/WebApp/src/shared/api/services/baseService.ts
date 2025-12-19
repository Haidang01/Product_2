import { apiMethods } from '@/shared/lib/axios/apiClient'
import { ControlView, PaginatedResult } from '@/shared/types'
import { FieldValues } from 'react-hook-form'

export abstract class BaseService {
  protected screenCode: string

  constructor(screenCode: string) {
    this.screenCode = screenCode
  }

  async getControl(): Promise<ControlView> {
    return apiMethods.get(
      `/systemControl/getControl?screenCode=${this.screenCode}`
    )
  }

  async search(
    criteria: Record<string, any>,
    pageIndex: number,
    pageSize: number
  ) {
    return await apiMethods.post<PaginatedResult>(
      `/${this.screenCode}/search`,
      criteria,
      {
        params: { pageIndex, pageSize },
      }
    )
  }

  async getDetail(id: string) {
    return await apiMethods.get(`/${this.screenCode}/${id}`)
  }

  async upsert(formData: FieldValues) {
    return await apiMethods.put(`/${this.screenCode}`, formData)
  }

  async deleteById(ids: string[]) {
    return await apiMethods.delete<boolean>(`/${this.screenCode}`, {
      data: ids,
    })
  }

  async downloadTemplate() {
    const response = await apiMethods.get(
      `/${this.screenCode}/download-template`
    )
    return response
  }

  async uploadFile(base64: string) {
    return await apiMethods.post(`/${this.screenCode}/upload-data`, base64)
  }

  getScreenCode(): string {
    return this.screenCode
  }
}
