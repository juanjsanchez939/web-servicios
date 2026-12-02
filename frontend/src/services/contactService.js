import { apiFetch, delay, USE_MOCKS } from './apiClient'

/**
 * Envía el formulario de contacto.
 * @param {{name:string, email:string, company?:string, service:string, message:string, consent:boolean}} payload
 * @returns {Promise<{ok:boolean}>}
 */
export async function submitContact(payload) {
  if (USE_MOCKS) {
    await delay(600)
    return { ok: true }
  }

  return apiFetch('/contact', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}
