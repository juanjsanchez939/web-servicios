import { apiFetch, USE_MOCKS } from './apiClient'

export async function listServices(signal) {
  if (import.meta.env.DEV && USE_MOCKS) {
    const { SERVICES } = await import('@/data/services')
    return SERVICES
  }

  const services = await apiFetch('/services', { signal })
  if (!Array.isArray(services)) {
    throw new Error('La API no devolvió un listado de servicios válido.')
  }

  return services
}
