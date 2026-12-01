import { createAsyncThunk, createSlice } from '@reduxjs/toolkit'
import { login, register } from './api'
import type { AuthState, AuthUser, LoginRequest, RegisterRequest } from './types'
import { getRequestError } from '../../services/apiClient'

export const initialAuthState: AuthState = {
  user: null,
  loginStatus: 'idle',
  registerStatus: 'idle',
  error: null,
}

export const registerUser = createAsyncThunk<void, RegisterRequest, { rejectValue: string }>(
  'auth/register',
  async (payload, { rejectWithValue }) => {
    try {
      await register(payload)
    } catch (error) {
      return rejectWithValue(getRequestError(error))
    }
  },
)

export const loginUser = createAsyncThunk<AuthUser, LoginRequest, { rejectValue: string }>(
  'auth/login',
  async (payload, { rejectWithValue }) => {
    try {
      return await login(payload)
    } catch (error) {
      return rejectWithValue(getRequestError(error))
    }
  },
)

const authSlice = createSlice({
  name: 'auth',
  initialState: initialAuthState,
  reducers: {
    clearAuthError(state) {
      state.error = null
    },
    logout() {
      return initialAuthState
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
