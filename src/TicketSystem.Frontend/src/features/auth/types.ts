export interface RegisterRequest {
  username: string
  password: string
  email: string
}

export interface LoginRequest {
  username: string
  password: string
}

export interface AuthUser {
  id: number
  username: string
  token: string
}

export type RequestStatus = 'idle' | 'loading' | 'succeeded' | 'failed'

export interface AuthState {
  user: AuthUser | null
  loginStatus: RequestStatus
  registerStatus: RequestStatus
  error: string | null
}
