import { describe, expect, it, vi } from 'vitest'
import { fireEvent, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import {
  Accordion,
  Button,
  Input,
  TechPill,
  Toast,
} from '@/components/ui'

describe('Button', () => {
  it('aplica la variante y respeta el estado deshabilitado', () => {
    render(
      <Button variant="secondary" disabled>
        Enviar
      </Button>,
    )

    const button = screen.getByRole('button', { name: 'Enviar' })
    expect(button).toBeDisabled()
    expect(button.className).toMatch(/secondary/)
  })
})

describe('Input', () => {
  it('marca el campo inválido y anuncia el error', () => {
    render(<Input label="Email" name="email" error="Email inválido" />)

    const input = screen.getByLabelText('Email')
    expect(input).toHaveAttribute('aria-invalid', 'true')
    expect(input).toHaveAttribute('aria-describedby', 'email-error')
    expect(screen.getByText('Email inválido')).toBeInTheDocument()
  })
})

describe('TechPill', () => {
  it('usa la variante mono oscura cuando tone es dark', () => {
    render(<TechPill name="React" tone="dark" />)
    expect(screen.getByText('React').parentElement.className).toMatch(/dark/)
  })
})

describe('Accordion', () => {
  it('abre el primer ítem y lo cierra al pulsarlo', async () => {
    const user = userEvent.setup()
    render(
      <Accordion
        items={[
          { id: 'a', question: '¿Trabajan remoto?', answer: 'Sí, todo el equipo.' },
          { id: 'b', question: '¿Cuánto tarda?', answer: 'Depende del alcance.' },
        ]}
      />,
    )

    const first = screen.getByRole('button', { name: /Trabajan remoto/ })
    expect(first).toHaveAttribute('aria-expanded', 'true')
    expect(screen.getByText('Sí, todo el equipo.')).toBeVisible()

    await user.click(first)

    expect(first).toHaveAttribute('aria-expanded', 'false')
    expect(screen.getByText('Sí, todo el equipo.')).not.toBeVisible()
  })
})

describe('Toast', () => {
  it('se anuncia y se cierra con Escape', () => {
    const onClose = vi.fn()
    render(
      <Toast open tone="success" title="Mensaje enviado" message="Te respondemos en 24 h." onClose={onClose} />,
    )

    expect(screen.getByRole('status')).toHaveTextContent('Mensaje enviado')

    fireEvent.keyDown(document, { key: 'Escape' })

    expect(onClose).toHaveBeenCalledTimes(1)
  })
})
