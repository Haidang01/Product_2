import { ACTIONS } from '@/shared/types'
import { decrypt, encrypt } from '../../shared/utils/crypto'
import { isAdmin } from '../../shared/utils/userUtils'
import { create } from 'zustand'
import { persist, StorageValue } from 'zustand/middleware'

export interface PermissionGroup {
  groupCode: string
  screens: ScreenPermission[]
}
export interface ScreenPermission {
  screenCode: string
  groupCode?: string
  actions: string[]
}

interface PermissionStore {
  permissions: PermissionGroup | null
  setPermissions: (permissions: PermissionGroup) => void
  hasPermission: (screenCode: string, action?: ACTIONS) => boolean
  hasPermissionGroup: (screenCode: string) => boolean
}

const usePermissionStore = create(
  persist<PermissionStore>(
    (set, get) => ({
      permissions: null,

      setPermissions: permissions => set({ permissions }),

      hasPermission: (
        screenCode: string,
        action: ACTIONS = ACTIONS.View
      ): boolean => {
        // Check if user is admin first
        if (isAdmin()) {
          return true
        }

        const permissions = get().permissions
        const screen = permissions?.screens.find(
          screen => screen.screenCode === screenCode
        )
        if (!screen) {
          return false
        }
        return screen?.actions.includes(action)
      },

      hasPermissionGroup: (screenCode: string): boolean => {
        // Check if user is admin first
        if (isAdmin()) {
          return true
        }

        const permissions = get().permissions
        const screen = permissions?.screens.find(screen =>
          screen.screenCode.startsWith(screenCode)
        )
        return screen ? true : false
      },
    }),
    {
      name: 'permissions',
      storage: {
        getItem: (name): StorageValue<PermissionStore> | null => {
          const str = localStorage.getItem(name)
          if (!str) return null
          try {
            const decrypted = decrypt(str)
            // Kiểm tra nếu decrypt trả về chuỗi rỗng (lỗi)
            if (!decrypted) {
              console.warn(
                'Permission data decryption failed, clearing stored data'
              )
              localStorage.removeItem(name)
              return null
            }
            return JSON.parse(decrypted)
          } catch (error) {
            console.warn('Error parsing stored permissions:', error)
            // Xóa dữ liệu lỗi khỏi localStorage
            localStorage.removeItem(name)
            return null
          }
        },
        setItem: (name, value) => {
          try {
            const encrypted = encrypt(JSON.stringify(value))
            localStorage.setItem(name, encrypted)
          } catch (error) {
            console.error('Error encrypting permissions:', error)
            // Đảm bảo rằng không lưu dữ liệu lỗi
            localStorage.removeItem(name)
          }
        },
        removeItem: name => {
          localStorage.removeItem(name)
        },
      },
    }
  )
)

export default usePermissionStore
