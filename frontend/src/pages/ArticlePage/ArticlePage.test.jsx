import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import AppRoutes from '@/routes/AppRoutes'

describe('ArticlePage', () => {
  it('muestra el artículo con autor y cuerpo', async () => {
    render(
      <MemoryRouter initialEntries={['/blog/react-que-va-a-crecer']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', {
        level: 1,
        name: 'Cómo estructuramos una app React que va a crecer',
      }),
    ).toBeInTheDocument()
    expect(screen.getByText('Lucas Fuentes')).toBeInTheDocument()
    expect(
      screen.getByRole('heading', { level: 2, name: 'Separar datos, vista y navegación' }),
    ).toBeInTheDocument()
  })

  it('muestra un estado de no encontrado para un slug inválido', async () => {
    render(
      <MemoryRouter initialEntries={['/blog/no-existe']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', { name: 'Artículo no encontrado' }),
    ).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Ver blog' })).toHaveAttribute('href', '/blog')
  })
})
