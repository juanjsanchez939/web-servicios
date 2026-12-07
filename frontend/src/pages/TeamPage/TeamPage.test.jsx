import { afterEach, describe, expect, it, vi } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import TeamPage from '@/pages/TeamPage/TeamPage'
import { TEAM } from '@/data/team'

vi.mock(import('@/services/apiClient'), async (importOriginal) => ({
  ...(await importOriginal()),
  USE_MOCKS: false,
}))

afterEach(() => vi.unstubAllGlobals())

describe('TeamPage', () => {
  it('muestra los perfiles del catálogo de equipo', async () => {
    const fetchTeam = vi.fn(async () => Response.json(TEAM))
    vi.stubGlobal('fetch', fetchTeam)
    render(
      <MemoryRouter>
        <TeamPage />
      </MemoryRouter>,
    )

    expect(
      screen.getByRole('heading', { level: 1, name: /Cinco especialistas, un solo equipo/ }),
    ).toBeInTheDocument()

    for (const name of [
      'Ángela Pugliese',
      'Rodrigo Rivera',
      'Lucas Fuentes',
      'Rodrigo Cañadas',
      'Juan Sanchez',
    ]) {
      expect(await screen.findByRole('link', { name })).toBeInTheDocument()
    }

    expect(screen.getByRole('link', { name: 'Ángela Pugliese' })).toHaveAttribute('href', '/equipo/angela-pugliese')
    expect(screen.getByRole('link', { name: 'Rodrigo Cañadas' })).toHaveAttribute('href', '/equipo/rodrigo-canadas')
    expect(fetchTeam).toHaveBeenCalledWith('/api/team', expect.any(Object))
  })
})
