import { getJson, isRecord, postJson } from '../../services/apiClient'
import type { AuthUser, LoginRequest, RegisterRequest } from './types'

function isStringArray(value: unknown): value is string[] {
  return Array.isArray(value) && value.every((item) => typeof item === 'string')
}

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

  const profileResponse = await getJson('/api/auth/profile', data.token)
  const profile = isRecord(profileResponse) && isRecord(profileResponse.data)
    ? profileResponse.data
    : null

  if (
    !profile
    || profile.id !== data.id
    || !isStringArray(profile.roles)
    || !isStringArray(profile.permissions)
  ) {
    throw new Error('角色权限响应格式异常，请稍后重试')
  }

  return {
    id: data.id,
    username: data.username,
    token: data.token,
    roles: profile.roles,
    permissions: profile.permissions,
  }
}
