import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import TeamPage from '@/pages/TeamPage/TeamPage'

describe('TeamPage', () => {
  it('muestra los cinco perfiles reales del equipo', () => {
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
      expect(screen.getByRole('link', { name })).toBeInTheDocument()
    }

    expect(screen.getByRole('link', { name: 'Ángela Pugliese' })).toHaveAttribute('href', '/equipo/angela-pugliese')
    expect(screen.getByRole('link', { name: 'Rodrigo Cañadas' })).toHaveAttribute('href', '/equipo/rodrigo-canadas')
  })
})
