import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import BlogPage from '@/pages/BlogPage/BlogPage'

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
