import { BaseService } from './baseService'
import { SCREEN_CODES } from '@/shared/constants'

class PurchaseOrderHistoryService extends BaseService {
  constructor() {
    super(SCREEN_CODES.PURCHASE.ORDER_HISTORY)
  }
}

const purchaseOrderHistoryService = new PurchaseOrderHistoryService()
export default purchaseOrderHistoryService
