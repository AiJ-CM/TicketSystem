import { useEffect, useState } from 'react'
import { APP_NAME } from '../../../shared/constants/app'
import { BrandMark } from '../../../shared/components/BrandMark'
import { getRequestError } from '../../../services/apiClient'
import { getAssignableUsers, getTickets } from '../api'
import {
  TicketPriority,
  TicketStatus,
  type AssignableUserDto,
  type TicketDto,
  type TicketListResponse,
} from '../types'
import {
  formatTicketDate,
  getPriorityLabel,
  getStatusLabel,
  getTypeLabel,
  priorityOptions,
  statusOptions,
} from '../ticketPresentation'

interface TicketListPageProps {
  accessToken: string
  canAssignTicket: boolean
  canCreateTicket: boolean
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
  canAssignTicket,
  canCreateTicket,
  onHome,
  onCreateTicket,
  onSelectTicket,
  onLogout,
}: TicketListPageProps) {
  const [searchInput, setSearchInput] = useState('')
  const [searchKey, setSearchKey] = useState('')
  const [statusFilter, setStatusFilter] = useState<TicketStatus | null>(null)
  const [priorityFilter, setPriorityFilter] = useState<TicketPriority | null>(null)
  const [assigneeFilter, setAssigneeFilter] = useState('')
  const [assignableUsers, setAssignableUsers] = useState<AssignableUserDto[]>([])
  const [isLoadingAssignableUsers, setIsLoadingAssignableUsers] = useState(false)
  const [assignableUsersError, setAssignableUsersError] = useState<string | null>(null)
  const [assignableUsersReloadKey, setAssignableUsersReloadKey] = useState(0)
  const [pageIndex, setPageIndex] = useState(1)
  const [result, setResult] = useState(emptyResult)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [reloadKey, setReloadKey] = useState(0)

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
  }, [accessToken, assignableUsersReloadKey, canAssignTicket])

  useEffect(() => {
    const controller = new AbortController()
    setIsLoading(true)
    setError(null)

    getTickets({
      pageIndex,
      pageSize,
      ...(statusFilter === null ? {} : { status: statusFilter }),
      ...(priorityFilter === null ? {} : { priority: priorityFilter }),
      ...(assigneeFilter === '' ? {} : { assignedTo: Number(assigneeFilter) }),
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
  }, [accessToken, assigneeFilter, pageIndex, priorityFilter, searchKey, statusFilter, reloadKey])

  function changeStatus(value: string) {
    const nextStatus = statusOptions.find((option) => String(option.value) === value)?.value ?? null
    setStatusFilter(nextStatus)
    setPageIndex(1)
  }

  function changePriority(value: string) {
    const nextPriority = priorityOptions.find((option) => String(option.value) === value)?.value ?? null
    setPriorityFilter(nextPriority)
    setPageIndex(1)
  }

  function changeAssignee(value: string) {
    setAssigneeFilter(value)
    setPageIndex(1)
  }

  function submitSearch(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSearchKey(searchInput.trim())
    setPageIndex(1)
  }

  function clearFilters() {
    setSearchInput('')
    setSearchKey('')
    setStatusFilter(null)
    setPriorityFilter(null)
    setAssigneeFilter('')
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
            <h1>工单列表</h1>
            <p>查看工单处理进度。</p>
          </div>
          <div className="ticket-filter-group">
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
            <label className="ticket-filter">
              <span>优先级筛选</span>
              <select
                aria-label="按工单优先级筛选"
                onChange={(event) => changePriority(event.target.value)}
                value={priorityFilter === null ? '' : String(priorityFilter)}
              >
                <option value="">全部优先级</option>
                {priorityOptions.map((option) => (
                  <option key={option.value} value={option.value}>{option.label}</option>
                ))}
              </select>
            </label>
            {canAssignTicket && (
              <div className="ticket-filter-with-error">
                <label className="ticket-filter">
                  <span>处理人筛选</span>
                  <select
                    aria-label="按处理人筛选"
                    disabled={isLoadingAssignableUsers || assignableUsersError !== null}
                    onChange={(event) => changeAssignee(event.target.value)}
                    value={assigneeFilter}
                  >
                    <option value="">
                      {isLoadingAssignableUsers ? '正在加载处理人…' : '全部处理人'}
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
                {assignableUsersError && (
                  <small className="ticket-assignee-filter-error" role="alert">
                    {assignableUsersError}
                    <button
                      onClick={(event) => {
                        event.preventDefault()
                        setAssignableUsersReloadKey((key) => key + 1)
                      }}
                      type="button"
                    >
                      重试
                    </button>
                  </small>
                )}
              </div>
            )}
          </div>
        </div>

        <form className="ticket-search-form" onSubmit={submitSearch} role="search">
          <input
            aria-label="搜索工单"
            onChange={(event) => setSearchInput(event.target.value)}
            placeholder="输入关键词"
            type="search"
            value={searchInput}
          />
          <button className="primary-button" type="submit">搜索</button>
        </form>

        <div className="ticket-list-summary">
          <span>{isLoading ? '正在加载工单…' : `共 ${result.totalItems} 个工单`}</span>
          {(searchKey !== '' || statusFilter !== null || priorityFilter !== null || assigneeFilter !== '') && (
            <button className="ticket-clear-filter" onClick={clearFilters} type="button">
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
              <strong>
                {searchKey === '' && statusFilter === null && priorityFilter === null && assigneeFilter === ''
                  ? '还没有工单'
                  : '没有符合条件的工单'}
              </strong>
              <p>{searchKey === '' && statusFilter === null && priorityFilter === null && assigneeFilter === ''
                ? (canCreateTicket ? '提交一个工单，团队就可以开始协助你。' : '当前没有可查看的工单。')
                : '试试调整搜索关键词或筛选条件。'}</p>
              {searchKey === '' && statusFilter === null && priorityFilter === null && assigneeFilter === '' && canCreateTicket && (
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
