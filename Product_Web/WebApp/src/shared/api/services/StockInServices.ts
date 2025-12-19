import { apiMethods } from '@/shared/lib'
import { BaseService } from './baseService'
import { SCREEN_CODES } from '@/shared/constants'

class StockInService extends BaseService {
  constructor() {
    super(SCREEN_CODES.STOCK.STOCK_IN)
  }

  async initControl(): Promise<Record<string, unknown>> {
    return apiMethods.get(`/${this.screenCode}/init-control`)
  }
}

const stockInService = new StockInService()
export default stockInService
