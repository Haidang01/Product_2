import { DashboardResult } from '@/app/pages/dashboard/DashboardPage'
import { apiMethods } from '@/shared/lib/axios/apiClient'

const dashboardService = {
  async getDashboardData(searchData?: Record<string, unknown>) {
    return await apiMethods.get<DashboardResult>(
      '/dashboard/search',
      searchData
    )
  },
}

export default dashboardService
