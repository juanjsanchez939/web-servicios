import { afterEach, describe, expect, it, vi } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import AppRoutes from '@/routes/AppRoutes'
import { POSTS } from '@/data/posts'
import { getMemberBySlug } from '@/data/team'

vi.mock(import('@/services/apiClient'), async (importOriginal) => ({
  ...(await importOriginal()),
  USE_MOCKS: false,
}))

afterEach(() => vi.unstubAllGlobals())

describe('ArticlePage', () => {
  it('muestra autor, cuerpo y relacionados de la API', async () => {
    const author = { ...getMemberBySlug(POSTS[0].author), name: 'Autor de prueba' }
    const fetchPost = vi.fn(async (url) => url === `/api/team/${author.slug}`
      ? Response.json(author)
      : Response.json({ ...POSTS[0], related: [POSTS[1]] }),
    )
    vi.stubGlobal('fetch', fetchPost)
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
    expect(await screen.findByText('Autor de prueba')).toBeInTheDocument()
    expect(
      screen.getByRole('heading', { level: 2, name: 'Separar datos, vista y navegación' }),
    ).toBeInTheDocument()
    expect(screen.getByRole('link', { name: POSTS[1].title })).toHaveAttribute('href', `/blog/${POSTS[1].slug}`)
    expect(fetchPost).toHaveBeenCalledWith('/api/posts/react-que-va-a-crecer', expect.any(Object))
    expect(fetchPost).toHaveBeenCalledWith(`/api/team/${author.slug}`, expect.any(Object))
  })

  it('muestra un estado de no encontrado para un slug inválido', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(Response.json({ title: 'Artículo no encontrado.' }, { status: 404 })))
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

  it('muestra un error de carga cuando la API falla', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(Response.json({}, { status: 503 })))
    render(
      <MemoryRouter initialEntries={['/blog/react-que-va-a-crecer']}>
        <AppRoutes />
      </MemoryRouter>,
    )

    expect(await screen.findByText('No pudimos cargar el artículo. Intenta de nuevo más tarde.'))
      .toBeInTheDocument()
    expect(screen.getByRole('heading', { level: 1 })).toHaveTextContent('Artículo del blog')
  })
})
