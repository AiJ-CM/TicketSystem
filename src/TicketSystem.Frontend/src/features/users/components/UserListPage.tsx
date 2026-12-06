import { useEffect, useState, type FormEvent } from 'react'
import { APP_NAME } from '../../../shared/constants/app'
import { BrandMark } from '../../../shared/components/BrandMark'
import { getRequestError } from '../../../services/apiClient'
import { createUser, getRoles, getUsers, parseRoleIds } from '../api'
import { RoleSelector } from './RoleSelector'
import type { RoleListDto, UserListResponse } from '../types'

interface UserListPageProps {
  accessToken: string
  canReadUsers: boolean
  canCreateUsers: boolean
  onHome: () => void
  onLogout: () => void
  onSelectUser: (id: string) => void
}

const pageSize = 10

const emptyResult: UserListResponse = {
  items: [],
  totalItems: 0,
  pageIndex: 1,
  pageSize,
  totalPages: 0,
}

export function UserListPage({
  accessToken,
  canReadUsers,
  canCreateUsers,
  onHome,
  onLogout,
  onSelectUser,
}: UserListPageProps) {
  const [searchInput, setSearchInput] = useState('')
  const [searchKey, setSearchKey] = useState('')
  const [pageIndex, setPageIndex] = useState(1)
  const [result, setResult] = useState(emptyResult)
  const [isLoading, setIsLoading] = useState(canReadUsers)
  const [error, setError] = useState<string | null>(null)
  const [reloadKey, setReloadKey] = useState(0)
  const [showCreateForm, setShowCreateForm] = useState(false)
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [email, setEmail] = useState('')
  const [selectedRoleIds, setSelectedRoleIds] = useState<string[]>([])
  const [roles, setRoles] = useState<RoleListDto[]>([])
  const [isLoadingRoles, setIsLoadingRoles] = useState(false)
  const [rolesError, setRolesError] = useState<string | null>(null)
  const [rolesReloadKey, setRolesReloadKey] = useState(0)
  const [isCreating, setIsCreating] = useState(false)
  const [createError, setCreateError] = useState<string | null>(null)
  const [createNotice, setCreateNotice] = useState<string | null>(null)

  useEffect(() => {
    if (!canCreateUsers || !showCreateForm) {
      return
    }

    const controller = new AbortController()
    setIsLoadingRoles(true)
    setRolesError(null)

    getRoles(accessToken, controller.signal)
      .then(setRoles)
      .catch((requestError: unknown) => {
        if (!controller.signal.aborted) {
          setRolesError(getRequestError(requestError))
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setIsLoadingRoles(false)
        }
      })

    return () => controller.abort()
  }, [accessToken, canCreateUsers, rolesReloadKey, showCreateForm])

  useEffect(() => {
    if (!canReadUsers) {
      setIsLoading(false)
      return
    }

    const controller = new AbortController()
    setIsLoading(true)
    setError(null)

    getUsers({
      pageIndex,
      pageSize,
      ...(searchKey === '' ? {} : { searchKey }),
    }, accessToken, controller.signal)
      .then(setResult)
      .catch((requestError: unknown) => {
        if (!controller.signal.aborted) {
          setError(getRequestError(requestError))
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setIsLoading(false)
        }
      })

    return () => controller.abort()
  }, [accessToken, canReadUsers, pageIndex, reloadKey, searchKey])

  function submitSearch(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSearchKey(searchInput.trim())
    setPageIndex(1)
  }

  async function submitCreateUser(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setIsCreating(true)
    setCreateError(null)
    setCreateNotice(null)

    try {
      await createUser({
        username: username.trim(),
        password,
        email: email.trim(),
        roleIds: parseRoleIds(selectedRoleIds.join(',')),
      }, accessToken)
      setCreateNotice('用户创建成功。')
      setUsername('')
      setPassword('')
      setEmail('')
      setSelectedRoleIds([])
      if (canReadUsers) {
        setReloadKey((key) => key + 1)
      }
    } catch (requestError) {
      setCreateError(getRequestError(requestError))
    } finally {
      setIsCreating(false)
    }
  }

  return (
    <main className="ticket-page">
      <header className="ticket-topbar">
        <button className="ticket-brand" onClick={onHome} type="button" aria-label={`${APP_NAME} 首页`}>
          <BrandMark />
          <span>{APP_NAME}</span>
        </button>
        <div className="ticket-topbar-actions">
          <button className="ticket-link-button" onClick={onLogout} type="button">退出登录</button>
        </div>
      </header>

      <section className="ticket-list-content">
        <div className="ticket-list-heading">
          <div>
            <span className="form-eyebrow">用户管理</span>
            <h1>{canReadUsers ? '用户列表' : '创建用户'}</h1>
            <p>{canReadUsers ? '搜索并查看系统用户及其角色。' : '创建新的系统用户并分配角色。'}</p>
          </div>
          {canCreateUsers && (
            <button
              className="primary-button user-create-toggle"
              onClick={() => {
                setShowCreateForm((shown) => !shown)
                setCreateError(null)
                setCreateNotice(null)
              }}
              type="button"
            >
              {showCreateForm ? '取消创建' : '创建用户'}
            </button>
          )}
        </div>

        {canCreateUsers && showCreateForm && (
          <form className="user-management-form" onSubmit={(event) => void submitCreateUser(event)}>
            <h2>创建用户</h2>
            <label className="field">
              <span>用户名</span>
              <input autoComplete="username" maxLength={50} onChange={(event) => setUsername(event.target.value)} required value={username} />
            </label>
            <label className="field">
              <span>邮箱</span>
              <input autoComplete="email" maxLength={100} onChange={(event) => setEmail(event.target.value)} required type="email" value={email} />
            </label>
            <label className="field">
              <span>初始密码</span>
              <input autoComplete="new-password" maxLength={100} minLength={8} onChange={(event) => setPassword(event.target.value)} required type="password" value={password} />
            </label>
            {isLoadingRoles ? (
              <p className="user-role-load-state" role="status">正在加载角色…</p>
            ) : rolesError ? (
              <div className="user-role-load-error" role="alert">
                <p>{rolesError}</p>
                <button className="secondary-button" onClick={() => setRolesReloadKey((key) => key + 1)} type="button">
                  重新加载角色
                </button>
              </div>
            ) : (
              <RoleSelector
                idPrefix="create-user"
                onChange={setSelectedRoleIds}
                roles={roles}
                selectedRoleIds={selectedRoleIds}
              />
            )}
            {createError && <p className="form-message error-message" role="alert">{createError}</p>}
            {createNotice && <p className="form-message success-message" role="status">{createNotice}</p>}
            <button className="primary-button" disabled={isCreating || isLoadingRoles || rolesError !== null} type="submit">
              {isCreating ? '正在创建…' : '确认创建'}
            </button>
          </form>
        )}

        {canReadUsers && <form className="ticket-search-form" onSubmit={submitSearch} role="search">
          <input
            aria-label="搜索用户"
            onChange={(event) => setSearchInput(event.target.value)}
            placeholder="搜索用户名、显示名称或邮箱"
            type="search"
            value={searchInput}
          />
          <button className="primary-button" type="submit">搜索</button>
        </form>}

        {canReadUsers && <div className="ticket-list-summary">
          <span>{isLoading ? '正在加载用户…' : `共 ${result.totalItems} 个用户`}</span>
          {searchKey !== '' && (
            <button
              className="ticket-clear-filter"
              onClick={() => {
                setSearchInput('')
                setSearchKey('')
                setPageIndex(1)
              }}
              type="button"
            >
              清除搜索
            </button>
          )}
        </div>}

        {canReadUsers && <div className="ticket-list">
          {isLoading ? (
            <div className="ticket-list-state" role="status">正在加载用户…</div>
          ) : error ? (
            <div className="ticket-list-state ticket-list-error" role="alert">
              <p>{error}</p>
              <button
                className="secondary-button"
                onClick={() => setReloadKey((key) => key + 1)}
                type="button"
              >
                重新加载
              </button>
            </div>
          ) : result.items.length === 0 ? (
            <div className="ticket-list-state">
              <strong>{searchKey === '' ? '暂无用户' : '没有符合条件的用户'}</strong>
              <p>{searchKey === '' ? '当前没有可查看的用户。' : '试试其他搜索关键词。'}</p>
            </div>
          ) : (
            result.items.map((user) => (
              <button
                className="user-row"
                key={user.id}
                onClick={() => onSelectUser(String(user.id))}
                type="button"
              >
                <span className="user-row-main">
                  <span className="user-row-heading">
                    <strong>{user.displayName || user.userName}</strong>
                    <span className={`user-active-state${user.isActive ? ' active' : ''}`}>
                      {user.isActive ? '启用' : '停用'}
                    </span>
                  </span>
                  <span className="user-row-description">
                    {user.displayName ? `@${user.userName} · ` : ''}{user.email}
                  </span>
                  <span className="user-role-list">
                    {user.roles.length > 0
                      ? user.roles.map((role) => <span className="user-role-tag" key={role}>{role}</span>)
                      : <span className="user-role-empty">未分配角色</span>}
                  </span>
                </span>
                <span className="ticket-row-arrow" aria-hidden="true">→</span>
              </button>
            ))
          )}
        </div>}

        {canReadUsers && !isLoading && !error && result.totalPages > 1 && (
          <nav className="ticket-pagination" aria-label="用户列表分页">
            <span>第 {result.pageIndex} 页，共 {result.totalPages} 页</span>
            <div>
              <button
                className="secondary-button"
                disabled={pageIndex <= 1}
                onClick={() => setPageIndex((page) => page - 1)}
                type="button"
              >
                上一页
              </button>
              <button
                className="secondary-button"
                disabled={pageIndex >= result.totalPages}
                onClick={() => setPageIndex((page) => page + 1)}
                type="button"
              >
                下一页
              </button>
            </div>
          </nav>
        )}
      </section>
      <footer className="page-footer">TicketSystem <span>·</span> 让协作更简单</footer>
    </main>
  )
}
