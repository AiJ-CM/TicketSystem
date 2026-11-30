import { createAsyncThunk, createSlice } from '@reduxjs/toolkit'

interface RegisterRequest {
  username: string
  password: string
  email: string
}

interface LoginRequest {
  username: string
  password: string
}

interface AuthUser {
  id: number
  username: string
  token: string
}

type RequestStatus = 'idle' | 'loading' | 'succeeded' | 'failed'

interface AuthState {
  user: AuthUser | null
  loginStatus: RequestStatus
  registerStatus: RequestStatus
  error: string | null
}

const initialState: AuthState = {
  user: null,
  loginStatus: 'idle',
  registerStatus: 'idle',
  error: null,
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null
}

async function postJson(url: string, payload: RegisterRequest | LoginRequest): Promise<unknown> {
  const response = await fetch(url, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  })

  const responseText = await response.text()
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

function getRequestError(error: unknown): string {
  if (error instanceof TypeError) {
    return '无法连接服务器，请稍后重试'
  }

  return error instanceof Error ? error.message : '请求失败，请稍后重试'
}

export const registerUser = createAsyncThunk<void, RegisterRequest, { rejectValue: string }>(
  'auth/register',
  async (payload, { rejectWithValue }) => {
    try {
      await postJson('/api/auth/register', payload)
    } catch (error) {
      return rejectWithValue(getRequestError(error))
    }
  },
)

export const loginUser = createAsyncThunk<AuthUser, LoginRequest, { rejectValue: string }>(
  'auth/login',
  async (payload, { rejectWithValue }) => {
    try {
      const body = await postJson('/api/auth/login', payload)
      const data = isRecord(body) && isRecord(body.data) ? body.data : null

      if (
        !data
        || typeof data.id !== 'number'
        || typeof data.username !== 'string'
        || typeof data.token !== 'string'
      ) {
        return rejectWithValue('登录响应格式异常，请稍后重试')
      }

      return {
        id: data.id,
        username: data.username,
        token: data.token,
      }
    } catch (error) {
      return rejectWithValue(getRequestError(error))
    }
  },
)

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    clearAuthError(state) {
      state.error = null
    },
    logout() {
      return initialState
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(registerUser.pending, (state) => {
        state.registerStatus = 'loading'
        state.error = null
      })
      .addCase(registerUser.fulfilled, (state) => {
        state.registerStatus = 'succeeded'
      })
      .addCase(registerUser.rejected, (state, action) => {
        state.registerStatus = 'failed'
        state.error = action.payload ?? action.error.message ?? '注册失败，请稍后重试'
      })
      .addCase(loginUser.pending, (state) => {
        state.loginStatus = 'loading'
        state.error = null
      })
      .addCase(loginUser.fulfilled, (state, action) => {
        state.loginStatus = 'succeeded'
        state.user = action.payload
      })
      .addCase(loginUser.rejected, (state, action) => {
        state.loginStatus = 'failed'
        state.error = action.payload ?? action.error.message ?? '登录失败，请稍后重试'
      })
  },
})

export const { clearAuthError, logout } = authSlice.actions
export default authSlice.reducer
