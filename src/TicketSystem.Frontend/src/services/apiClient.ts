export const AUTH_SESSION_EXPIRED_EVENT = 'auth:session-expired'

export function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null
}

function getHeaders(accessToken?: string, hasJsonBody = false): Record<string, string> {
  const headers: Record<string, string> = {}
  if (hasJsonBody) {
    headers['Content-Type'] = 'application/json'
  }
  if (accessToken) {
    headers.Authorization = `Bearer ${accessToken}`
  }

  return headers
}

export async function getJson(
  url: string,
  accessToken?: string,
  signal?: AbortSignal,
): Promise<unknown> {
  const response = await fetch(url, {
    headers: getHeaders(accessToken),
    signal,
  })

  return readResponse(response, accessToken)
}

export async function postJson(
  url: string,
  payload: unknown,
  accessToken?: string,
  signal?: AbortSignal,
): Promise<unknown> {
  const response = await fetch(url, {
    method: 'POST',
    headers: getHeaders(accessToken, true),
    body: JSON.stringify(payload),
    signal,
  })

  return readResponse(response, accessToken)
}

export async function putJson(
  url: string,
  payload: unknown,
  accessToken?: string,
  signal?: AbortSignal,
): Promise<unknown> {
  const response = await fetch(url, {
    method: 'PUT',
    headers: getHeaders(accessToken, true),
    body: JSON.stringify(payload),
    signal,
  })

  return readResponse(response, accessToken)
}

async function readResponse(response: Response, accessToken?: string): Promise<unknown> {
  const responseText = await response.text()
  if (response.status === 401 && accessToken && typeof window !== 'undefined') {
    window.dispatchEvent(new Event(AUTH_SESSION_EXPIRED_EVENT))
  }

  let body: unknown = null

  if (responseText) {
    try {
      body = JSON.parse(responseText) as unknown
    } catch {
      throw new Error('服务器返回了无法识别的响应')
    }
  }

  if (!response.ok) {
    const message = isRecord(body) && typeof body.message === 'string'
      ? body.message
      : `请求失败（HTTP ${response.status}）`
    throw new Error(message)
  }

  return body
}

export function getRequestError(error: unknown): string {
  if (error instanceof TypeError) {
    return '无法连接服务器，请稍后重试'
  }

  return error instanceof Error ? error.message : '请求失败，请稍后重试'
}
