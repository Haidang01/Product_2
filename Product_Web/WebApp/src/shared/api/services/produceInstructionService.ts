import { BaseService } from './baseService'
import { apiMethods } from '@/shared/lib/axios/apiClient'
import { SCREEN_CODES } from '@/shared/constants'
import { AutocompleteOption } from '@/shared/types'

class ProduceInstructionService extends BaseService {
  constructor() {
    super(SCREEN_CODES.PRODUCE.INSTRUCTION)
  }

  async exportData(data: Record<string, unknown>[]): Promise<string> {
    return apiMethods.post(`/${this.screenCode}/export-data`, data)
  }

  async getBranchCode(so: string): Promise<AutocompleteOption[]> {
    return apiMethods.get(`/${this.screenCode}/branch-code-list?So=${so}`)
  }

  async createTransfer(selectDate: string): Promise<boolean> {
    return apiMethods.get(`/${this.screenCode}/create-produce-transfer?selectDate=${selectDate}`)
  }

  async getWo(): Promise<AutocompleteOption[]> {
    return apiMethods.get(`/${this.screenCode}/wo-code-list`)
  }

  async printData(wo: string): Promise<string> {
    return apiMethods.get(`/${this.screenCode}/print-data?wo=${wo}`)
  }

  async getProductListBySo(so: string): Promise<AutocompleteOption[]> {
    return apiMethods.get(`/${this.screenCode}/product-list-by-so?so=${so}`)
  }
}

const produceInstructionService = new ProduceInstructionService()
export default produceInstructionService
