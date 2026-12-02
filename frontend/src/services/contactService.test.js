import { afterEach, describe, expect, it, vi } from 'vitest'
import { apiFetch } from '@/services/apiClient'
import { submitContact } from '@/services/contactService'

afterEach(() => {
  vi.restoreAllMocks()
})

describe('apiFetch', () => {
  it('envía JSON y devuelve el cuerpo parseado', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      status: 200,
      json: async () => ({ ok: true, id: 7 }),
    })
    vi.stubGlobal('fetch', fetchMock)

    const result = await apiFetch('/contact', {
      method: 'POST',
      body: JSON.stringify({ name: 'Ana' }),
    })

    expect(result).toEqual({ ok: true, id: 7 })
    expect(fetchMock).toHaveBeenCalledWith(
      expect.stringContaining('/contact'),
      expect.objectContaining({ method: 'POST' }),
    )
  })

  it('lanza un error legible cuando la API falla', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 400,
        json: async () => ({ message: 'El email no es válido.' }),
      }),
    )

    await expect(apiFetch('/contact', { method: 'POST' })).rejects.toThrow('El email no es válido.')
  })
})

describe('submitContact', () => {
  it('resuelve con ok en modo mocks', async () => {
    const result = await submitContact({
      name: 'Ana',
      email: 'ana@empresa.com',
      service: 'frontend',
      message: 'Necesitamos construir una interfaz con React y TypeScript.',
      consent: true,
    })

    expect(result).toEqual({ ok: true })
  })
})
