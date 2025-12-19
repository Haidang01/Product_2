import { apiMethods } from '@/shared/lib/axios/apiClient'
import { LoginRequest, LoginResponse, PermissionGroup } from '@/shared/types'

export const authService = {
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    try {
      return await apiMethods.post<LoginResponse>(
        `/systemLogin/signin`,
        credentials
      )
    } catch (error) {
      console.error('Login error:', error)
      throw error
    }
  },

  /**
   * Get user permissions by username
   */
  async getPermissions(username: string): Promise<PermissionGroup> {
    try {
      const response = await apiMethods.get<PermissionGroup>(
        `/systemLogin/permissions`,
        { username }
      )
      return response
    } catch (error) {
      console.error('Get permissions error:', error)
      throw error
    }
  },

  /**
   * Logout user
   */
  async logout(): Promise<void> {
    try {
      await apiMethods.post<void>('/systemLogin/signout')
    } catch (error) {
      console.error('Logout error:', error)
      throw error
    }
  },
}
