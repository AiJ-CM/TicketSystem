import { useState } from 'react'
import { useAppDispatch, useAppSelector } from '../shared/hooks/useAppStore'
import { AuthPage } from '../features/auth/components/AuthPage'
import { CreateTicketPage } from '../features/tickets/components/CreateTicketPage'
import { TicketDetailPage } from '../features/tickets/components/TicketDetailPage'
import { TicketListPage } from '../features/tickets/components/TicketListPage'
import { logout } from '../features/auth/authSlice'

type AppPage = 'home' | 'list' | 'create' | 'detail'

export function AppRouter() {
  const dispatch = useAppDispatch()
  const user = useAppSelector((state) => state.auth.user)
  const canCreateTicket = user?.permissions.includes('ticket:create') ?? false
  const canReadTickets = user?.permissions.includes('ticket:read') ?? false
  const canAssignTicket = user?.permissions.includes('ticket:assign') ?? false
  const [page, setPage] = useState<AppPage>('home')
  const [createBackPage, setCreateBackPage] = useState<'home' | 'list'>('home')
  const [selectedTicketId, setSelectedTicketId] = useState<string | null>(null)

  function signOut() {
    setPage('home')
    setSelectedTicketId(null)
    dispatch(logout())
  }

  function openCreateTicket(backPage: 'home' | 'list') {
    if (!canCreateTicket || (backPage === 'list' && !canReadTickets)) {
      return
    }

    setCreateBackPage(backPage)
    setPage('create')
  }

  if (!user || page === 'home') {
    return (
      <AuthPage
        onCreateTicket={() => openCreateTicket('home')}
        onLogout={signOut}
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
        onBack={() => setPage('list')}
        onHome={() => setPage('home')}
        onLogout={signOut}
        ticketId={selectedTicketId}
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
      onViewTickets={() => {
        if (canReadTickets) {
          setPage('list')
        }
      }}
    />
  )
}
