import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { PostCard, ProjectCard, ServiceCard, TeamCard } from '@/components/cards'

function renderCard(ui) {
  return render(<MemoryRouter>{ui}</MemoryRouter>)
}

describe('cards', () => {
  it('ServiceCard enlaza al detalle del servicio', () => {
    renderCard(
      <ServiceCard
        service={{
          slug: 'frontend',
          title: 'Desarrollo Frontend',
          excerpt: 'React y TypeScript.',
          icon: 'code',
        }}
      />,
    )

    expect(screen.getByRole('link', { name: /Desarrollo Frontend/ })).toHaveAttribute(
      'href',
      '/servicios/frontend',
    )
  })

  it('PostCard enlaza al artículo', () => {
    renderCard(
      <PostCard
        post={{
          slug: 'react-19',
          title: 'React 19 en producción',
          excerpt: 'Qué cambia.',
          category: 'React',
          date: '2026-11-20',
          readTime: '6 min',
          image: '/images/frontend.png',
        }}
      />,
    )

    expect(screen.getByRole('link', { name: /React 19 en producción/ })).toHaveAttribute(
      'href',
      '/blog/react-19',
    )
  })

  it('TeamCard enlaza al perfil', () => {
    renderCard(
      <TeamCard
        member={{
          slug: 'rodrigo-rivera',
          name: 'Rodrigo Rivera',
          role: 'Backend',
          image: '/images/role-backend.png',
        }}
      />,
    )

    expect(screen.getByRole('link', { name: /Rodrigo Rivera/ })).toHaveAttribute(
      'href',
      '/equipo/rodrigo-rivera',
    )
  })

  it('ProjectCard muestra Próximamente y no es un enlace', () => {
    renderCard(
      <ProjectCard project={{ title: 'Portal de clientes', description: 'Caso en preparación.' }} />,
    )

    expect(screen.getByText('Próximamente')).toBeInTheDocument()
    expect(screen.getByText('Portal de clientes')).toBeInTheDocument()
    expect(screen.queryByRole('link')).not.toBeInTheDocument()
  })
})
