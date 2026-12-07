import { apiFetch, delay, USE_MOCKS } from './apiClient'

/**
 * Suscribe un email al newsletter.
 * @param {string} email
 * @returns {Promise<{ok: boolean, alreadySubscribed: boolean}>}
 */
export async function subscribeNewsletter(email) {
  if (USE_MOCKS) {
    await delay(600)
    return { ok: true, alreadySubscribed: false }
  }

  const subscription = await apiFetch('/newsletter', {
    method: 'POST',
    body: JSON.stringify({ email }),
  })

  if (subscription?.ok !== true) {
    throw new Error('No pudimos confirmar la suscripción. Intenta de nuevo.')
  }

  return subscription
}
