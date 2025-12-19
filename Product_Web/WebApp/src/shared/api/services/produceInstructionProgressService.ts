import { BaseService } from './baseService'
import { apiMethods } from '@/shared/lib/axios/apiClient'
import { SCREEN_CODES } from '@/shared/constants'
import { AutocompleteOption } from '@/shared/types'

class ProduceInstructionProgressService extends BaseService {
  constructor() {
    super(SCREEN_CODES.PRODUCE.INSTRUCTION_PROGRESS)
  }
  async getDataDetail(soNo: string): Promise<any> {
    return apiMethods.get(`/${this.screenCode}/produce-in/${soNo}`)
  }
  async getProduceInDetail(soNo: string): Promise<any> {
    return apiMethods.get(`/${this.screenCode}/produce-in-detail/${soNo}`)
  }
  async createTransfer(selectDate: string): Promise<boolean> {
    return apiMethods.get(
      `/${this.screenCode}/create-produce-transfer?selectDate=${selectDate}`
    )
  }
  async getWo(): Promise<AutocompleteOption[]> {
    return apiMethods.get(`/${this.screenCode}/wo-code-list`)
  }
}

const produceInstructionService = new ProduceInstructionProgressService()
export default produceInstructionService
