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
  const [page, setPage] = useState<AppPage>('home')
  const [createBackPage, setCreateBackPage] = useState<'home' | 'list'>('home')
  const [selectedTicketId, setSelectedTicketId] = useState<string | null>(null)

  function signOut() {
    setPage('home')
    setSelectedTicketId(null)
    dispatch(logout())
  }

  function openCreateTicket(backPage: 'home' | 'list') {
    setCreateBackPage(backPage)
    setPage('create')
  }

  if (!user || page === 'home') {
    return (
      <AuthPage
        onCreateTicket={() => openCreateTicket('home')}
        onLogout={signOut}
        onViewTickets={() => setPage('list')}
      />
    )
  }

  if (page === 'create') {
    return (
      <CreateTicketPage
        accessToken={user.token}
        onBack={() => setPage(createBackPage)}
        onLogout={signOut}
      />
    )
  }

  if (page === 'detail' && selectedTicketId) {
    return (
      <TicketDetailPage
        accessToken={user.token}
        onBack={() => setPage('list')}
        onHome={() => setPage('home')}
        onLogout={signOut}
        ticketId={selectedTicketId}
      />
    )
  }

  return (
    <TicketListPage
      accessToken={user.token}
      creatorId={user.id}
      onCreateTicket={() => openCreateTicket('list')}
      onHome={() => setPage('home')}
      onLogout={signOut}
      onSelectTicket={(id) => {
        setSelectedTicketId(id)
        setPage('detail')
      }}
    />
  )
}
