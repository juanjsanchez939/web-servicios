import { apiFetch, delay, USE_MOCKS } from './apiClient'

/**
 * Suscribe un email al newsletter.
 * @param {string} email
 * @returns {Promise<{ok: boolean}>}
 */
export async function subscribeNewsletter(email) {
  if (USE_MOCKS) {
    await delay(600)
    return { ok: true }
  }

  return apiFetch('/newsletter', {
    method: 'POST',
    body: JSON.stringify({ email }),
  })
}
