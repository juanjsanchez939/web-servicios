import { ApiError, apiFetch, USE_MOCKS } from './apiClient'

export async function listTeam(signal) {
  if (import.meta.env.DEV && USE_MOCKS) {
    const { TEAM } = await import('@/data/team')
    return TEAM
  }

  const members = await apiFetch('/team', { signal })
  if (!Array.isArray(members)) {
    throw new Error('La API no devolvió un listado de perfiles válido.')
  }
  return members
}

export async function readTeamMember(slug, signal) {
  if (import.meta.env.DEV && USE_MOCKS) {
    const { getMemberBySlug } = await import('@/data/team')
    const member = getMemberBySlug(slug)
    if (!member) throw new ApiError('Perfil no encontrado.', 404)
    return member
  }

  const member = await apiFetch(`/team/${encodeURIComponent(slug)}`, { signal })
  if (!member?.name || !Array.isArray(member.skills) ||
      !Array.isArray(member.tools) || !Array.isArray(member.contributions)) {
    throw new Error('La API no devolvió un perfil válido.')
  }
  return member
}
