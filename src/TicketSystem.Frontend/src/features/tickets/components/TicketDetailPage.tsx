import { useEffect, useState } from 'react'
import { APP_NAME } from '../../../shared/constants/app'
import { BrandMark } from '../../../shared/components/BrandMark'
import { getRequestError } from '../../../services/apiClient'
import { assignTicket, getAssignableUsers, getTicket } from '../api'
import type { AssignableUserDto, TicketDto } from '../types'
import {
  formatTicketDate,
  getPriorityLabel,
  getStatusLabel,
  getTypeLabel,
} from '../ticketPresentation'

interface TicketDetailPageProps {
  accessToken: string
  canAssignTicket: boolean
  ticketId: string
  onHome: () => void
  onBack: () => void
  onLogout: () => void
}

export function TicketDetailPage({
  accessToken,
  canAssignTicket,
  ticketId,
  onHome,
  onBack,
  onLogout,
}: TicketDetailPageProps) {
  const [ticket, setTicket] = useState<TicketDto | null>(null)
  const [assignableUsers, setAssignableUsers] = useState<AssignableUserDto[]>([])
  const [isLoadingAssignableUsers, setIsLoadingAssignableUsers] = useState(canAssignTicket)
  const [assignableUsersError, setAssignableUsersError] = useState<string | null>(null)
  const [assignableUsersReloadKey, setAssignableUsersReloadKey] = useState(0)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [reloadKey, setReloadKey] = useState(0)
  const [assigneeId, setAssigneeId] = useState('')
  const [isAssigning, setIsAssigning] = useState(false)
  const [assignError, setAssignError] = useState<string | null>(null)
  const [assignSuccess, setAssignSuccess] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()
    setIsLoading(true)
    setError(null)

    getTicket(ticketId, accessToken, controller.signal)
      .then(setTicket)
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
  }, [accessToken, ticketId, reloadKey])

  useEffect(() => {
    if (!canAssignTicket) {
      return
    }

    const controller = new AbortController()
    setIsLoadingAssignableUsers(true)
    setAssignableUsersError(null)

    getAssignableUsers(accessToken, controller.signal)
      .then(setAssignableUsers)
      .catch((requestError: unknown) => {
        if (!controller.signal.aborted) {
          setAssignableUsersError(getRequestError(requestError))
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setIsLoadingAssignableUsers(false)
        }
      })

    return () => controller.abort()
  }, [accessToken, canAssignTicket, assignableUsersReloadKey])

  async function handleAssign(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const parsedAssigneeId = Number(assigneeId)
    if (!Number.isSafeInteger(parsedAssigneeId) || parsedAssigneeId <= 0) {
      setAssignError('请选择有效的处理人')
      setAssignSuccess(null)
      return
    }

    setIsAssigning(true)
    setAssignError(null)
    setAssignSuccess(null)
    try {
      await assignTicket(ticketId, parsedAssigneeId, accessToken)
      setAssigneeId('')
      setAssignSuccess('工单已成功指派')
      setReloadKey((key) => key + 1)
    } catch (requestError: unknown) {
      setAssignError(getRequestError(requestError))
    } finally {
      setIsAssigning(false)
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
          <button className="ticket-link-button" onClick={onBack} type="button">返回工单列表</button>
          <button className="ticket-link-button" onClick={onLogout} type="button">退出登录</button>
        </div>
      </header>

      <section className="ticket-detail-content">
        <button className="ticket-back-button" onClick={onBack} type="button">
          <span aria-hidden="true">←</span> 返回工单列表
        </button>

        {isLoading ? (
          <div className="ticket-list-state" role="status">正在加载工单详情…</div>
        ) : error ? (
          <div className="ticket-list-state ticket-list-error" role="alert">
            <p>{error}</p>
            <button className="secondary-button" onClick={() => setReloadKey((key) => key + 1)} type="button">
              重新加载
            </button>
          </div>
        ) : ticket ? (
          <>
            <div className="ticket-detail-heading">
              <div className="ticket-detail-identity">
                <span className="ticket-detail-number">{ticket.ticketNo || `#${ticket.id}`}</span>
                <span className={`ticket-status status-${ticket.status.toLowerCase()}`}>
                  {getStatusLabel(ticket.status)}
                </span>
              </div>
              <h1>{ticket.title}</h1>
              <p>创建于 {formatTicketDate(ticket.createdAt)}</p>
            </div>

            <div className="ticket-detail-meta">
              <div>
                <span>问题类型</span>
                <strong>{getTypeLabel(ticket.ticketType)}</strong>
              </div>
              <div>
                <span>优先级</span>
                <strong className={`priority-text-${ticket.priority.toLowerCase()}`}>
                  {getPriorityLabel(ticket.priority)}
                </strong>
              </div>
              <div>
                <span>提交人</span>
                <strong>{ticket.creatorName || '未知'}</strong>
              </div>
              <div>
                <span>处理人</span>
                <strong>{ticket.assigneeName || '暂未分配'}</strong>
              </div>
              <div>
                <span>最后更新</span>
                <strong>{formatTicketDate(ticket.updatedAt)}</strong>
              </div>
              {ticket.closedAt && (
                <div>
                  <span>关闭时间</span>
                  <strong>{formatTicketDate(ticket.closedAt)}</strong>
                </div>
              )}
            </div>

            {canAssignTicket && (
              <section className="ticket-assign-panel" aria-labelledby="ticket-assign-title">
                <h2 id="ticket-assign-title">指派工单</h2>
                {assignableUsersError ? (
                  <div className="ticket-list-error" role="alert">
                    <p>{assignableUsersError}</p>
                    <button
                      className="secondary-button"
                      onClick={() => setAssignableUsersReloadKey((key) => key + 1)}
                      type="button"
                    >
                      重新加载处理人
                    </button>
                  </div>
                ) : assignableUsers.length === 0 && !isLoadingAssignableUsers ? (
                  <p className="ticket-assign-empty">暂无可指派的处理人。</p>
                ) : (
                  <form className="ticket-assign-form" onSubmit={handleAssign}>
                    <label className="field">
                      <span>选择处理人</span>
                      <select
                        aria-describedby={assignError ? 'ticket-assign-error' : undefined}
                        disabled={isLoadingAssignableUsers || isAssigning}
                        onChange={(event) => {
                          setAssigneeId(event.target.value)
                          setAssignError(null)
                          setAssignSuccess(null)
                        }}
                        required
                        value={assigneeId}
                      >
                        <option value="">
                          {isLoadingAssignableUsers ? '正在加载处理人…' : '请选择处理人'}
                        </option>
                        {assignableUsers.map((user) => (
                          <option key={user.id} value={user.id}>
                            {user.displayName && user.displayName !== user.userName
                              ? `${user.displayName}（${user.userName}）`
                              : user.userName}
                          </option>
                        ))}
                      </select>
                    </label>
                    <button
                      className="primary-button"
                      disabled={isAssigning || isLoadingAssignableUsers}
                      type="submit"
                    >
                      {isAssigning ? '正在指派…' : '确认指派'}
                    </button>
                  </form>
                )}
                {assignError && <p className="ticket-assign-error" id="ticket-assign-error" role="alert">{assignError}</p>}
                {assignSuccess && <p className="ticket-assign-success" role="status">{assignSuccess}</p>}
              </section>
            )}

            <section className="ticket-description-panel" aria-labelledby="ticket-description-title">
              <h2 id="ticket-description-title">问题描述</h2>
              <p>{ticket.description}</p>
            </section>
          </>
        ) : null}
      </section>
      <footer className="page-footer">TicketSystem <span>·</span> 让协作更简单</footer>
    </main>
  )
}
