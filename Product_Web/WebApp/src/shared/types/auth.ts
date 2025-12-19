// Auth related types
export interface LoginRequest {
  userName: string
  password: string
}

export interface LoginResponse {
  token: string
  userInfo: UserInfo
}

export interface UserInfo {
  userName: string
  groupCode: string
  fullName?: string
  email?: string
  lastLoginAt?: string
  isHdCore?: boolean
}

export interface PermissionGroup {
  [key: string]: boolean 
}

// Auth store state
export interface AuthState {
  token: string | null
  userInfo: UserInfo | null
  permissions: PermissionGroup | null
  isAuthenticated: boolean
  isLoading: boolean
  error: string | null
}

// Auth actions - login now handled by React Query hooks
export interface AuthActions {
  logout: () => void
  setToken: (token: string) => void
  setUserInfo: (userInfo: UserInfo) => void
  setPermissions: (permissions: PermissionGroup) => void
  clearAuth: () => void
  setError: (error: string | null) => void
}

// Remember me data
export interface RememberMeData {
  encryptedUsername: string
  encryptedPassword: string
  timestamp: number
}
