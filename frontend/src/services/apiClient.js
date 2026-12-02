const API_URL = import.meta.env.VITE_API_URL ?? '/api'

/**
 * Los mocks sólo se activan con `VITE_USE_MOCKS=true` explícito y en desarrollo.
 * Un build de producción nunca simula envíos.
 * @param {string|undefined} flag
 * @param {boolean} isDev
 */
export function shouldUseMocks(flag, isDev) {
  return isDev === true && flag === 'true'
}

export const USE_MOCKS = shouldUseMocks(import.meta.env.VITE_USE_MOCKS, Boolean(import.meta.env.DEV))

export function delay(ms = 500) {
  return new Promise((resolve) => setTimeout(resolve, ms))
}

/**
 * Wrapper de fetch con manejo de errores HTTP y de red.
 * @param {string} path
 * @param {RequestInit} [options]
 */
export async function apiFetch(path, options = {}) {
  let response

  try {
    response = await fetch(`${API_URL}${path}`, {
      headers: {
        'Content-Type': 'application/json',
        ...(options.headers ?? {}),
      },
      ...options,
    })
  } catch {
    throw new Error('No pudimos conectar con el servidor. Revisá tu conexión e intentá de nuevo.')
  }

  if (!response.ok) {
    let message = 'No pudimos completar la solicitud. Intentá de nuevo.'

    try {
      const data = await response.json()
      message = data.message ?? data.title ?? message
    } catch {
      // El cuerpo del error no era JSON: se conserva el mensaje genérico.
    }

    throw new Error(message)
  }

  if (response.status === 204) return null

  return response.json()
}
