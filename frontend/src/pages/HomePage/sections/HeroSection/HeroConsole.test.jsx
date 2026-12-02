import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import HeroConsole from './HeroConsole'

describe('HeroConsole', () => {
  it('muestra el comando y los checks de deploy', () => {
    render(<HeroConsole />)

    expect(screen.getByText('$ stack-five deploy --prod')).toBeInTheDocument()
    expect(screen.getByText('deploy.log')).toBeInTheDocument()
    expect(screen.getAllByText(/✓/)).toHaveLength(4)
  })
})
