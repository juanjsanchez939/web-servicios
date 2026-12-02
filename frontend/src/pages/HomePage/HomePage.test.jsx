import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import HomePage from '@/pages/HomePage/HomePage'

function renderHome() {
  return render(
    <MemoryRouter>
      <HomePage />
    </MemoryRouter>,
  )
}

describe('HomePage', () => {
  it('muestra el H1 y los CTAs principales', () => {
    renderHome()

    expect(
      screen.getByRole('heading', { level: 1, name: /Software que aguanta producción/ }),
    ).toBeInTheDocument()
    expect(screen.getAllByText(/Hablemos de tu proyecto/).length).toBeGreaterThan(0)
  })

  it('lista los cinco servicios con enlace al detalle', () => {
    renderHome()

    for (const slug of ['frontend', 'backend', 'devops', 'ia-fullstack', 'analisis']) {
      expect(
        screen.getByRole('link', {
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
})
