import { BaseService } from './baseService'
import { apiMethods } from '@/shared/lib/axios/apiClient'
import { SCREEN_CODES } from '@/shared/constants'
import { FieldValues } from 'react-hook-form'

class SaleOrderService extends BaseService {
  constructor() {
    super(SCREEN_CODES.SALE.ORDER)
  }

  async getProductCode(id: string): Promise<Record<string, unknown>> {
    return apiMethods.get(`/${this.screenCode}/reloadProduct?productCode=${id}`)
  }

  async getPrice(formData: FieldValues): Promise<Record<string, unknown>> {
    return apiMethods.post(`/${this.screenCode}/unit-price`, formData)
  }
  async remove(ids: string[]): Promise<Record<string, unknown>> {
    const response = await apiMethods.delete(`/${this.screenCode}/delete`, {
      headers: { 'Content-Type': 'application/json' },
      data: ids,
    })

    console.log('🔹 DELETE response:', response)
    return response
  }

  async handleExportData(
    data: Record<string, unknown>[] | undefined
  ): Promise<string> {
    return apiMethods.post(`/${this.screenCode}/export-data`, data)
  }

  async uploadFileEdit(data: string): Promise<boolean> {
    return apiMethods.post(`/${this.screenCode}/upload-data-update`, data)
  }
}

const saleOrderService = new SaleOrderService()
export default saleOrderService
