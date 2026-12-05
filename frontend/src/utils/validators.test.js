import { describe, expect, it } from 'vitest'
import { validateContact } from '@/utils/validators'

const VALID = {
  name: 'Ana',
  email: 'ana@empresa.com',
  company: 'Empresa',
  service: 'frontend',
  message: 'Necesitamos construir una interfaz con React y TypeScript.',
  consent: true,
}

describe('validateContact', () => {
  it('acepta un formulario completo y válido', () => {
    expect(validateContact(VALID)).toEqual({ valid: true, errors: {} })
  })

  it('marca un email inválido', () => {
    const { valid, errors } = validateContact({ ...VALID, email: 'ana@' })
    expect(valid).toBe(false)
    expect(errors.email).toBe('Introduce un email válido.')
  })

  it('exige un mensaje con contexto suficiente', () => {
    const { errors } = validateContact({ ...VALID, message: 'Hola' })
    expect(errors.message).toMatch(/mínimo 20 caracteres/)
  })

  it('exige el consentimiento de privacidad', () => {
    const { errors } = validateContact({ ...VALID, consent: false })
    expect(errors.consent).toMatch(/consentimiento/)
  })

  it('acumula los errores de los campos vacíos', () => {
    const { valid, errors } = validateContact({})
    expect(valid).toBe(false)
    expect(Object.keys(errors).sort()).toEqual(['consent', 'email', 'message', 'name', 'service'])
  })
})
