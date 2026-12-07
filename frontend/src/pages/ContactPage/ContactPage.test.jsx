import { afterEach, describe, expect, it, vi } from 'vitest'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import ContactPage from '@/pages/ContactPage/ContactPage'

vi.mock(import('@/services/apiClient'), async (importOriginal) => ({
  ...(await importOriginal()),
  USE_MOCKS: false,
}))

afterEach(() => vi.unstubAllGlobals())

const contact = {
  name: 'Contacto de prueba',
  email: 'contacto@example.test',
  company: 'Empresa de prueba',
  service: 'frontend',
  message: 'Necesitamos construir una interfaz con React y TypeScript.',
  consent: true,
}

function renderContact() {
  return render(
    <MemoryRouter>
      <ContactPage />
    </MemoryRouter>,
  )
}

async function fillContact(user, company = contact.company) {
  await user.type(screen.getByLabelText('Nombre'), contact.name)
  await user.type(screen.getByLabelText('Email'), contact.email)
  await user.type(screen.getByLabelText('Empresa'), company)
  await user.selectOptions(screen.getByLabelText('Servicio'), contact.service)
  await user.type(screen.getByLabelText('Mensaje'), contact.message)
  await user.click(screen.getByLabelText(/Acepto la/))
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
    expect(screen.getByLabelText('Nombre')).toHaveFocus()
  })

  it('envía el formulario por HTTP y muestra el éxito cuando la API responde 201', async () => {
    const user = userEvent.setup()
    const fetchMock = vi.fn().mockResolvedValue(Response.json({ ok: true }, { status: 201 }))
    vi.stubGlobal('fetch', fetchMock)
    renderContact()

    await fillContact(user)
    await user.click(screen.getByRole('button', { name: 'Enviar mensaje' }))

    expect(await screen.findByText('Mensaje enviado')).toBeInTheDocument()
    expect(fetchMock).toHaveBeenCalledExactlyOnceWith(
      '/api/contact',
      expect.objectContaining({ method: 'POST', body: JSON.stringify(contact) }),
    )
    expect(screen.getByLabelText('Nombre')).toHaveValue('')
  })

  it('muestra un error 400 en el campo, conserva los datos y permite reintentar', async () => {
    const user = userEvent.setup()
    const companyError = 'La empresa no puede superar los 120 caracteres.'
    const invalidCompany = 'a'.repeat(121)
    const fetchMock = vi.fn()
      .mockResolvedValueOnce(Response.json({
        title: 'Revisa los datos enviados.',
        errors: { company: [companyError] },
      }, { status: 400 }))
      .mockResolvedValueOnce(Response.json({ ok: true }, { status: 201 }))
    vi.stubGlobal('fetch', fetchMock)
    renderContact()

    await fillContact(user, invalidCompany)
    await user.click(screen.getByRole('button', { name: 'Enviar mensaje' }))

    expect(await screen.findByText(companyError)).toBeInTheDocument()
    const company = screen.getByLabelText('Empresa')
    expect(company).toHaveFocus()
    expect(company).toHaveAttribute('aria-invalid', 'true')
    expect(company).toHaveAccessibleDescription(companyError)
    expect(company).toHaveValue(invalidCompany)
    expect(screen.getByLabelText('Mensaje')).toHaveValue(contact.message)

    await user.clear(company)
    await user.type(company, contact.company)
    expect(screen.queryByText(companyError)).not.toBeInTheDocument()

    await user.click(screen.getByRole('button', { name: 'Enviar mensaje' }))

    expect(await screen.findByText('Mensaje enviado')).toBeInTheDocument()
    expect(fetchMock).toHaveBeenCalledTimes(2)
  })
})
