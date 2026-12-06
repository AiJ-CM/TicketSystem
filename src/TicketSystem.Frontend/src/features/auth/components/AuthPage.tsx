import { useState, type FormEvent } from 'react'
import { useAppDispatch, useAppSelector } from '../../../shared/hooks/useAppStore'
import { BrandMark } from '../../../shared/components/BrandMark'
import { APP_NAME } from '../../../shared/constants/app'
import { cn } from '../../../shared/utils/cn'
import { clearAuthError, loginUser, registerUser } from '../authSlice'

type FormMode = 'login' | 'register'

interface AuthPageProps {
  onCreateTicket: () => void
  onViewTickets: () => void
  onViewUsers: () => void
  onLogout: () => void
}

export function AuthPage({ onCreateTicket, onViewTickets, onViewUsers, onLogout }: AuthPageProps) {
  const dispatch = useAppDispatch()
  const { user, loginStatus, registerStatus, error } = useAppSelector((state) => state.auth)
  const canCreateTicket = user?.permissions.includes('ticket:create') ?? false
  const canReadTickets = user?.permissions.includes('ticket:read') ?? false
  const canReadUsers = user?.permissions.includes('user:read') ?? false
  const canCreateUsers = user?.permissions.includes('user:create') ?? false
  const [mode, setMode] = useState<FormMode>('login')
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [email, setEmail] = useState('')
  const [showPassword, setShowPassword] = useState(false)
  const [notice, setNotice] = useState<string | null>(null)

  const isBusy = loginStatus === 'loading' || registerStatus === 'loading'

  function changeMode(nextMode: FormMode) {
    setMode(nextMode)
    setNotice(null)
    dispatch(clearAuthError())
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setNotice(null)

    if (mode === 'register') {
      const result = await dispatch(registerUser({
        username: username.trim(),
        password,
        email: email.trim(),
      }))

      if (registerUser.fulfilled.match(result)) {
        setMode('login')
        setPassword('')
        setNotice('注册成功，请使用新账号登录。')
      }

      return
    }

    await dispatch(loginUser({ username: username.trim(), password }))
  }

  return (
    <main className="auth-page">
      <div className="auth-shell">
        <aside className="brand-panel">
          <a className="brand" href="/" aria-label={`${APP_NAME} 首页`}>
            <BrandMark />
            <span>{APP_NAME}</span>
          </a>

          <div className="brand-copy">
            <span className="brand-kicker">工单协作平台</span>
            <h1>让每一件事，<br />都有清晰的回应。</h1>
            <p>从提交到解决，让团队协作有序推进，让每个问题都得到妥善处理。</p>
          </div>

          <div className="brand-highlights">
            <div className="highlight-item">
              <span className="highlight-icon" aria-hidden="true">01</span>
              <span><strong>进度清晰</strong><small>随时掌握工单处理状态</small></span>
            </div>
            <div className="highlight-item">
              <span className="highlight-icon" aria-hidden="true">02</span>
              <span><strong>协同有序</strong><small>让团队沟通与处理更顺畅</small></span>
            </div>
          </div>

          <div className="brand-footer">TICKETSYSTEM <span>·</span> WORK TOGETHER</div>
          <span className="brand-orbit brand-orbit-one" aria-hidden="true" />
          <span className="brand-orbit brand-orbit-two" aria-hidden="true" />
        </aside>

        <section className="form-panel" aria-label="账号登录与注册">
          <div className="mobile-brand">
            <BrandMark />
            <span>TicketSystem</span>
          </div>

          {user ? (
            <div className="signed-in" role="status">
              <span className="success-icon" aria-hidden="true">✓</span>
              <span className="form-eyebrow">登录成功</span>
              <h2>欢迎回来，{user.username}</h2>
              <p>你的账号已登录，可以开始使用工单系统。</p>
              {canCreateTicket && (
                <button className="primary-button" type="button" onClick={onCreateTicket}>
                  创建工单 <span aria-hidden="true">→</span>
                </button>
              )}
              {canReadTickets && (
                <button className="secondary-button" type="button" onClick={onViewTickets}>
                  查看工单
                </button>
              )}
              {(canReadUsers || canCreateUsers) && (
                <button className="secondary-button" type="button" onClick={onViewUsers}>
                  用户管理
                </button>
              )}
              {!canCreateTicket && !canReadTickets && !canReadUsers && !canCreateUsers && (
                <p>当前账号没有可用功能的权限。</p>
              )}
              <button className="secondary-button" type="button" onClick={onLogout}>
                退出登录
              </button>
            </div>
          ) : (
            <>
              <div className="form-heading">
                <span className="form-eyebrow">{mode === 'login' ? '欢迎回来' : '加入我们'}</span>
                <h2>{mode === 'login' ? '登录你的账号' : '创建一个账号'}</h2>
                <p>{mode === 'login' ? '输入账号信息，继续使用 TicketSystem。' : '填写以下信息，开启高效协作。'}</p>
              </div>

              <div className="mode-switch" aria-label="选择登录或注册">
                <button
                  type="button"
                  aria-pressed={mode === 'login'}
                  className={cn('mode-button', mode === 'login' && 'active')}
                  onClick={() => changeMode('login')}
                  disabled={isBusy}
                >
                  登录
                </button>
                <button
                  type="button"
                  aria-pressed={mode === 'register'}
                  className={cn('mode-button', mode === 'register' && 'active')}
                  onClick={() => changeMode('register')}
                  disabled={isBusy}
                >
                  注册
                </button>
              </div>

              <form className="auth-form" onSubmit={(event) => void handleSubmit(event)}>
                <label className="field">
                  <span>用户名</span>
                  <input
                    autoComplete="username"
                    id="auth-username"
                    maxLength={50}
                    minLength={mode === 'register' ? 3 : undefined}
                    name="username"
                    onChange={(event) => setUsername(event.target.value)}
                    pattern={mode === 'register' ? '[A-Za-z0-9_]+' : undefined}
                    placeholder="请输入用户名"
                    required
                    value={username}
                  />
                  {mode === 'register' && <small>3–50 位字母、数字或下划线</small>}
                </label>

                {mode === 'register' && (
                  <label className="field">
                    <span>邮箱</span>
                    <input
                      autoComplete="email"
                      id="auth-email"
                      maxLength={100}
                      name="email"
                      onChange={(event) => setEmail(event.target.value)}
                      placeholder="name@example.com"
                      required
                      type="email"
                      value={email}
                    />
                  </label>
                )}

                <label className="field">
                  <span>密码</span>
                  <span className="password-input">
                    <input
                      autoComplete={mode === 'login' ? 'current-password' : 'new-password'}
                      id="auth-password"
                      maxLength={100}
                      minLength={mode === 'register' ? 8 : 6}
                      name="password"
                      onChange={(event) => setPassword(event.target.value)}
                      pattern={mode === 'register' ? '(?=.*[A-Za-z])(?=.*[0-9]).*' : undefined}
                      placeholder={mode === 'register' ? '至少 8 位，包含字母和数字' : '请输入密码'}
                      required
                      type={showPassword ? 'text' : 'password'}
                      value={password}
                    />
                    <button
                      aria-label={showPassword ? '隐藏密码' : '显示密码'}
                      className="password-toggle"
                      onClick={() => setShowPassword((visible) => !visible)}
                      type="button"
                    >
                      {showPassword ? (
                        <svg viewBox="0 0 24 24" fill="none" aria-hidden="true">
                          <path d="m3 3 18 18M10.6 10.6a2 2 0 0 0 2.8 2.8" />
                          <path d="M9.9 5.2A10.7 10.7 0 0 1 12 5c5 0 8.5 5 8.5 7a8.8 8.8 0 0 1-2.2 3.5M6.2 6.2C4.5 7.5 3.5 9.5 3.5 12c0 2 3.5 7 8.5 7 1.2 0 2.3-.3 3.3-.8" />
                        </svg>
                      ) : (
                        <svg viewBox="0 0 24 24" fill="none" aria-hidden="true">
                          <path d="M3.5 12s3.5-7 8.5-7 8.5 7 8.5 7-3.5 7-8.5 7-8.5-7-8.5-7Z" />
                          <circle cx="12" cy="12" r="2.5" />
                        </svg>
                      )}
                    </button>
                  </span>
                  {mode === 'register' && <small>8–100 位，必须同时包含字母和数字</small>}
                </label>

                {error && <p className="form-message error-message" role="alert">{error}</p>}
                {notice && <p className="form-message success-message" role="status">{notice}</p>}

                <button className="primary-button" disabled={isBusy} type="submit">
                  {isBusy ? (
                    <><span className="spinner" aria-hidden="true" />正在提交</>
                  ) : mode === 'login' ? '登录' : '创建账号'}
                  {!isBusy && <span aria-hidden="true">→</span>}
                </button>
              </form>

              <p className="form-footnote">
                {mode === 'login' ? '还没有账号？' : '已经有账号？'}
                <button
                  className="text-button"
                  disabled={isBusy}
                  onClick={() => changeMode(mode === 'login' ? 'register' : 'login')}
                  type="button"
                >
                  {mode === 'login' ? '立即注册' : '返回登录'}
                </button>
              </p>
            </>
          )}
        </section>
      </div>
      <footer className="page-footer">TicketSystem <span>·</span> 让协作更简单</footer>
    </main>
  )
}

