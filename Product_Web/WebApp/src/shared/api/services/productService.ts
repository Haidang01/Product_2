import { BaseService } from './baseService'
import { apiMethods } from '@/shared/lib/axios/apiClient'
import { SCREEN_CODES } from '@/shared/constants'

class ProductService extends BaseService {
  constructor() {
    super(SCREEN_CODES.MASTER.ITEM)
  }

  async downloadTemplatePrintLabel(): Promise<string> {
    const response = await apiMethods.get<string>(
      `/${this.screenCode}/download-template-printlabel`
    )
    return response
  }

  async initControl(): Promise<Record<string, unknown>> {
    return apiMethods.get(`/${this.screenCode}/initControls`)
  }

  async exportData(groupCode: string): Promise<string> {
    return apiMethods.get(`/${this.screenCode}/ExportDataByGroupCode`, {
      params: { groupCode },
    })
  }

  async uploadFilePrintLabel(data: string): Promise<string> {
    // External API call - có thể config từ env
    return await apiMethods.post(
      'http://118.70.132.5:3002/api/ServerPublic/upload-data-printlabel',
      data
    )
  }

  async uploadFileUpdate(body: string): Promise<string> {
    return apiMethods.post(`/${this.screenCode}/uploadUpdateData`, body)
  }

  async uploadImg(
    files: { fileName: string; fileData: string }[]
  ): Promise<string> {
    return apiMethods.post(`/${this.screenCode}/uploadProductImage`, files)
  }

  async remove(id: string): Promise<void> {
    return apiMethods.get(`/${this.screenCode}/delete`, {
      params: { id },
    })
  }
}

const productService = new ProductService()
export default productService
