import { useEffect, useState, type FormEvent } from 'react'
import { APP_NAME } from '../../../shared/constants/app'
import { BrandMark } from '../../../shared/components/BrandMark'
import { getRequestError } from '../../../services/apiClient'
import { getRoles, getUser, parseRoleIds, updateUserRoles } from '../api'
import { RoleSelector } from './RoleSelector'
import type { RoleListDto, UserDetailDto } from '../types'

interface UserDetailPageProps {
  accessToken: string
  canUpdateUser: boolean
  userId: string
  onHome: () => void
  onBack: () => void
  onLogout: () => void
}

function formatDate(value: string | null): string {
  if (!value) {
    return '暂无'
  }

  const date = new Date(value)
  return Number.isNaN(date.getTime())
    ? '时间未知'
    : new Intl.DateTimeFormat('zh-CN', { dateStyle: 'medium', timeStyle: 'short' }).format(date)
}

export function UserDetailPage({ accessToken, canUpdateUser, userId, onHome, onBack, onLogout }: UserDetailPageProps) {
  const [user, setUser] = useState<UserDetailDto | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [reloadKey, setReloadKey] = useState(0)
  const [selectedRoleIds, setSelectedRoleIds] = useState<string[]>([])
  const [roles, setRoles] = useState<RoleListDto[]>([])
  const [isLoadingRoles, setIsLoadingRoles] = useState(false)
  const [rolesError, setRolesError] = useState<string | null>(null)
  const [rolesReloadKey, setRolesReloadKey] = useState(0)
  const [isSavingRoles, setIsSavingRoles] = useState(false)
  const [roleUpdateError, setRoleUpdateError] = useState<string | null>(null)
  const [roleUpdateNotice, setRoleUpdateNotice] = useState<string | null>(null)

  useEffect(() => {
    if (!canUpdateUser) {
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
  }, [accessToken, canUpdateUser, rolesReloadKey])

  useEffect(() => {
    const controller = new AbortController()
    setIsLoading(true)
    setError(null)

    getUser(userId, accessToken, controller.signal)
      .then((loadedUser) => {
        setUser(loadedUser)
        setSelectedRoleIds(loadedUser.roles.map((role) => String(role.id)))
      })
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
  }, [accessToken, reloadKey, userId])

  async function submitRoleUpdate(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!user) {
      return
    }

    setIsSavingRoles(true)
    setRoleUpdateError(null)
    setRoleUpdateNotice(null)

    try {
      await updateUserRoles({
        userId: user.id,
        roleIds: parseRoleIds(selectedRoleIds.join(',')),
      }, accessToken)
      setRoleUpdateNotice('角色更新成功。')
      setReloadKey((key) => key + 1)
    } catch (requestError) {
      setRoleUpdateError(getRequestError(requestError))
    } finally {
      setIsSavingRoles(false)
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
          <button className="ticket-link-button" onClick={onBack} type="button">返回用户列表</button>
          <button className="ticket-link-button" onClick={onLogout} type="button">退出登录</button>
        </div>
      </header>

      <section className="ticket-detail-content">
        <button className="ticket-back-button" onClick={onBack} type="button">
          <span aria-hidden="true">←</span> 返回用户列表
        </button>

        {isLoading ? (
          <div className="ticket-list-state" role="status">正在加载用户详情…</div>
        ) : error ? (
          <div className="ticket-list-state ticket-list-error" role="alert">
            <p>{error}</p>
            <button className="secondary-button" onClick={() => setReloadKey((key) => key + 1)} type="button">
              重新加载
            </button>
          </div>
        ) : user ? (
          <>
            <div className="ticket-detail-heading">
              <div className="ticket-detail-identity">
                <span className="ticket-detail-number">用户 #{user.id}</span>
                <span className={`user-active-state${user.isActive ? ' active' : ''}`}>
                  {user.isActive ? '启用' : '停用'}
                </span>
              </div>
              <h1>{user.displayName || user.userName}</h1>
              <p>@{user.userName}</p>
            </div>

            <div className="ticket-detail-meta">
              <div>
                <span>邮箱</span>
                <strong>{user.email}</strong>
              </div>
              <div>
                <span>用户 ID</span>
                <strong>{user.id}</strong>
              </div>
              <div>
                <span>创建时间</span>
                <strong>{formatDate(user.createdAt)}</strong>
              </div>
              <div>
                <span>最后更新</span>
                <strong>{formatDate(user.updatedAt)}</strong>
              </div>
            </div>

            <section className="user-detail-roles" aria-labelledby="user-roles-title">
              <h2 id="user-roles-title">角色</h2>
              {user.roles.length > 0 ? (
                <div className="user-detail-role-list">
                  {user.roles.map((role) => (
                    <article className="user-detail-role" key={role.id}>
                      <strong>{role.roleName}</strong>
                      <p>{role.description || '暂无角色说明'}</p>
                    </article>
                  ))}
                </div>
              ) : (
                <p className="user-role-empty">该用户尚未分配角色。</p>
              )}
              {canUpdateUser && (
                <form className="user-management-form user-role-edit-form" onSubmit={(event) => void submitRoleUpdate(event)}>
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
                      idPrefix="update-user"
                      onChange={setSelectedRoleIds}
                      roles={roles}
                      selectedRoleIds={selectedRoleIds}
                    />
                  )}
                  {roleUpdateError && <p className="form-message error-message" role="alert">{roleUpdateError}</p>}
                  {roleUpdateNotice && <p className="form-message success-message" role="status">{roleUpdateNotice}</p>}
                  <button className="primary-button" disabled={isSavingRoles || isLoadingRoles || rolesError !== null} type="submit">
                    {isSavingRoles ? '正在保存…' : '保存角色'}
                  </button>
                </form>
              )}
            </section>
          </>
        ) : null}
      </section>
      <footer className="page-footer">TicketSystem <span>·</span> 让协作更简单</footer>
    </main>
  )
}
