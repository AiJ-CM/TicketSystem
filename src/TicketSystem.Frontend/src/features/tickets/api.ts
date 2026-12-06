import { getJson, getRequestError, isRecord, postJson } from '../../services/apiClient'
import type {
  AssignableUserDto,
  CreateTicketRequest,
  TicketAuditDto,
  TicketCommentDto,
  TicketDto,
  TicketListRequest,
  TicketListResponse,
  TicketStatus,
} from './types'

function getResponseData(response: unknown): unknown {
  return isRecord(response) && 'data' in response ? response.data : response
}

function isId(value: unknown): value is string | number {
  return (typeof value === 'string' && value.length > 0) || (typeof value === 'number' && Number.isFinite(value))
}

function isPositiveInt64(value: unknown): value is string | number {
  if (typeof value === 'number') {
    return Number.isSafeInteger(value) && value > 0
  }

  return typeof value === 'string' && /^\d+$/.test(value) && BigInt(value) > 0n
}

function isAssignableUserId(value: unknown): value is string | number {
  const parsedValue = typeof value === 'string' && /^\d+$/.test(value) ? Number(value) : value
  return typeof parsedValue === 'number' && Number.isSafeInteger(parsedValue) && parsedValue > 0
}

function parseTicketComment(value: unknown): TicketCommentDto {
  if (
    !isRecord(value)
    || !isPositiveInt64(value.id)
    || !isPositiveInt64(value.commenterId)
    || typeof value.commenterName !== 'string'
    || typeof value.content !== 'string'
    || typeof value.isInternal !== 'boolean'
    || typeof value.createdAt !== 'string'
    || typeof value.createdBy !== 'string'
  ) {
    throw new Error('服务器返回的评论格式异常，请稍后重试')
  }

  return {
    id: value.id,
    commenterId: value.commenterId,
    commenterName: value.commenterName,
    content: value.content,
    isInternal: value.isInternal,
    createdAt: value.createdAt,
    createdBy: value.createdBy,
  }
}

function isNullableString(value: unknown): value is string | null {
  return value === null || typeof value === 'string'
}

function parseTicketAudit(value: unknown): TicketAuditDto {
  if (
    !isRecord(value)
    || !isPositiveInt64(value.id)
    || !isPositiveInt64(value.ticketId)
    || !isPositiveInt64(value.operatorId)
    || typeof value.ticketTitle !== 'string'
    || typeof value.operatorName !== 'string'
    || typeof value.action !== 'string'
    || !isNullableString(value.oldValue)
    || !isNullableString(value.newValue)
    || !isNullableString(value.businessNote)
    || typeof value.createdAt !== 'string'
  ) {
    throw new Error('服务器返回的审计记录格式异常，请稍后重试')
  }

  return {
    id: value.id,
    ticketId: value.ticketId,
    operatorId: value.operatorId,
    ticketTitle: value.ticketTitle,
    operatorName: value.operatorName,
    action: value.action,
    oldValue: value.oldValue,
    newValue: value.newValue,
    businessNote: value.businessNote,
    createdAt: value.createdAt,
  }
}

function parseTicket(value: unknown): TicketDto {
  if (
    !isRecord(value)
    || !isId(value.id)
    || typeof value.createdAt !== 'string'
    || !isNullableString(value.updatedAt)
    || typeof value.ticketNo !== 'string'
    || typeof value.title !== 'string'
    || typeof value.description !== 'string'
    || typeof value.status !== 'string'
    || typeof value.ticketType !== 'string'
    || typeof value.priority !== 'string'
    || !isNullableString(value.assignedAt)
    || !isNullableString(value.closedAt)
    || !isNullableString(value.creatorName)
    || !(value.assigneeId === null || isId(value.assigneeId))
    || !isNullableString(value.assigneeName)
  ) {
    throw new Error('服务器返回的工单数据格式异常，请稍后重试')
  }

  return {
    id: value.id,
    createdAt: value.createdAt,
    updatedAt: value.updatedAt,
    ticketNo: value.ticketNo,
    title: value.title,
    description: value.description,
    status: value.status,
    ticketType: value.ticketType,
    priority: value.priority,
    assignedAt: value.assignedAt,
    closedAt: value.closedAt,
    creatorName: value.creatorName,
    assigneeId: value.assigneeId,
    assigneeName: value.assigneeName,
  }
}

export async function createTicket(
  payload: CreateTicketRequest,
  accessToken: string,
): Promise<string> {
  try {
    const response = await postJson('/api/Tickets/createTicket', payload, accessToken)
    const body = getResponseData(response)
    if (
      (typeof body !== 'number' && typeof body !== 'string')
      || (typeof body === 'number' && !Number.isSafeInteger(body))
      || (typeof body === 'string' && !/^\d+$/.test(body))
    ) {
      throw new Error('创建工单成功，但服务器返回的工单编号格式异常。')
    }

    return String(body)
  } catch (error) {
    throw new Error(getRequestError(error))
  }
}

