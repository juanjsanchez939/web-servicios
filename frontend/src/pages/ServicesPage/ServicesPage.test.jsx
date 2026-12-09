import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import ServicesPage from '@/pages/ServicesPage/ServicesPage'
import { SERVICES, SERVICE_FAQ } from '@/data/services'

vi.mock(import('@/services/apiClient'), async (importOriginal) => ({
  ...(await importOriginal()),
  USE_MOCKS: false,
}))

beforeEach(() => vi.stubGlobal('fetch', vi.fn(async (url) =>
  Response.json(url === '/api/services/faq' ? SERVICE_FAQ : SERVICES),
)))
afterEach(() => vi.unstubAllGlobals())

describe('ServicesPage', () => {
  it('lista los cinco servicios de la API con enlace al detalle', async () => {
    render(
      <MemoryRouter>
        <ServicesPage />
      </MemoryRouter>,
    )

    expect(
      screen.getByRole('heading', { level: 1, name: /Ingeniería de producto/ }),
    ).toBeInTheDocument()

    for (const { slug, title } of SERVICES) {
      expect(await screen.findByRole('link', { name: title })).toHaveAttribute('href', `/servicios/${slug}`)
    }
    expect(fetch).toHaveBeenCalledWith('/api/services', expect.any(Object))
  })

  it.each([
    [[], 200, 'Todavía no hay servicios disponibles.'],
    [{}, 503, 'No pudimos cargar los servicios.'],
  ])('informa cuando el listado está vacío o la API falla (%j, %i)', async (body, status, message) => {
    vi.stubGlobal('fetch', vi.fn(async () => Response.json(body, { status })))
    render(
      <MemoryRouter>
        <ServicesPage />
      </MemoryRouter>,
    )

    expect(await screen.findByText(message)).toHaveAttribute('role', 'status')
  })

  it('muestra las cuatro preguntas frecuentes desde la API', async () => {
    render(
      <MemoryRouter>
        <ServicesPage />
      </MemoryRouter>,
    )

    expect(await screen.findByText(/¿Trabajas con proyectos ya empezados\?/)).toBeInTheDocument()
    expect(screen.getByText(/¿Cómo fijas el precio\?/)).toBeInTheDocument()
    expect(screen.getByText(/¿Quién es mi interlocutor\?/)).toBeInTheDocument()
    expect(screen.getByText(/¿Qué pasa después del lanzamiento\?/)).toBeInTheDocument()
    expect(fetch).toHaveBeenCalledWith('/api/services/faq', expect.any(Object))
  })
})
