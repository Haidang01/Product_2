import { BaseService } from './baseService'
import { SCREEN_CODES } from '@/shared/constants'

class SaleOrderHistoryService extends BaseService {
  constructor() {
    super(SCREEN_CODES.SALE.ORDER_HISTORY)
  }
}

const saleOrderHistoryService = new SaleOrderHistoryService()
export default saleOrderHistoryService
