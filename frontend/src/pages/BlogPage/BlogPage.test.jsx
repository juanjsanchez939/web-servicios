import { afterEach, describe, expect, it, vi } from 'vitest'
import { render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import BlogPage from '@/pages/BlogPage/BlogPage'
import { BLOG_CATEGORIES, POSTS } from '@/data/posts'

vi.mock(import('@/services/apiClient'), async (importOriginal) => ({
  ...(await importOriginal()),
  USE_MOCKS: false,
}))

afterEach(() => vi.unstubAllGlobals())

const subscriberEmail = 'suscripcion@example.test'

function postsResponse(url) {
  const params = new URL(url, 'http://localhost').searchParams
  const category = params.get('category')
  const featured = params.get('featured') === 'true'
  const posts = POSTS.filter((post) => !category || post.category === category)
  const items = featured ? posts.filter((post) => post.featured) : posts

  return Response.json({ items, categories: BLOG_CATEGORIES, totalPages: 1 })
}

function renderBlog({ posts = postsResponse, newsletter } = {}) {
  vi.stubGlobal('fetch', async (url, options) =>
    url.startsWith('/api/posts?') ? posts(url, options) : newsletter(url, options),
  )
  return render(
    <MemoryRouter>
      <BlogPage />
    </MemoryRouter>,
  )
}

describe('BlogPage', () => {
  it('muestra el destacado y los últimos artículos desde la API', async () => {
    renderBlog()

    expect(screen.getByRole('heading', { level: 1, name: 'Notas desde el código' })).toBeInTheDocument()
    expect(
      await screen.findByRole('heading', { level: 2, name: 'Cómo estructuramos una app React que va a crecer' }),
    ).toBeInTheDocument()
    expect(screen.getByText('APIs en .NET: lo que revisamos antes de exponer un endpoint')).toBeInTheDocument()
    expect(screen.getByText('Docker en producción: límites de recursos y qué mirar primero')).toBeInTheDocument()
  })

  it('filtra por categoría', async () => {
    const user = userEvent.setup()
    const posts = vi.fn(postsResponse)
    renderBlog({ posts })

    await user.click(await screen.findByRole('button', { name: '.NET' }))

    expect(await screen.findByText('APIs en .NET: lo que revisamos antes de exponer un endpoint')).toBeInTheDocument()
    expect(posts).toHaveBeenCalledWith(expect.stringContaining('category=.NET'), expect.any(Object))
    expect(
      screen.queryByText('Docker en producción: límites de recursos y qué mirar primero'),
    ).not.toBeInTheDocument()
  })

  it('pide la página siguiente y vuelve a la primera al cambiar de categoría', async () => {
    const user = userEvent.setup()
    const posts = vi.fn((url) => {
      const params = new URL(url, 'http://localhost').searchParams
      const page = params.get('page')
      const category = params.get('category')
      if (params.has('featured') || category) return postsResponse(url)

      return Response.json({
        items: [page === '1' ? POSTS[1] : POSTS[2]],
        categories: BLOG_CATEGORIES,
        totalPages: 2,
      })
    })
    renderBlog({ posts })

    await user.click(await screen.findByRole('button', { name: 'Siguiente' }))
    expect(await screen.findByText(POSTS[2].title)).toBeInTheDocument()
    expect(screen.getByText('Página 2 de 2')).toBeInTheDocument()

    await user.click(screen.getByRole('button', { name: '.NET' }))
    expect(await screen.findByText(POSTS[1].title)).toBeInTheDocument()
    expect(posts).toHaveBeenCalledWith('/api/posts?page=1&pageSize=12&category=.NET', expect.any(Object))
  })
})

describe('Newsletter', () => {
  it.each([
    { status: 201, alreadySubscribed: false },
    { status: 200, alreadySubscribed: true },
  ])('confirma la suscripción con HTTP $status', async ({ status, alreadySubscribed }) => {
    const user = userEvent.setup()
    const fetchMock = vi.fn().mockResolvedValue(Response.json({ ok: true, alreadySubscribed }, { status }))
    renderBlog({ newsletter: fetchMock })

    const emailField = screen.getByRole('textbox', { name: 'Email' })
    await user.type(emailField, subscriberEmail)
    await user.click(screen.getByRole('button', { name: 'Suscribirme' }))

    expect(await screen.findByText('Listo. Tu suscripción está registrada.')).toBeInTheDocument()
    expect(fetchMock).toHaveBeenCalledExactlyOnceWith(
      '/api/newsletter',
      expect.objectContaining({ method: 'POST', body: JSON.stringify({ email: subscriberEmail }) }),
    )
    expect(emailField).toHaveValue('')
  })

  it('asocia la validación de la API al email y lo conserva para corregirlo', async () => {
    const user = userEvent.setup()
    const emailError = 'Introduce un email válido.'
    renderBlog({ newsletter: vi.fn().mockResolvedValue(Response.json({
      title: 'Revisa los datos enviados.',
      errors: { email: [emailError] },
    }, { status: 400 })) })

    const emailField = screen.getByRole('textbox', { name: 'Email' })
    await user.type(emailField, subscriberEmail)
    await user.click(screen.getByRole('button', { name: 'Suscribirme' }))

    expect(await screen.findByText(emailError)).toBeInTheDocument()
    expect(emailField).toHaveAccessibleDescription(emailError)
    expect(emailField).toHaveValue(subscriberEmail)

    await user.clear(emailField)
    expect(screen.getByRole('alert')).toBeEmptyDOMElement()
    expect(emailField).not.toHaveAttribute('aria-invalid')
  })

  it('no muestra éxito si la respuesta HTTP carece de confirmación', async () => {
    const user = userEvent.setup()
    renderBlog({ newsletter: vi.fn().mockResolvedValue(Response.json({})) })

    const emailField = screen.getByRole('textbox', { name: 'Email' })
    await user.type(emailField, subscriberEmail)
    await user.click(screen.getByRole('button', { name: 'Suscribirme' }))

    expect(await screen.findByText('No pudimos confirmar la suscripción. Intenta de nuevo.')).toBeInTheDocument()
    expect(within(emailField.closest('form')).getByRole('status')).toBeEmptyDOMElement()
    expect(emailField).not.toHaveAttribute('aria-invalid')
    expect(emailField).toHaveValue(subscriberEmail)
  })
})
