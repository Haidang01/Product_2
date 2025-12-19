import { usePermissionStore } from '@/app/store'
import { isAdmin } from '../utils/userUtils'

/**
 * Hook to check user permissions
 */
export function usePermission() {
  const { permissions } = usePermissionStore()

  const hasPermission = (screenCode: string, action: string): boolean => {
    if (isAdmin()) return true

    const permissionKey = `${screenCode}_${action.toUpperCase()}`
    return !!(permissions && permissionKey in permissions)
  }

  return {
    hasPermission,
    isAdmin,

    // Convenience methods for common permission checks
    canView: (screenCode: string) => hasPermission(screenCode, 'VIEW'),
    canCreate: (screenCode: string) => hasPermission(screenCode, 'CREATE'),
    canEdit: (screenCode: string) => hasPermission(screenCode, 'EDIT'),
    canUpdate: (screenCode: string) => hasPermission(screenCode, 'UPDATE'),
    canDelete: (screenCode: string) => hasPermission(screenCode, 'DELETE'),
    canExport: (screenCode: string) => hasPermission(screenCode, 'EXPORT'),
    canImport: (screenCode: string) => hasPermission(screenCode, 'IMPORT'),

    // Check multiple permissions at once
    canAny: (permissions: Array<{ screenCode: string; action: string }>) => {
      return permissions.some(({ screenCode, action }) =>
        hasPermission(screenCode, action)
      )
    },

    canAll: (permissions: Array<{ screenCode: string; action: string }>) => {
      return permissions.every(({ screenCode, action }) =>
        hasPermission(screenCode, action)
      )
    },
  }
}
