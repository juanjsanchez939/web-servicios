import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import AppRoutes from '@/routes/AppRoutes'

describe('páginas legales', () => {
  it('renderiza la política de privacidad con su índice', async () => {
    render(
      <MemoryRouter initialEntries={['/privacidad']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', { level: 1, name: 'Política de privacidad' }),
    ).toBeInTheDocument()
    expect(screen.getByRole('navigation', { name: 'Migas de pan' })).toBeInTheDocument()
    expect(screen.getByRole('heading', { level: 2, name: '1. Responsable del tratamiento' })).toBeInTheDocument()
  })

  it('renderiza los términos de uso', async () => {
    render(
      <MemoryRouter initialEntries={['/terminos']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', { level: 1, name: 'Términos de uso' }),
    ).toBeInTheDocument()
    expect(screen.getByRole('heading', { level: 2, name: '2. Propiedad intelectual' })).toBeInTheDocument()
  })
})