export async function getTickets(
  query: TicketListRequest,
  accessToken: string,
  signal?: AbortSignal,
): Promise<TicketListResponse> {
  try {
    const response = await postJson('/api/Tickets/list', query, accessToken, signal)
    const data = getResponseData(response)

    if (
      !isRecord(data)
      || !Array.isArray(data.items)
      || typeof data.totalItems !== 'number'
      || typeof data.pageIndex !== 'number'
      || typeof data.pageSize !== 'number'
      || typeof data.totalPages !== 'number'
    ) {
      throw new Error('服务器返回的工单列表格式异常，请稍后重试')
    }

    return {
      items: data.items.map(parseTicket),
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

export async function getTicket(id: string, accessToken: string, signal?: AbortSignal): Promise<TicketDto> {
  try {
    const response = await getJson(`/api/Tickets/${encodeURIComponent(id)}`, accessToken, signal)
    return parseTicket(getResponseData(response))
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error
    }
    throw new Error(getRequestError(error))
  }
}

export async function getTicketComments(
  ticketId: string,
  accessToken: string,
  signal?: AbortSignal,
): Promise<TicketCommentDto[]> {
  try {
    if (!/^\d+$/.test(ticketId) || BigInt(ticketId) <= 0n) {
      throw new Error('工单编号无效，无法加载评论')
    }

    const response = await getJson(`/api/TicketComments/${encodeURIComponent(ticketId)}`, accessToken, signal)
    const data = getResponseData(response)
    if (!Array.isArray(data)) {
      throw new Error('服务器返回的评论列表格式异常，请稍后重试')
    }

    return data.map(parseTicketComment)
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error
    }
    throw new Error(getRequestError(error))
  }
}

export async function getTicketAudits(
  ticketId: string,
  accessToken: string,
  signal?: AbortSignal,
): Promise<TicketAuditDto[]> {
  try {
    if (!/^\d+$/.test(ticketId) || BigInt(ticketId) <= 0n) {
      throw new Error('工单编号无效，无法加载审计记录')
    }

    const response = await getJson(`/api/Tickets/audits/${encodeURIComponent(ticketId)}`, accessToken, signal)
    const data = getResponseData(response)
    if (!Array.isArray(data)) {
      throw new Error('服务器返回的审计记录列表格式异常，请稍后重试')
    }

    return data.map(parseTicketAudit)
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error
    }
    throw new Error(getRequestError(error))
  }
}

export async function createTicketComment(
  ticketId: string,
  content: string,
  accessToken: string,
): Promise<void> {
  try {
    const parsedTicketId = Number(ticketId)
    if (!Number.isSafeInteger(parsedTicketId) || parsedTicketId <= 0) {
      throw new Error('工单编号无效，无法创建评论')
    }

    await postJson('/api/TicketComments', {
      ticketId: parsedTicketId,
      content,
      isInternal: false,
    }, accessToken)
  } catch (error) {
    throw new Error(getRequestError(error))
  }
}

export async function getAssignableUsers(
  accessToken: string,
  signal?: AbortSignal,
): Promise<AssignableUserDto[]> {
  try {
    const response = await getJson('/api/Tickets/assignable-users', accessToken, signal)
    const data = getResponseData(response)
    if (!Array.isArray(data)) {
      throw new Error('服务器返回的处理人列表格式异常，请稍后重试')
    }

    return data.map((value) => {
      if (
        !isRecord(value)
        || !isAssignableUserId(value.id)
        || typeof value.userName !== 'string'
        || !isNullableString(value.displayName)
      ) {
        throw new Error('服务器返回的处理人列表格式异常，请稍后重试')
      }

      return {
        id: value.id,
        userName: value.userName,
        displayName: value.displayName,
      }
    })
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error
    }
    throw new Error(getRequestError(error))
  }
}

export async function assignTicket(
  ticketId: string,
  assigneeId: number,
  accessToken: string,
): Promise<void> {
  try {
    const parsedTicketId = Number(ticketId)
    if (!Number.isSafeInteger(parsedTicketId) || parsedTicketId <= 0) {
      throw new Error('工单编号无效，无法指派')
    }

    await postJson('/api/Tickets/assign', { ticketId: parsedTicketId, assigneeId }, accessToken)
  } catch (error) {
    throw new Error(getRequestError(error))
  }
}

export async function updateTicketStatus(
  ticketId: string,
  newStatus: TicketStatus,
  accessToken: string,
): Promise<void> {
  try {
    const parsedTicketId = Number(ticketId)
    if (!Number.isSafeInteger(parsedTicketId) || parsedTicketId <= 0) {
      throw new Error('工单编号无效，无法更新状态')
    }

    await postJson('/api/Tickets/updateStatus', { ticketId: parsedTicketId, newStatus }, accessToken)
  } catch (error) {
    throw new Error(getRequestError(error))
  }
}

export async function closeTicket(
  ticketId: string,
  accessToken: string,
): Promise<void> {
  try {
    const parsedTicketId = Number(ticketId)
    if (!Number.isSafeInteger(parsedTicketId) || parsedTicketId <= 0) {
      throw new Error('工单编号无效，无法关闭')
    }

    await postJson('/api/Tickets/close', { ticketId: parsedTicketId }, accessToken)
  } catch (error) {
    throw new Error(getRequestError(error))
  }
}
