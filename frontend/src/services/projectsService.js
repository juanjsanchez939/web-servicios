import { apiFetch, USE_MOCKS } from './apiClient'

export async function listProjects(signal) {
  if (import.meta.env.DEV && USE_MOCKS) {
    const { PROJECTS } = await import('@/data/projects')
    return PROJECTS
  }

  const projects = await apiFetch('/projects', { signal })
  if (!Array.isArray(projects)) {
    throw new Error('La API no devolvió un listado de proyectos válido.')
  }
  return projects
}
