import { getJson, getRequestError, isRecord, postJson, putJson } from '../../services/apiClient'
import type {
  CreateUserRequest,
  RoleListDto,
  UserDetailDto,
  UserListDto,
  UserListRequest,
  UserListResponse,
  UserRoleDto,
  UpdateUserRolesRequest,
} from './types'

function getResponseData(response: unknown): unknown {
  return isRecord(response) && 'data' in response ? response.data : response
}

function isId(value: unknown): value is string | number {
  if (typeof value === 'number') {
    return Number.isSafeInteger(value) && value > 0
  }

  return typeof value === 'string' && /^\d+$/.test(value) && BigInt(value) > 0n
}

function isNullableString(value: unknown): value is string | null {
  return value === null || typeof value === 'string'
}

function parseUserListItem(value: unknown): UserListDto {
  if (
    !isRecord(value)
    || !isId(value.id)
    || typeof value.userName !== 'string'
    || !isNullableString(value.displayName)
    || typeof value.email !== 'string'
    || typeof value.isActive !== 'boolean'
    || !Array.isArray(value.roles)
    || !value.roles.every((role) => typeof role === 'string')
  ) {
    throw new Error('服务器返回的用户列表格式异常，请稍后重试')
  }

  return {
    id: value.id,
    userName: value.userName,
    displayName: value.displayName,
    email: value.email,
    isActive: value.isActive,
    roles: value.roles,
  }
}

function parseUserRole(value: unknown): UserRoleDto {
  if (
    !isRecord(value)
    || !isId(value.id)
    || typeof value.roleName !== 'string'
    || typeof value.description !== 'string'
  ) {
    throw new Error('服务器返回的用户详情格式异常，请稍后重试')
  }

  return {
    id: value.id,
    roleName: value.roleName,
    description: value.description,
  }
}

function parseRoleListItem(value: unknown): RoleListDto {
  if (
    !isRecord(value)
    || !isId(value.id)
    || typeof value.roleName !== 'string'
    || typeof value.description !== 'string'
  ) {
    throw new Error('服务器返回的角色列表格式异常，请稍后重试')
  }

  return {
    id: value.id,
    roleName: value.roleName,
    description: value.description,
  }
}

function parseUserDetail(value: unknown): UserDetailDto {
  if (
    !isRecord(value)
    || !isId(value.id)
    || typeof value.userName !== 'string'
    || !isNullableString(value.displayName)
    || typeof value.email !== 'string'
    || typeof value.isActive !== 'boolean'
    || typeof value.createdAt !== 'string'
    || !isNullableString(value.updatedAt)
    || !Array.isArray(value.roles)
  ) {
    throw new Error('服务器返回的用户详情格式异常，请稍后重试')
  }

  return {
    id: value.id,
    userName: value.userName,
    displayName: value.displayName,
    email: value.email,
    isActive: value.isActive,
    createdAt: value.createdAt,
    updatedAt: value.updatedAt,
    roles: value.roles.map(parseUserRole),
  }
}

export async function getUsers(
  query: UserListRequest,
  accessToken: string,
  signal?: AbortSignal,
): Promise<UserListResponse> {
  const searchParams = new URLSearchParams({
    pageIndex: String(query.pageIndex),
    pageSize: String(query.pageSize),
  })
  if (query.searchKey) {
    searchParams.set('searchKey', query.searchKey)
  }

  try {
    const response = await getJson(`/api/Users/list?${searchParams.toString()}`, accessToken, signal)
    const data = getResponseData(response)
    if (
      !isRecord(data)
      || !Array.isArray(data.items)
      || typeof data.totalItems !== 'number'
      || typeof data.pageIndex !== 'number'
      || typeof data.pageSize !== 'number'
      || typeof data.totalPages !== 'number'
    ) {
      throw new Error('服务器返回的用户列表格式异常，请稍后重试')
    }

    return {
      items: data.items.map(parseUserListItem),
      totalItems: data.totalItems,
      pageIndex: data.pageIndex,
      pageSize: data.pageSize,
      totalPages: data.totalPages,
    }
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error
    }
    throw new Error(getRequestError(error))
  }
}

export async function getUser(
  id: string,
  accessToken: string,
  signal?: AbortSignal,
): Promise<UserDetailDto> {
  try {
    if (!/^\d+$/.test(id) || BigInt(id) <= 0n) {
      throw new Error('用户编号无效')
    }

    const response = await getJson(`/api/Users/${encodeURIComponent(id)}`, accessToken, signal)
    return parseUserDetail(getResponseData(response))
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error
    }
    throw new Error(getRequestError(error))
  }
}

export async function getRoles(
  accessToken: string,
  signal?: AbortSignal,
): Promise<RoleListDto[]> {
  try {
    const response = await getJson('/api/Roles', accessToken, signal)
    const data = getResponseData(response)
    if (!Array.isArray(data)) {
      throw new Error('服务器返回的角色列表格式异常，请稍后重试')
    }

    return data.map(parseRoleListItem)
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error
    }
    throw new Error(getRequestError(error))
  }
}

export function parseRoleIds(input: string): number[] {
  const values = input.split(',').map((value) => value.trim()).filter(Boolean)
  const roleIds = values.map((value) => {
    if (!/^\d+$/.test(value)) {
      throw new Error('角色编号必须是以逗号分隔的正整数')
    }

    const roleId = Number(value)
    if (!Number.isSafeInteger(roleId) || roleId <= 0) {
      throw new Error('角色编号必须是以逗号分隔的正整数')
    }

    return roleId
  })

  return [...new Set(roleIds)]
}

export async function createUser(
  payload: CreateUserRequest,
  accessToken: string,
): Promise<void> {
  try {
    await postJson('/api/Users', payload, accessToken)
  } catch (error) {
    throw new Error(getRequestError(error))
  }
}

export async function updateUserRoles(
  payload: UpdateUserRolesRequest,
  accessToken: string,
): Promise<void> {
  try {
    await putJson('/api/Users/permissions', payload, accessToken)
  } catch (error) {
    throw new Error(getRequestError(error))
  }
}
