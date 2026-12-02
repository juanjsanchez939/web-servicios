const API_URL = import.meta.env.VITE_API_URL ?? '/api'

export const USE_MOCKS = import.meta.env.VITE_USE_MOCKS !== 'false'

export function delay(ms = 500) {
  return new Promise((resolve) => setTimeout(resolve, ms))
}

/**
 * Wrapper de fetch con manejo de errores HTTP.
 * @param {string} path
 * @param {RequestInit} [options]
 */
export async function apiFetch(path, options = {}) {
  const response = await fetch(`${API_URL}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(options.headers ?? {}),
    },
    ...options,
  })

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
