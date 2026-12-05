import { useEffect, useState } from 'react'
import { describe, expect, it, vi } from 'vitest'
import { render, waitFor } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import ScrollToTop from '@/routes/ScrollToTop'

function DelayedTarget() {
  const [mounted, setMounted] = useState(false)

  useEffect(() => {
    const timer = setTimeout(() => setMounted(true), 150)
    return () => clearTimeout(timer)
  }, [])

  return mounted ? <div id="proyectos" /> : null
}

describe('ScrollToTop', () => {
  it('espera al contenido lazy antes de saltar a un ancla', async () => {
    const scrollIntoView = vi.spyOn(Element.prototype, 'scrollIntoView')

    render(
      <MemoryRouter initialEntries={['/#proyectos']}>
        <ScrollToTop />
        <DelayedTarget />
      </MemoryRouter>,
    )

    await waitFor(() => expect(scrollIntoView).toHaveBeenCalled(), { timeout: 2000 })
    scrollIntoView.mockRestore()
  })
})
