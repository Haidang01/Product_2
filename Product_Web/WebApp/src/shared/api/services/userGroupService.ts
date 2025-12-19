import { BaseService } from './baseService'
import { apiMethods } from '@/shared/lib/axios/apiClient'
import { SCREEN_CODES } from '@/shared/constants'
// Local type definition since external import path may not exist
interface PermissionType {
  [key: string]: any
}

class UserGroupService extends BaseService {
  constructor() {
    super(SCREEN_CODES.USER.GROUP)
  }

  async updatePermission(data: PermissionType[]): Promise<boolean> {
    return apiMethods.post(`/${this.screenCode}/update-permission`, data)
  }
}

const userGroupService = new UserGroupService()
export default userGroupService
