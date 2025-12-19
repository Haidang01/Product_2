import { BaseService } from './baseService'
import { apiMethods } from '@/shared/lib/axios/apiClient'
import { SCREEN_CODES } from '@/shared/constants'
import { FieldValues } from 'react-hook-form'
import { AutocompleteOption } from '@/shared/types/api'

class PurchaseOrderService extends BaseService {
  constructor() {
    super(SCREEN_CODES.PURCHASE.ORDER)
  }

  async getPrice(formData: FieldValues): Promise<Record<string, unknown>> {
    return apiMethods.post(`/${this.screenCode}/unit-price`, formData)
  }

  async getBranchCode(so: string): Promise<AutocompleteOption[]> {
    return apiMethods.get(`/${this.screenCode}/list-branch?sono=${so}`)
  }

  async getPO(): Promise<AutocompleteOption[]> {
    return apiMethods.get(`/${this.screenCode}/list-po`)
  }

  async exportData(data: Record<string, unknown>[]): Promise<string> {
    return apiMethods.post(`/${this.screenCode}/export-data`, data)
  }

  async downloadPrint(poNo: string): Promise<string> {
    return apiMethods.get(`/${this.screenCode}/print?poNo=${poNo}`)
  }

  async listProductMaterial(
    soNo: string,
    brandCode: string
  ): Promise<AutocompleteOption[]> {
    return apiMethods.get(
      `/${this.screenCode}/list-product-material-combobox?soNo=${soNo}&brandCode=${brandCode}`
    )
  }

  async getPrintData(
    orderDate: string,
    poNo: string
  ): Promise<{ dataTable: Record<string, unknown>[] }> {
    return apiMethods.get(
      `/${this.screenCode}/GetDataPrintPallet?orderDate=${orderDate}&poNo=${poNo}`
    )
  }

  async getListPoNo(orderDate: string): Promise<any> {
    return apiMethods.get(
      `/${this.screenCode}/get-list-po-by-order-date?orderDate=${orderDate}`
    )
  }

  async printLabel(data: any): Promise<any> {
    return apiMethods.post(`/${this.screenCode}/PrintLabel`, data)
  }
}

const purchaseOrderService = new PurchaseOrderService()
export default purchaseOrderService
