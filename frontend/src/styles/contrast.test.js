import { readFileSync } from 'node:fs'
import { resolve } from 'node:path'
import { describe, expect, it } from 'vitest'

const css = readFileSync(resolve(process.cwd(), 'src/styles/tokens.css'), 'utf8')

function token(name) {
  const match = css.match(new RegExp(`${name}:\\s*(#[0-9a-fA-F]{6})`))
  if (!match) throw new Error(`Token no encontrado: ${name}`)
  return match[1]
}

function channel(value) {
  const c = value / 255
  return c <= 0.03928 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4
}

function luminance(hex) {
  const clean = hex.replace('#', '')
  const r = parseInt(clean.slice(0, 2), 16)
  const g = parseInt(clean.slice(2, 4), 16)
  const b = parseInt(clean.slice(4, 6), 16)
  return 0.2126 * channel(r) + 0.7152 * channel(g) + 0.0722 * channel(b)
}

function contrast(a, b) {
  const l1 = luminance(a)
  const l2 = luminance(b)
  const [light, dark] = l1 > l2 ? [l1, l2] : [l2, l1]
  return (light + 0.05) / (dark + 0.05)
}

describe('contraste de tokens', () => {
  it('el azul de texto sobre fondo claro cumple AA', () => {
    expect(contrast(token('--color-primary-600'), '#ffffff')).toBeGreaterThanOrEqual(4.5)
  })

  it('el acento sobre superficies oscuras cumple AA', () => {
    expect(contrast(token('--color-primary-on-dark'), token('--color-ink-900'))).toBeGreaterThanOrEqual(4.5)
  })

  it('el degradado del botón primario mantiene AA en sus extremos', () => {
    expect(contrast('#1f3bd6', '#ffffff')).toBeGreaterThanOrEqual(4.5)
    expect(contrast('#2b4dff', '#ffffff')).toBeGreaterThanOrEqual(4.5)
  })
})
