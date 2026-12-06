import { useCallback, useLayoutEffect, useState } from 'react'
import { useAppDispatch, useAppSelector } from '../shared/hooks/useAppStore'
import { AUTH_SESSION_EXPIRED_EVENT } from '../services/apiClient'
import { AuthPage } from '../features/auth/components/AuthPage'
import { CreateTicketPage } from '../features/tickets/components/CreateTicketPage'
import { TicketDetailPage } from '../features/tickets/components/TicketDetailPage'
import { TicketListPage } from '../features/tickets/components/TicketListPage'
import { UserDetailPage } from '../features/users/components/UserDetailPage'
import { UserListPage } from '../features/users/components/UserListPage'
import { logout } from '../features/auth/authSlice'

type AppPage = 'home' | 'list' | 'create' | 'detail' | 'users' | 'user-detail'

export function AppRouter() {
  const dispatch = useAppDispatch()
  const user = useAppSelector((state) => state.auth.user)
  const canCreateTicket = user?.permissions.includes('ticket:create') ?? false
  const canReadTickets = user?.permissions.includes('ticket:read') ?? false
  const canReadUsers = user?.permissions.includes('user:read') ?? false
  const canCreateUsers = user?.permissions.includes('user:create') ?? false
  const canUpdateUsers = user?.permissions.includes('user:update') ?? false
  const canAssignTicket = user?.permissions.includes('ticket:assign') ?? false
  const canUpdateTicket = user?.permissions.includes('ticket:update') ?? false
  const canViewTicketAudit = user?.permissions.includes('ticket:audit') ?? false
  const canCreateComment = user?.permissions.includes('comment:create') ?? false
  const canReadComments = user?.permissions.includes('comment:read') ?? false
  const [page, setPage] = useState<AppPage>('home')
  const [createBackPage, setCreateBackPage] = useState<'home' | 'list'>('home')
  const [selectedTicketId, setSelectedTicketId] = useState<string | null>(null)
  const [selectedUserId, setSelectedUserId] = useState<string | null>(null)

  const signOut = useCallback(() => {
    setPage('home')
    setSelectedTicketId(null)
    setSelectedUserId(null)
    dispatch(logout())
  }, [dispatch])

  useLayoutEffect(() => {
    window.addEventListener(AUTH_SESSION_EXPIRED_EVENT, signOut)
    return () => window.removeEventListener(AUTH_SESSION_EXPIRED_EVENT, signOut)
  }, [signOut])

  function openCreateTicket(backPage: 'home' | 'list') {
    if (!canCreateTicket || (backPage === 'list' && !canReadTickets)) {
      return
    }

    setCreateBackPage(backPage)
    setPage('create')
  }

  function viewUsers() {
    if (canReadUsers || canCreateUsers) {
      setPage('users')
    }
  }

  if (!user || page === 'home') {
    return (
      <AuthPage
        onCreateTicket={() => openCreateTicket('home')}
        onLogout={signOut}
        onViewUsers={viewUsers}
        onViewTickets={() => {
          if (canReadTickets) {
            setPage('list')
          }
        }}
      />
    )
  }

  if (page === 'create' && canCreateTicket) {
    return (
      <CreateTicketPage
        accessToken={user.token}
        onBack={() => setPage(createBackPage)}
        onLogout={signOut}
      />
    )
  }

  if (page === 'detail' && selectedTicketId && canReadTickets) {
    return (
      <TicketDetailPage
        accessToken={user.token}
        canAssignTicket={canAssignTicket}
        canCreateComment={canCreateComment}
        canReadComments={canReadComments}
        canUpdateTicket={canUpdateTicket}
        canViewAudit={canViewTicketAudit}
        currentUserId={user.id}
        onBack={() => setPage('list')}
        onHome={() => setPage('home')}
        onLogout={signOut}
        ticketId={selectedTicketId}
      />
    )
  }

  if (page === 'user-detail' && selectedUserId && canReadUsers) {
    return (
      <UserDetailPage
        accessToken={user.token}
        canUpdateUser={canUpdateUsers}
        onBack={() => setPage('users')}
        onHome={() => setPage('home')}
        onLogout={signOut}
        userId={selectedUserId}
      />
    )
  }

  if (page === 'users' && (canReadUsers || canCreateUsers)) {
    return (
      <UserListPage
        accessToken={user.token}
        canCreateUsers={canCreateUsers}
        canReadUsers={canReadUsers}
        onHome={() => setPage('home')}
        onLogout={signOut}
        onSelectUser={(id) => {
          if (!canReadUsers) {
            return
          }
          setSelectedUserId(id)
          setPage('user-detail')
        }}
      />
    )
  }

  if (page === 'list' && canReadTickets) {
    return (
      <TicketListPage
        accessToken={user.token}
        canAssignTicket={canAssignTicket}
        canCreateTicket={canCreateTicket}
        onCreateTicket={() => openCreateTicket('list')}
        onHome={() => setPage('home')}
        onLogout={signOut}
        onSelectTicket={(id) => {
          if (!canReadTickets) {
            return
          }
          setSelectedTicketId(id)
          setPage('detail')
        }}
      />
    )
  }

  return (
    <AuthPage
      onCreateTicket={() => openCreateTicket('home')}
      onLogout={signOut}
      onViewUsers={viewUsers}
      onViewTickets={() => {
        if (canReadTickets) {
          setPage('list')
        }
      }}
    />
  )
}
