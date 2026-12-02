export const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/

/**
 * Valida el formulario de contacto.
 * @param {{name?:string, email?:string, company?:string, service?:string, message?:string, consent?:boolean}} values
 * @returns {{valid:boolean, errors: Record<string,string>}}
 */
export function validateContact(values) {
  const errors = {}

  if (!values.name?.trim()) {
    errors.name = 'Escribí tu nombre.'
  }

  if (!values.email?.trim()) {
    errors.email = 'Escribí tu email.'
  } else if (!EMAIL_PATTERN.test(values.email.trim())) {
    errors.email = 'Ingresá un email válido.'
  }

  if (!values.service) {
    errors.service = 'Elegí un servicio.'
  }

  if (!values.message?.trim()) {
    errors.message = 'Contanos qué necesitás.'
  } else if (values.message.trim().length < 20) {
    errors.message = 'Sumá un poco más de contexto (mínimo 20 caracteres).'
  }

  if (!values.consent) {
    errors.consent = 'Necesitamos tu consentimiento para responderte.'
  }

  return { valid: Object.keys(errors).length === 0, errors }
}
