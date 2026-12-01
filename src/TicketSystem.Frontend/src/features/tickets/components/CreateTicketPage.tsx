import { useState, type FormEvent } from 'react'
import { APP_NAME } from '../../../shared/constants/app'
import { BrandMark } from '../../../shared/components/BrandMark'
import { createTicket } from '../api'
import { TicketPriority, TicketType } from '../types'

interface CreateTicketPageProps {
  accessToken: string
  onBack: () => void
  onLogout: () => void
}

const ticketTypes = [
  { value: TicketType.Bug, label: '故障报错', description: '系统崩溃、功能不可用或出现错误' },
  { value: TicketType.FeatureRequest, label: '功能需求', description: '希望增加或改进某项功能' },
  { value: TicketType.Question, label: '业务咨询', description: '使用问题或业务流程咨询' },
  { value: TicketType.AccountData, label: '账户或数据', description: '账户访问或数据异常' },
  { value: TicketType.Other, label: '其他', description: '以上类型无法涵盖的问题' },
]

const priorities = [
  { value: TicketPriority.Low, label: '低', description: '一般问题，可稍后处理' },
  { value: TicketPriority.Medium, label: '普通', description: '需要在正常工作时间处理' },
  { value: TicketPriority.High, label: '高', description: '影响工作，建议尽快处理' },
  { value: TicketPriority.Urgent, label: '紧急', description: '业务中断或需要立即响应' },
]

export function CreateTicketPage({ accessToken, onBack, onLogout }: CreateTicketPageProps) {
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [ticketType, setTicketType] = useState(TicketType.Bug)
  const [priority, setPriority] = useState(TicketPriority.Medium)
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [ticketId, setTicketId] = useState<string | null>(null)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setIsSubmitting(true)

    try {
      const id = await createTicket({
        title: title.trim(),
        description: description.trim(),
        ticketType,
        priority,
      }, accessToken)
      setTicketId(id)
    } catch (requestError) {
      setError(requestError instanceof Error ? requestError.message : '创建工单失败，请稍后重试')
    } finally {
      setIsSubmitting(false)
    }
  }

  function resetForm() {
    setTitle('')
    setDescription('')
    setTicketType(TicketType.Bug)
    setPriority(TicketPriority.Medium)
    setTicketId(null)
    setError(null)
  }

  return (
    <main className="ticket-page">
      <header className="ticket-topbar">
        <a className="ticket-brand" href="/" onClick={(event) => { event.preventDefault(); onBack() }}>
          <BrandMark />
          <span>{APP_NAME}</span>
        </a>
        <div className="ticket-topbar-actions">
          <button className="ticket-link-button" onClick={onBack} type="button">返回工作台</button>
          <button className="ticket-link-button" onClick={onLogout} type="button">退出登录</button>
        </div>
      </header>

      <section className="ticket-content">
        <button className="ticket-back-button" onClick={onBack} type="button">
          <span aria-hidden="true">←</span> 返回工作台
        </button>

        {ticketId ? (
          <div className="ticket-success" role="status">
            <span className="success-icon" aria-hidden="true">✓</span>
            <span className="form-eyebrow">提交成功</span>
            <h1>工单已创建</h1>
            <p>我们已收到你的问题，团队将尽快跟进处理。</p>
            <div className="ticket-id-card">
              <span>工单编号</span>
              <strong>#{ticketId}</strong>
            </div>
            <div className="ticket-success-actions">
              <button className="primary-button" onClick={resetForm} type="button">继续创建工单</button>
              <button className="secondary-button" onClick={onBack} type="button">返回工作台</button>
            </div>
          </div>
        ) : (
          <>
            <div className="ticket-heading">
              <span className="form-eyebrow">工单中心</span>
              <h1>创建新工单</h1>
              <p>请描述你遇到的问题，我们会尽快安排团队跟进。</p>
            </div>

            <form className="ticket-form" onSubmit={(event) => void handleSubmit(event)}>
              <label className="field">
                <span>工单标题 <span className="required-mark">*</span></span>
                <input
                  autoFocus
                  maxLength={200}
                  onChange={(event) => setTitle(event.target.value)}
                  placeholder="简要概括你需要处理的问题"
                  required
                  value={title}
                />
                <small className="character-count">{title.length}/200</small>
              </label>

              <fieldset className="ticket-fieldset">
                <legend>问题类型 <span className="required-mark">*</span></legend>
                <div className="ticket-option-grid">
                  {ticketTypes.map((option) => (
                    <label className={`ticket-option${ticketType === option.value ? ' selected' : ''}`} key={option.value}>
                      <input
                        checked={ticketType === option.value}
                        name="ticketType"
                        onChange={() => setTicketType(option.value)}
                        type="radio"
                        value={option.value}
                      />
                      <span className="ticket-option-title">{option.label}</span>
                      <span className="ticket-option-description">{option.description}</span>
                    </label>
                  ))}
                </div>
              </fieldset>

              <fieldset className="ticket-fieldset">
                <legend>优先级</legend>
                <div className="priority-options">
                  {priorities.map((option) => (
                    <label className={`priority-option${priority === option.value ? ' selected' : ''}`} key={option.value}>
                      <input
                        checked={priority === option.value}
                        name="priority"
                        onChange={() => setPriority(option.value)}
                        type="radio"
                        value={option.value}
                      />
                      <span className={`priority-dot priority-${option.value}`} aria-hidden="true" />
                      <span>{option.label}</span>
                    </label>
                  ))}
                </div>
                <small className="priority-description">
                  {priorities.find((option) => option.value === priority)?.description}
                </small>
              </fieldset>

              <label className="field">
                <span>问题描述 <span className="required-mark">*</span></span>
                <textarea
                  maxLength={2000}
                  onChange={(event) => setDescription(event.target.value)}
                  placeholder="请补充问题背景、复现步骤及期望结果..."
                  required
                  rows={6}
                  value={description}
                />
                <small className="character-count">{description.length}/2000</small>
              </label>

              {error && <p className="form-message error-message ticket-error" role="alert">{error}</p>}

              <div className="ticket-form-actions">
                <button className="secondary-button" onClick={onBack} type="button">取消</button>
                <button className="primary-button" disabled={isSubmitting} type="submit">
                  {isSubmitting
                    ? <><span className="spinner" aria-hidden="true" />正在提交</>
                    : <>提交工单 <span aria-hidden="true">→</span></>}
                </button>
              </div>
            </form>
          </>
        )}
      </section>
      <footer className="page-footer">TicketSystem <span>·</span> 让协作更简单</footer>
    </main>
  )
}
