import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import ServicesPage from '@/pages/ServicesPage/ServicesPage'

describe('ServicesPage', () => {
  it('lista los cinco servicios con enlace al detalle', () => {
    render(
      <MemoryRouter>
        <ServicesPage />
      </MemoryRouter>,
    )

    expect(
      screen.getByRole('heading', { level: 1, name: /Ingeniería de producto/ }),
    ).toBeInTheDocument()

    for (const slug of ['frontend', 'backend', 'devops', 'ia-fullstack', 'analisis']) {
      expect(document.querySelector(`a[href="/servicios/${slug}"]`)).not.toBeNull()
    }
  })

  it('muestra las cuatro preguntas frecuentes', () => {
    render(
      <MemoryRouter>
        <ServicesPage />
      </MemoryRouter>,
    )

    expect(screen.getByText(/¿Trabajáis con proyectos ya empezados\?/)).toBeInTheDocument()
    expect(screen.getByText(/¿Cómo fijáis el precio\?/)).toBeInTheDocument()
    expect(screen.getByText(/¿Quién es mi interlocutor\?/)).toBeInTheDocument()
    expect(screen.getByText(/¿Qué pasa después del lanzamiento\?/)).toBeInTheDocument()
  })
})
