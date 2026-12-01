import { isRecord, postJson } from '../../services/apiClient'
import type { AuthUser, LoginRequest, RegisterRequest } from './types'

export async function register(payload: RegisterRequest): Promise<void> {
  await postJson('/api/auth/register', payload)
}

export async function login(payload: LoginRequest): Promise<AuthUser> {
  const body = await postJson('/api/auth/login', payload)
  const data = isRecord(body) && isRecord(body.data) ? body.data : null

  if (
    !data
    || typeof data.id !== 'number'
    || typeof data.username !== 'string'
    || typeof data.token !== 'string'
  ) {
    throw new Error('登录响应格式异常，请稍后重试')
  }

  return {
    id: data.id,
    username: data.username,
    token: data.token,
  }
}
