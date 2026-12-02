import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import AppRoutes from '@/routes/AppRoutes'

describe('rutas', () => {
  it('muestra la navegación principal en la home', async () => {
    render(
      <MemoryRouter initialEntries={['/']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', { level: 1, name: /Software a medida/ }),
    ).toBeInTheDocument()

    for (const label of ['Inicio', 'Servicios', 'Proyectos', 'Equipo', 'Blog']) {
      expect(screen.getAllByRole('link', { name: label }).length).toBeGreaterThan(0)
    }
  })

  it('muestra la 404 en una ruta desconocida', async () => {
    render(
      <MemoryRouter initialEntries={['/ruta-inexistente']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(await screen.findByRole('heading', { name: /Esta página no existe/ })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: /Volver al inicio/ })).toHaveAttribute('href', '/')
  })
})
