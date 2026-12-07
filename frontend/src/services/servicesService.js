import { ApiError, apiFetch, USE_MOCKS } from './apiClient'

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

export async function readService(slug, signal) {
  if (import.meta.env.DEV && USE_MOCKS) {
    const { getServiceBySlug } = await import('@/data/services')
    const service = getServiceBySlug(slug)
    if (!service) throw new ApiError('Servicio no encontrado.', 404)
    return service
  }

  const service = await apiFetch(`/services/${encodeURIComponent(slug)}`, { signal })
  if (!service?.shortTitle || !Array.isArray(service.stack) ||
      !Array.isArray(service.features) || !Array.isArray(service.deliverables)) {
    throw new Error('La API no devolvió un servicio válido.')
  }
  return service
}

export async function listServiceFaqs(signal) {
  if (import.meta.env.DEV && USE_MOCKS) {
    const { SERVICE_FAQ } = await import('@/data/services')
    return SERVICE_FAQ
  }

  const faqs = await apiFetch('/services/faq', { signal })
  if (!Array.isArray(faqs)) {
    throw new Error('La API no devolvió un listado de preguntas válido.')
  }
  return faqs
}
