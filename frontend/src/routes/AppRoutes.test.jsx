import { describe, expect, it } from 'vitest'
import { fireEvent, render, screen } from '@testing-library/react'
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
      await screen.findByRole(
        'heading',
        { level: 1, name: /Software que aguanta producción/ },
        { timeout: 5000 },
      ),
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

  it('abre el menú móvil y lo cierra con Escape', async () => {
    const { container } = render(
      <MemoryRouter initialEntries={['/']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    await screen.findByRole('heading', { level: 1 })
    fireEvent.click(container.querySelector('[aria-label="Abrir menú"]'))

    expect(screen.getByRole('dialog', { name: 'Menú de navegación' })).toBeInTheDocument()

    fireEvent.keyDown(document, { key: 'Escape' })

    expect(screen.queryByRole('dialog')).not.toBeInTheDocument()
  })
})
