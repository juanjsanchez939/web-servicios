import { afterEach, describe, expect, it, vi } from 'vitest'
import { render, screen, within } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import HomePage from '@/pages/HomePage/HomePage'
import { POSTS } from '@/data/posts'
import { SERVICES } from '@/data/services'
import { TEAM } from '@/data/team'

vi.mock(import('@/services/apiClient'), async (importOriginal) => ({
  ...(await importOriginal()),
  USE_MOCKS: false,
}))

afterEach(() => vi.unstubAllGlobals())

function renderHome() {
  const fetchApi = vi.fn(async (url) => {
    if (url === '/api/services') return Response.json(SERVICES)
    if (url === '/api/team') return Response.json(TEAM)
    return Response.json({ items: POSTS.slice(0, 3), categories: ['Todos'] })
  })
  vi.stubGlobal('fetch', fetchApi)
  render(
    <MemoryRouter>
      <HomePage />
    </MemoryRouter>,
  )
  return fetchApi
}

describe('HomePage', () => {
  it('muestra el H1 y los CTAs principales', () => {
    renderHome()

    expect(
      screen.getByRole('heading', { level: 1, name: /Software que aguanta producción/ }),
    ).toBeInTheDocument()
    expect(screen.getAllByText(/Hablemos de tu proyecto/).length).toBeGreaterThan(0)
  })

  it('carga los cinco servicios desde la API y enlaza al detalle', async () => {
    const fetchApi = renderHome()
    const preview = within(document.getElementById('servicios'))

    for (const slug of ['frontend', 'backend', 'devops', 'ia-fullstack', 'analisis']) {
      expect(
        await preview.findByRole('link', {
          name: new RegExp(
            slug === 'frontend'
              ? 'Desarrollo Frontend'
              : slug === 'backend'
                ? 'Backend y APIs'
                : slug === 'devops'
                  ? 'DevOps y Cloud'
                  : slug === 'ia-fullstack'
                    ? 'Full-stack e IA'
                    : 'Análisis y gestión',
          ),
        }),
      ).toHaveAttribute('href', `/servicios/${slug}`)
    }
    expect(fetchApi).toHaveBeenCalledWith('/api/services', expect.any(Object))
  })

  it('muestra cinco proyectos próximamente sin cifras inventadas', () => {
    renderHome()

    expect(screen.getAllByText('Próximamente')).toHaveLength(5)
  })

  it('incluye el mapa conectado con los cinco servicios', () => {
    renderHome()

    expect(
      screen.getByRole('heading', { name: 'Cinco piezas, un solo sistema' }),
    ).toBeInTheDocument()
    expect(document.querySelectorAll('#mapa-servicios a[href^="/servicios/"]')).toHaveLength(5)
  })

  it('pide los tres últimos artículos a la API y enlaza al detalle', async () => {
    const fetchPosts = renderHome()

    expect(await screen.findByRole('link', { name: POSTS[0].title }))
      .toHaveAttribute('href', `/blog/${POSTS[0].slug}`)
    expect(fetchPosts).toHaveBeenCalledWith('/api/posts?page=1&pageSize=3', expect.any(Object))
  })

  it('carga el equipo desde la API y enlaza al perfil', async () => {
    const fetchApi = renderHome()
    const [member] = TEAM
    const preview = within(document.getElementById('equipo'))

    expect(await preview.findByRole('link', { name: member.name }))
      .toHaveAttribute('href', `/equipo/${member.slug}`)
    expect(fetchApi).toHaveBeenCalledWith('/api/team', expect.any(Object))
  })
})
