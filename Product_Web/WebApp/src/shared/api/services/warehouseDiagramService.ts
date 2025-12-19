import { BaseService } from './baseService'
import { apiMethods } from '@/shared/lib/axios/apiClient'
import { SCREEN_CODES } from '@/shared/constants'
class WarehouseDiagramService extends BaseService {
  constructor() {
    super(SCREEN_CODES.STOCK.WAREHOUSE_DIAGRAM)
  }
  async getDiagram(warehouseCode: string = ''): Promise<any> {
    try {
      const response = await apiMethods.get(`/${this.screenCode}/get-diagram`, {
        params: { warehouseCode },
      })
      console.log('API response:', response)
      return response.data
    } catch (error) {
      console.error('getDiagram API failed:', error)
      return { diagrams: [], warehouses: [] } // trả fallback
    }
  }

  async getSlotDetails(id: string, warehouse: string): Promise<any> {
    return apiMethods.get(`/${this.screenCode}/get-slot-details`, {
      params: { id, warehouse },
    })
  }
}

const warehouseDiagramService = new WarehouseDiagramService()
export default warehouseDiagramService
