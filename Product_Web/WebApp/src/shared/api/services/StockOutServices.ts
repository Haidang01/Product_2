import { apiMethods } from '@/shared/lib'
import { BaseService } from './baseService'
import { SCREEN_CODES } from '@/shared/constants'

class StockOutService extends BaseService {
    constructor() {
        super(SCREEN_CODES.STOCK.STOCK_OUT)
    }

    async initControl(): Promise<Record<string, unknown>> {
        return apiMethods.get(`/${this.screenCode}/init-control`)
    }
}

const stockOutService = new StockOutService()
export default stockOutService
