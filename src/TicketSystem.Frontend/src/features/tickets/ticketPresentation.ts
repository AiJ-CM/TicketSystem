import { TicketPriority, TicketStatus } from './types'

export const statusOptions: Array<{ value: TicketStatus; label: string }> = [
  { value: TicketStatus.Open, label: '待分配' },
  { value: TicketStatus.InProgress, label: '处理中' },
  { value: TicketStatus.PendingUser, label: '等待回复' },
  { value: TicketStatus.Resolved, label: '已解决' },
  { value: TicketStatus.Closed, label: '已关闭' },
  { value: TicketStatus.Reopened, label: '已重开' },
]

export const priorityOptions: Array<{ value: TicketPriority; label: string }> = [
  { value: TicketPriority.Low, label: '低' },
  { value: TicketPriority.Medium, label: '普通' },
  { value: TicketPriority.High, label: '高' },
  { value: TicketPriority.Urgent, label: '紧急' },
]

const statusLabels: Record<string, string> = {
  Open: '待分配',
  InProgress: '处理中',
  PendingUser: '等待回复',
  Resolved: '已解决',
  Closed: '已关闭',
  Reopened: '已重开',
}

const typeLabels: Record<string, string> = {
  Bug: '故障报错',
  FeatureRequest: '功能需求',
  Question: '业务咨询',
  AccountData: '账户或数据',
  Other: '其他',
}

const priorityLabels: Record<string, string> = {
  Low: '低',
  Medium: '普通',
  High: '高',
  Urgent: '紧急',
}

export function getStatusLabel(status: string): string {
  return statusLabels[status] ?? status
}

export function getTypeLabel(type: string): string {
  return typeLabels[type] ?? type
}

export function getPriorityLabel(priority: string): string {
  return priorityLabels[priority] ?? priority
}

export function formatTicketDate(value: string | null): string {
  if (!value) {
    return '暂无'
  }

  const date = new Date(value)
  return Number.isNaN(date.getTime())
    ? '时间未知'
    : new Intl.DateTimeFormat('zh-CN', { dateStyle: 'medium', timeStyle: 'short' }).format(date)
}
