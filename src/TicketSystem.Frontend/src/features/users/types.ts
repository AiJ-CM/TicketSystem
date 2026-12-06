export interface UserListDto {
  id: number | string
  userName: string
  displayName: string | null
  email: string
  isActive: boolean
  roles: string[]
}

export interface UserRoleDto {
  id: number | string
  roleName: string
  description: string
}

export interface RoleListDto {
  id: number | string
  roleName: string
  description: string
}

export interface UserDetailDto {
  id: number | string
  userName: string
  displayName: string | null
  email: string
  isActive: boolean
  createdAt: string
  updatedAt: string | null
  roles: UserRoleDto[]
}

export interface UserListRequest {
  pageIndex: number
  pageSize: number
  searchKey?: string
}

export interface UserListResponse {
  items: UserListDto[]
  totalItems: number
  pageIndex: number
  pageSize: number
  totalPages: number
}

export interface CreateUserRequest {
  username: string
  password: string
  email: string
  roleIds: number[]
}

export interface UpdateUserRolesRequest {
  userId: number | string
  roleIds: number[]
}
