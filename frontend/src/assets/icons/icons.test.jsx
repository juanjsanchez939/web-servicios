import { describe, expect, it } from 'vitest'
import { render } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import {
  ArrowIcon,
  BrandLogo,
  CheckIcon,
  CodeIcon,
  DatabaseIcon,
  MailIcon,
  MenuIcon,
  ShieldIcon,
  SparkIcon,
} from '@/assets/icons'

const icons = {
  CheckIcon,
  ArrowIcon,
  CodeIcon,
  ShieldIcon,
  SparkIcon,
  MailIcon,
  MenuIcon,
  DatabaseIcon,
}

describe('iconos', () => {
  it.each(Object.entries(icons))('%s renderiza un svg decorativo', (_name, Icon) => {
    const { container } = render(<Icon />)
    const svg = container.querySelector('svg')

    expect(svg).toBeInTheDocument()
    expect(svg).toHaveAttribute('aria-hidden', 'true')
    expect(svg).toHaveAttribute('focusable', 'false')
  })

  it('BrandLogo enlaza al inicio y muestra el wordmark', () => {
    const { container, getByRole } = render(
      <MemoryRouter>
        <BrandLogo href="/" />
      </MemoryRouter>,
    )

    expect(getByRole('link', { name: /stack-five/i })).toHaveAttribute('href', '/')
    expect(container.querySelector('[data-testid="wordmark"]')).toHaveTextContent('Stack-Five')
    expect(container.querySelector('[data-testid="isotipo"]')).toHaveTextContent('[5]')
  })
})
