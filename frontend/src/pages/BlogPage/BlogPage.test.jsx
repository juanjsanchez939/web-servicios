import { afterEach, describe, expect, it, vi } from 'vitest'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import BlogPage from '@/pages/BlogPage/BlogPage'

vi.mock(import('@/services/apiClient'), async (importOriginal) => ({
  ...(await importOriginal()),
  USE_MOCKS: false,
}))

afterEach(() => vi.unstubAllGlobals())

const subscriberEmail = 'suscripcion@example.test'

function renderBlog() {
  return render(
    <MemoryRouter>
      <BlogPage />
    </MemoryRouter>,
  )
}

describe('BlogPage', () => {
  it('muestra el destacado y los últimos artículos', () => {
    renderBlog()

    expect(screen.getByRole('heading', { level: 1, name: 'Notas desde el código' })).toBeInTheDocument()
    expect(
      screen.getByRole('heading', { level: 2, name: 'Cómo estructuramos una app React que va a crecer' }),
    ).toBeInTheDocument()
    expect(screen.getByText('APIs en .NET: lo que revisamos antes de exponer un endpoint')).toBeInTheDocument()
    expect(screen.getByText('Docker en producción: límites de recursos y qué mirar primero')).toBeInTheDocument()
  })

  it('filtra por categoría', async () => {
    const user = userEvent.setup()
    renderBlog()

    await user.click(screen.getByRole('button', { name: '.NET' }))

    expect(screen.getByText('APIs en .NET: lo que revisamos antes de exponer un endpoint')).toBeInTheDocument()
    expect(
      screen.queryByText('Docker en producción: límites de recursos y qué mirar primero'),
    ).not.toBeInTheDocument()
  })
})

describe('Newsletter', () => {
  it.each([
    { status: 201, alreadySubscribed: false },
    { status: 200, alreadySubscribed: true },
  ])('confirma la suscripción con HTTP $status', async ({ status, alreadySubscribed }) => {
    const user = userEvent.setup()
    const fetchMock = vi.fn().mockResolvedValue(Response.json({ ok: true, alreadySubscribed }, { status }))
    vi.stubGlobal('fetch', fetchMock)
    renderBlog()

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
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(Response.json({
      title: 'Revisa los datos enviados.',
      errors: { email: [emailError] },
    }, { status: 400 })))
    renderBlog()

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
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(Response.json({})))
    renderBlog()

    const emailField = screen.getByRole('textbox', { name: 'Email' })
    await user.type(emailField, subscriberEmail)
    await user.click(screen.getByRole('button', { name: 'Suscribirme' }))

    expect(await screen.findByText('No pudimos confirmar la suscripción. Intenta de nuevo.')).toBeInTheDocument()
    expect(screen.getByRole('status')).toBeEmptyDOMElement()
    expect(emailField).not.toHaveAttribute('aria-invalid')
    expect(emailField).toHaveValue(subscriberEmail)
  })
})
