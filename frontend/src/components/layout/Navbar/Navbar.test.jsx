import { describe, expect, it, vi } from 'vitest'
import { fireEvent, render, screen, waitFor, within } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import Navbar from '@/components/layout/Navbar/Navbar'

function renderOpenMenu() {
  const view = render(
    <MemoryRouter>
      <Navbar />
    </MemoryRouter>,
  )

  const trigger = view.container.querySelector('[aria-label="Abrir menú"]')
  fireEvent.click(trigger)

  return { ...view, trigger }
}

describe('menú móvil', () => {
  it('devuelve el foco al botón que lo abrió al cerrar con Escape', async () => {
    const { trigger } = renderOpenMenu()
    const focusSpy = vi.spyOn(trigger, 'focus')

    expect(screen.getByRole('dialog', { name: 'Menú de navegación' })).toBeInTheDocument()

    fireEvent.keyDown(document, { key: 'Escape' })

    await waitFor(() =>
      expect(screen.queryByRole('dialog')).not.toBeInTheDocument(),
    )
    await waitFor(() => expect(focusSpy).toHaveBeenCalled())
  })

  it('el logo del drawer cierra el menú al navegar', () => {
    renderOpenMenu()

    const dialog = screen.getByRole('dialog')
    fireEvent.click(within(dialog).getByRole('link', { name: /Stack-Five, ir al inicio/ }))

    expect(screen.queryByRole('dialog')).not.toBeInTheDocument()
  })
})
