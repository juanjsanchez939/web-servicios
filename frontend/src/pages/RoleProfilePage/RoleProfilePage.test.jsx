import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import AppRoutes from '@/routes/AppRoutes'
import { getMemberBySlug } from '@/data/team'

vi.mock(import('@/services/apiClient'), async (importOriginal) => ({
  ...(await importOriginal()),
  USE_MOCKS: false,
}))

beforeEach(() => vi.stubGlobal('fetch', vi.fn(async (url) => {
  const member = getMemberBySlug(url.split('/').at(-1))
  return member ? Response.json(member) : Response.json({}, { status: 404 })
})))
afterEach(() => vi.unstubAllGlobals())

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
    expect(fetch).toHaveBeenCalledWith('/api/team/rodrigo-rivera', expect.any(Object))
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
    expect(fetch).toHaveBeenCalledWith(`/api/team/${slug}`, expect.any(Object))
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
