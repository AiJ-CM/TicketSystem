import { useEffect, useState } from 'react'
import { APP_NAME } from '../../../shared/constants/app'
import { BrandMark } from '../../../shared/components/BrandMark'
import { getRequestError } from '../../../services/apiClient'
import { getTicket } from '../api'
import type { TicketDto } from '../types'
import {
  formatTicketDate,
  getPriorityLabel,
  getStatusLabel,
  getTypeLabel,
} from '../ticketPresentation'

interface TicketDetailPageProps {
  accessToken: string
  ticketId: string
  onHome: () => void
  onBack: () => void
  onLogout: () => void
}

export function TicketDetailPage({
  accessToken,
  ticketId,
  onHome,
  onBack,
  onLogout,
}: TicketDetailPageProps) {
  const [ticket, setTicket] = useState<TicketDto | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [reloadKey, setReloadKey] = useState(0)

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
