import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import AppRoutes from '@/routes/AppRoutes'

describe('ServiceDetailPage', () => {
  it('muestra el servicio y sus entregables', async () => {
    render(
      <MemoryRouter initialEntries={['/servicios/frontend']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', { level: 1, name: 'Desarrollo Frontend' }),
    ).toBeInTheDocument()
    expect(screen.getByText('Aplicación React desplegable')).toBeInTheDocument()
    expect(screen.getByText('Interfaces rápidas, accesibles y mantenibles con React y TypeScript. Construimos el frontend como un sistema, no como una suma de pantallas.')).toBeInTheDocument()
  })

  it('muestra un estado de no encontrado para un slug inválido', async () => {
    render(
      <MemoryRouter initialEntries={['/servicios/no-existe']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', { name: 'Servicio no encontrado' }),
    ).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Ver servicios' })).toHaveAttribute(
      'href',
      '/servicios',
    )
  })
})
