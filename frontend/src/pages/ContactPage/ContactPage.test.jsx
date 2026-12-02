import { describe, expect, it } from 'vitest'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import ContactPage from '@/pages/ContactPage/ContactPage'

function renderContact() {
  return render(
    <MemoryRouter>
      <ContactPage />
    </MemoryRouter>,
  )
}

describe('ContactPage', () => {
  it('marca los campos obligatorios al enviar vacío', async () => {
    const user = userEvent.setup()
    renderContact()

    await user.click(screen.getByRole('button', { name: 'Enviar mensaje' }))

    expect(screen.getByText('Escribe tu nombre.')).toBeInTheDocument()
    expect(screen.getByText('Escribe tu email.')).toBeInTheDocument()
    expect(screen.getByText('Elige un servicio.')).toBeInTheDocument()
    expect(screen.getByText('Cuéntanos qué necesitas.')).toBeInTheDocument()
    expect(screen.getByText(/Necesitamos tu consentimiento/)).toBeInTheDocument()
  })

  it('envía el formulario válido y muestra el toast de éxito', async () => {
    const user = userEvent.setup()
    renderContact()

    await user.type(screen.getByLabelText('Nombre'), 'Ana')
    await user.type(screen.getByLabelText('Email'), 'ana@empresa.com')
    await user.selectOptions(screen.getByLabelText('Servicio'), 'frontend')
    await user.type(
      screen.getByLabelText('Mensaje'),
      'Necesitamos construir una interfaz con React y TypeScript.',
    )
    await user.click(screen.getByLabelText(/Acepto la/))
    await user.click(screen.getByRole('button', { name: 'Enviar mensaje' }))

    expect(
      await screen.findByText('Mensaje enviado', {}, { timeout: 3000 }),
    ).toBeInTheDocument()
    expect(screen.getByLabelText('Nombre')).toHaveValue('')
  })
})
