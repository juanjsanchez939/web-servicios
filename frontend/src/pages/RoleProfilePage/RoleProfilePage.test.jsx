import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import AppRoutes from '@/routes/AppRoutes'

describe('RoleProfilePage', () => {
  it('muestra el perfil de Rodrigo Rivera', async () => {
    render(
      <MemoryRouter initialEntries={['/equipo/rodrigo-rivera']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', { level: 1, name: 'Rodrigo Rivera' }),
    ).toBeInTheDocument()
    expect(screen.getByText('Backend Engineer · .NET')).toBeInTheDocument()
    expect(screen.getByText('Contratos de API documentados')).toBeInTheDocument()
  })

  it.each([
    ['angela-publiese', 'Ángela Pugliese'],
    ['rodrigo-alamino', 'Rodrigo Cañadas'],
  ])('mantiene el enlace anterior %s y muestra el nombre corregido', async (slug, name) => {
    render(
      <MemoryRouter initialEntries={[`/equipo/${slug}`]}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(await screen.findByRole('heading', { level: 1, name })).toBeInTheDocument()
  })

  it('muestra un estado de no encontrado para un rol inválido', async () => {
    render(
      <MemoryRouter initialEntries={['/equipo/no-existe']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', { name: 'Perfil no encontrado' }),
    ).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Ver equipo' })).toHaveAttribute('href', '/equipo')
  })
})
