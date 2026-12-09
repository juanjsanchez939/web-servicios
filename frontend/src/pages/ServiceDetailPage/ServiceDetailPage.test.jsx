import { afterEach, describe, expect, it, vi } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import AppRoutes from '@/routes/AppRoutes'
import { SERVICES } from '@/data/services'

vi.mock(import('@/services/apiClient'), async (importOriginal) => ({
  ...(await importOriginal()),
  USE_MOCKS: false,
}))

afterEach(() => vi.unstubAllGlobals())

describe('ServiceDetailPage', () => {
  it('muestra el servicio y sus entregables', async () => {
    const fetchDetail = vi.fn(async () => Response.json(SERVICES[0]))
    vi.stubGlobal('fetch', fetchDetail)
    render(
      <MemoryRouter initialEntries={['/servicios/frontend']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(
      await screen.findByRole('heading', { level: 1, name: 'Desarrollo Frontend' }),
    ).toBeInTheDocument()
    expect(screen.getByText('Aplicación React desplegable')).toBeInTheDocument()
    expect(fetchDetail).toHaveBeenCalledWith('/api/services/frontend', expect.any(Object))
    expect(screen.getByText('Interfaces rápidas, accesibles y mantenibles con React y TypeScript. El frontend como sistema, no como suma de pantallas.')).toBeInTheDocument()
  })

  it('muestra un estado de no encontrado para un slug inválido', async () => {
    vi.stubGlobal('fetch', vi.fn(async () => Response.json({}, { status: 404 })))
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

  it('distingue un fallo del servidor de un servicio inexistente', async () => {
    vi.stubGlobal('fetch', vi.fn(async () => Response.json({}, { status: 503 })))
    render(
      <MemoryRouter initialEntries={['/servicios/frontend']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(await screen.findByText('No pudimos cargar el servicio. Intenta de nuevo más tarde.'))
      .toBeInTheDocument()
    expect(screen.queryByRole('heading', { name: 'Servicio no encontrado' })).not.toBeInTheDocument()
  })
})
