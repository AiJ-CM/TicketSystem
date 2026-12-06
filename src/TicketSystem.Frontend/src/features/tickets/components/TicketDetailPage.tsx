import { useEffect, useState, type FormEvent } from 'react'
import { APP_NAME } from '../../../shared/constants/app'
import { BrandMark } from '../../../shared/components/BrandMark'
import { getRequestError } from '../../../services/apiClient'
import {
  assignTicket,
  closeTicket,
  createTicketComment,
  getAssignableUsers,
  getTicketAudits,
  getTicket,
  getTicketComments,
  updateTicketStatus,
} from '../api'
import {
  TicketStatus,
  type AssignableUserDto,
  type TicketAuditDto,
  type TicketCommentDto,
  type TicketDto,
} from '../types'
import {
  formatTicketDate,
  getPriorityLabel,
  getStatusLabel,
  getTypeLabel,
} from '../ticketPresentation'

interface TicketDetailPageProps {
  accessToken: string
  canAssignTicket: boolean
  canCreateComment: boolean
  canReadComments: boolean
  canUpdateTicket: boolean
  canViewAudit: boolean
  currentUserId: number
  ticketId: string
  onHome: () => void
  onBack: () => void
  onLogout: () => void
}

export function TicketDetailPage({
  accessToken,
  canAssignTicket,
  canCreateComment,
  canReadComments,
  canUpdateTicket,
  canViewAudit,
  currentUserId,
  ticketId,
  onHome,
  onBack,
  onLogout,
}: TicketDetailPageProps) {
  const [ticket, setTicket] = useState<TicketDto | null>(null)
  const [comments, setComments] = useState<TicketCommentDto[]>([])
  const [isLoadingComments, setIsLoadingComments] = useState(canReadComments)
  const [commentsError, setCommentsError] = useState<string | null>(null)
  const [commentsReloadKey, setCommentsReloadKey] = useState(0)
  const [commentContent, setCommentContent] = useState('')
  const [isSubmittingComment, setIsSubmittingComment] = useState(false)
  const [commentError, setCommentError] = useState<string | null>(null)
  const [commentSuccess, setCommentSuccess] = useState<string | null>(null)
  const [audits, setAudits] = useState<TicketAuditDto[]>([])
  const [isLoadingAudits, setIsLoadingAudits] = useState(canViewAudit)
  const [auditsError, setAuditsError] = useState<string | null>(null)
  const [auditsReloadKey, setAuditsReloadKey] = useState(0)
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
  const [isCompleting, setIsCompleting] = useState(false)
  const [completeError, setCompleteError] = useState<string | null>(null)
  const [completeSuccess, setCompleteSuccess] = useState<string | null>(null)
  const [isReopening, setIsReopening] = useState(false)
  const [reopenError, setReopenError] = useState<string | null>(null)
  const [reopenSuccess, setReopenSuccess] = useState<string | null>(null)
  const [isClosing, setIsClosing] = useState(false)
  const [closeError, setCloseError] = useState<string | null>(null)
  const [closeSuccess, setCloseSuccess] = useState<string | null>(null)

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
    if (!canReadComments) {
      setIsLoadingComments(false)
      return
    }

    const controller = new AbortController()
    setIsLoadingComments(true)
    setCommentsError(null)

    getTicketComments(ticketId, accessToken, controller.signal)
      .then(setComments)
      .catch((requestError: unknown) => {
        if (!controller.signal.aborted) {
          setCommentsError(getRequestError(requestError))
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setIsLoadingComments(false)
        }
      })

    return () => controller.abort()
  }, [accessToken, canReadComments, commentsReloadKey, ticketId])

  useEffect(() => {
    if (!canViewAudit) {
      setIsLoadingAudits(false)
      return
    }

    const controller = new AbortController()
    setIsLoadingAudits(true)
    setAuditsError(null)

    getTicketAudits(ticketId, accessToken, controller.signal)
      .then(setAudits)
      .catch((requestError: unknown) => {
        if (!controller.signal.aborted) {
          setAuditsError(getRequestError(requestError))
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setIsLoadingAudits(false)
        }
      })

    return () => controller.abort()
  }, [accessToken, auditsReloadKey, canViewAudit, ticketId])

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

  async function handleSubmitComment(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const content = commentContent.trim()
    if (!content) {
      setCommentError('评论内容不能为空')
      setCommentSuccess(null)
      return
    }

    setIsSubmittingComment(true)
    setCommentError(null)
    setCommentSuccess(null)
    try {
      await createTicketComment(ticketId, content, accessToken)
      setCommentContent('')
      setCommentSuccess('评论已发布')
      if (canReadComments) {
        setCommentsReloadKey((key) => key + 1)
      }
    } catch (requestError: unknown) {
      setCommentError(getRequestError(requestError))
    } finally {
      setIsSubmittingComment(false)
    }
  }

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

  async function handleComplete() {
    setIsCompleting(true)
    setCompleteError(null)
    setCompleteSuccess(null)
    try {
      await updateTicketStatus(ticketId, TicketStatus.PendingUser, accessToken)
      setCompleteSuccess('工单已完成，并已转为等待回复')
      setReloadKey((key) => key + 1)
    } catch (requestError: unknown) {
      setCompleteError(getRequestError(requestError))
    } finally {
      setIsCompleting(false)
    }
  }

  async function handleReopen() {
    setIsReopening(true)
    setReopenError(null)
    setReopenSuccess(null)
    try {
      await updateTicketStatus(ticketId, TicketStatus.Reopened, accessToken)
      setReopenSuccess('工单已重新打开')
      setReloadKey((key) => key + 1)
    } catch (requestError: unknown) {
      setReopenError(getRequestError(requestError))
    } finally {
      setIsReopening(false)
    }
  }

  async function handleCloseTicket() {
    setIsClosing(true)
    setCloseError(null)
    setCloseSuccess(null)
    try {
      await closeTicket(ticketId, accessToken)
      setCloseSuccess('工单已关闭')
      setReloadKey((key) => key + 1)
    } catch (requestError: unknown) {
      setCloseError(getRequestError(requestError))
    } finally {
      setIsClosing(false)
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

            {canUpdateTicket && ticket.status.toLowerCase() === 'resolved' && (
              <section className="ticket-assign-panel" aria-labelledby="ticket-reopen-title">
                <h2 id="ticket-reopen-title">重新打开工单</h2>
                <button
                  className="secondary-button"
                  disabled={isReopening}
                  onClick={handleReopen}
                  type="button"
                >
                  {isReopening ? '正在重新打开…' : '重新打开'}
                </button>
                {reopenError && <p className="ticket-assign-error" role="alert">{reopenError}</p>}
                {reopenSuccess && <p className="ticket-assign-success" role="status">{reopenSuccess}</p>}
              </section>
            )}

            {canUpdateTicket
              && String(ticket.assigneeId) === String(currentUserId)
              && ['open', 'inprogress'].includes(ticket.status.toLowerCase()) && (
                <section className="ticket-assign-panel" aria-labelledby="ticket-complete-title">
                  <h2 id="ticket-complete-title">工单处理</h2>
                  <button
                    className="primary-button"
                    disabled={isCompleting}
                    onClick={handleComplete}
                    type="button"
                  >
                    {isCompleting ? '正在更新…' : '完成'}
                  </button>
                  {completeError && <p className="ticket-assign-error" role="alert">{completeError}</p>}
                  {completeSuccess && <p className="ticket-assign-success" role="status">{completeSuccess}</p>}
                </section>
              )}

            {canUpdateTicket
              && ['open', 'inprogress', 'pendinguser', 'resolved'].includes(ticket.status.toLowerCase()) && (
              <section className="ticket-assign-panel" aria-labelledby="ticket-close-title">
                <h2 id="ticket-close-title">关闭工单</h2>
                <button
                  className="secondary-button"
                  disabled={isClosing}
                  onClick={handleCloseTicket}
                  type="button"
                >
                  {isClosing ? '正在关闭…' : '关闭工单'}
                </button>
                {closeError && <p className="ticket-assign-error" role="alert">{closeError}</p>}
                {closeSuccess && <p className="ticket-assign-success" role="status">{closeSuccess}</p>}
              </section>
            )}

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

            {(canReadComments || canCreateComment) && (
              <section className="ticket-comments-panel" aria-labelledby="ticket-comments-title">
                <h2 id="ticket-comments-title">评论</h2>
                {canCreateComment && (
                  <form className="ticket-comment-form" onSubmit={(event) => void handleSubmitComment(event)}>
                    <label className="field" htmlFor="ticket-comment-content">
                      <span>添加评论</span>
                      <textarea
                        id="ticket-comment-content"
                        maxLength={2000}
                        onChange={(event) => {
                          setCommentContent(event.target.value)
                          setCommentError(null)
                          setCommentSuccess(null)
                        }}
                        placeholder="写下评论内容…"
                        required
                        value={commentContent}
                      />
                    </label>
                    <div className="ticket-comment-submit">
                      {commentError && <p className="ticket-assign-error" role="alert">{commentError}</p>}
                      {commentSuccess && <p className="ticket-assign-success" role="status">{commentSuccess}</p>}
                      <button className="primary-button" disabled={isSubmittingComment} type="submit">
                        {isSubmittingComment ? '正在发布…' : '发表评论'}
                      </button>
                    </div>
                  </form>
                )}
                {canReadComments && (
                  <div className="ticket-comment-list">
                    {isLoadingComments ? (
                      <div className="ticket-list-state" role="status">正在加载评论…</div>
                    ) : commentsError ? (
                      <div className="ticket-list-state ticket-list-error" role="alert">
                        <p>{commentsError}</p>
                        <button
                          className="secondary-button"
                          onClick={() => setCommentsReloadKey((key) => key + 1)}
                          type="button"
                        >
                          重新加载评论
                        </button>
                      </div>
                    ) : comments.length === 0 ? (
                      <p className="ticket-comment-empty">暂无评论。</p>
                    ) : (
                      comments.map((comment) => (
                        <article className="ticket-comment" key={comment.id}>
                          <header className="ticket-comment-header">
                            <strong>{comment.commenterName || comment.createdBy}</strong>
                            <time dateTime={comment.createdAt}>{formatTicketDate(comment.createdAt)}</time>
                            {comment.isInternal && <span className="ticket-comment-internal">内部</span>}
                          </header>
                          <p>{comment.content}</p>
                        </article>
                      ))
                    )}
                  </div>
                )}
              </section>
            )}

            {canViewAudit && (
              <section className="ticket-audit-panel" aria-labelledby="ticket-audit-title">
                <h2 id="ticket-audit-title">审计记录</h2>
                {isLoadingAudits ? (
                  <div className="ticket-list-state" role="status">正在加载审计记录…</div>
                ) : auditsError ? (
                  <div className="ticket-list-state ticket-list-error" role="alert">
                    <p>{auditsError}</p>
                    <button
                      className="secondary-button"
                      onClick={() => setAuditsReloadKey((key) => key + 1)}
                      type="button"
                    >
                      重新加载审计记录
                    </button>
                  </div>
                ) : audits.length === 0 ? (
                  <p className="ticket-audit-empty">暂无审计记录。</p>
                ) : (
                  <div className="ticket-audit-list">
                    {audits.map((audit) => (
                      <article className="ticket-audit" key={audit.id}>
                        <header className="ticket-audit-header">
                          <strong>{audit.action}</strong>
                          <span>{audit.operatorName}</span>
                          <time dateTime={audit.createdAt}>{formatTicketDate(audit.createdAt)}</time>
                        </header>
                        {audit.businessNote && <p className="ticket-audit-note">{audit.businessNote}</p>}
                        {(audit.oldValue !== null || audit.newValue !== null) && (
                          <div className="ticket-audit-change">
                            <span>{audit.oldValue ?? '—'}</span>
                            <span aria-hidden="true">→</span>
                            <span>{audit.newValue ?? '—'}</span>
                          </div>
                        )}
                      </article>
                    ))}
                  </div>
                )}
              </section>
            )}
          </>
        ) : null}
      </section>
      <footer className="page-footer">TicketSystem <span>·</span> 让协作更简单</footer>
    </main>
  )
}
