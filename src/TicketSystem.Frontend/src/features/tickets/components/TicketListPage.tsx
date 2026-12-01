import { useEffect, useState } from 'react'
import { APP_NAME } from '../../../shared/constants/app'
import { BrandMark } from '../../../shared/components/BrandMark'
import { getRequestError } from '../../../services/apiClient'
import { getTickets } from '../api'
import { TicketStatus, type TicketDto, type TicketListResponse } from '../types'
import {
  formatTicketDate,
  getPriorityLabel,
  getStatusLabel,
  getTypeLabel,
  statusOptions,
} from '../ticketPresentation'

interface TicketListPageProps {
  accessToken: string
  canCreateTicket: boolean
  creatorId: number
  onHome: () => void
  onCreateTicket: () => void
  onSelectTicket: (id: string) => void
  onLogout: () => void
}

const pageSize = 10

const emptyResult: TicketListResponse = {
  items: [],
  totalItems: 0,
  pageIndex: 1,
  pageSize,
  totalPages: 0,
}

function TicketRow({ ticket, onSelect }: { ticket: TicketDto; onSelect: () => void }) {
  return (
    <button className="ticket-row" onClick={onSelect} type="button">
      <span className="ticket-row-main">
        <span className="ticket-row-heading">
          <strong>{ticket.title}</strong>
          <span className={`ticket-status status-${ticket.status.toLowerCase()}`}>
            {getStatusLabel(ticket.status)}
          </span>
        </span>
        <span className="ticket-row-description">{ticket.description}</span>
        <span className="ticket-row-meta">
          <span>{ticket.ticketNo || `#${ticket.id}`}</span>
          <span>{getTypeLabel(ticket.ticketType)}</span>
          <span className={`ticket-priority priority-text-${ticket.priority.toLowerCase()}`}>
            {getPriorityLabel(ticket.priority)}
          </span>
          <span>{formatTicketDate(ticket.createdAt)}</span>
        </span>
      </span>
      <span className="ticket-row-arrow" aria-hidden="true">→</span>
    </button>
  )
}

export function TicketListPage({
  accessToken,
  canCreateTicket,
  creatorId,
  onHome,
  onCreateTicket,
  onSelectTicket,
  onLogout,
}: TicketListPageProps) {
  const [statusFilter, setStatusFilter] = useState<TicketStatus | null>(null)
  const [pageIndex, setPageIndex] = useState(1)
  const [result, setResult] = useState(emptyResult)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [reloadKey, setReloadKey] = useState(0)

  useEffect(() => {
    const controller = new AbortController()
    setIsLoading(true)
    setError(null)

    getTickets({
      pageIndex,
      pageSize,
      createdBy: creatorId,
      ...(statusFilter === null ? {} : { status: statusFilter }),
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
  }, [accessToken, creatorId, pageIndex, statusFilter, reloadKey])

  function changeStatus(value: string) {
    const nextStatus = statusOptions.find((option) => String(option.value) === value)?.value ?? null
    setStatusFilter(nextStatus)
    setPageIndex(1)
  }

  return (
    <main className="ticket-page">
      <header className="ticket-topbar">
        <button className="ticket-brand" onClick={onHome} type="button" aria-label={`${APP_NAME} 首页`}>
          <BrandMark />
          <span>{APP_NAME}</span>
        </button>
        <div className="ticket-topbar-actions">
          {canCreateTicket && (
            <button className="primary-button ticket-create-action" onClick={onCreateTicket} type="button">
              创建工单 <span aria-hidden="true">+</span>
            </button>
          )}
          <button className="ticket-link-button" onClick={onLogout} type="button">退出登录</button>
        </div>
      </header>

      <section className="ticket-list-content">
        <div className="ticket-list-heading">
          <div>
            <span className="form-eyebrow">工单中心</span>
            <h1>我的工单</h1>
            <p>跟进你提交的工单处理进度。</p>
          </div>
          <label className="ticket-filter">
            <span>状态筛选</span>
            <select
              aria-label="按工单状态筛选"
              onChange={(event) => changeStatus(event.target.value)}
              value={statusFilter === null ? '' : String(statusFilter)}
            >
              <option value="">全部状态</option>
              {statusOptions.map((option) => (
                <option key={option.value} value={option.value}>{option.label}</option>
              ))}
            </select>
          </label>
        </div>

        <div className="ticket-list-summary">
          <span>{isLoading ? '正在加载工单…' : `共 ${result.totalItems} 个工单`}</span>
          {statusFilter !== null && (
            <button className="ticket-clear-filter" onClick={() => changeStatus('')} type="button">
              清除筛选
            </button>
          )}
        </div>

        <div className="ticket-list">
          {isLoading ? (
            <div className="ticket-list-state" role="status">正在加载工单…</div>
          ) : error ? (
            <div className="ticket-list-state ticket-list-error" role="alert">
              <p>{error}</p>
              <button className="secondary-button" onClick={() => setReloadKey((key) => key + 1)} type="button">
                重新加载
              </button>
            </div>
          ) : result.items.length === 0 ? (
            <div className="ticket-list-state">
              <span className="ticket-empty-icon" aria-hidden="true">□</span>
              <strong>{statusFilter === null ? '还没有工单' : '没有符合条件的工单'}</strong>
              <p>{statusFilter === null
                ? (canCreateTicket ? '提交一个工单，团队就可以开始协助你。' : '当前没有可查看的工单。')
                : '试试切换其他状态筛选。'}</p>
              {statusFilter === null && canCreateTicket && (
                <button className="primary-button" onClick={onCreateTicket} type="button">创建工单</button>
              )}
            </div>
          ) : (
            result.items.map((ticket) => (
              <TicketRow
                key={ticket.id}
                onSelect={() => onSelectTicket(String(ticket.id))}
                ticket={ticket}
              />
            ))
          )}
        </div>

        {!isLoading && !error && result.totalPages > 1 && (
          <nav className="ticket-pagination" aria-label="工单列表分页">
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
