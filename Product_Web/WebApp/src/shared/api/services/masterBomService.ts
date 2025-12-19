import { BaseService } from './baseService'
import { apiMethods } from '@/shared/lib/axios/apiClient'
import { SCREEN_CODES } from '@/shared/constants'

class MasterBomService extends BaseService {
  constructor() {
    super(SCREEN_CODES.MASTER.BOM)
  }

  async fetchBomList(
    data: Record<string, unknown>
  ): Promise<Record<string, unknown>[]> {
    return apiMethods.post(`/${this.screenCode}/search`, data)
  }

  async getUpdateDetail(id: string): Promise<any> {
    return apiMethods.get(`/${this.screenCode}/update-detail?parentCode=${id}`)
  }

  async getClassificationByProductCode(productCode: string): Promise<string> {
    return apiMethods.get(
      `/${this.screenCode}/get-classification?productCode=${productCode}`
    )
  }

  // Custom delete method with different signature
  async removeVersionBom(
    productParentCode: string,
    startDate: string
  ): Promise<void> {
    return apiMethods.delete(
      `/${this.screenCode}/RemoveVersionBom?productParentCode=${productParentCode}&startDate=${startDate}`
    )
  }
}

const masterBomService = new MasterBomService()
export default masterBomService
