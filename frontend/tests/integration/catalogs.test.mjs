import assert from 'node:assert/strict'
import { randomUUID } from 'node:crypto'
import { test } from 'node:test'

async function get(path, status = 200) {
  const response = await fetch(new URL(path, 'http://localhost:5173'), {
    redirect: 'error',
    signal: AbortSignal.timeout(15_000),
  })

  assert.equal(response.status, status, path)
  assert.match(response.headers.get('content-type') ?? '', /^application\/(?:problem\+)?json\b/, path)
  return response.json()
}

test('servicios devuelve el catálogo, el detalle y las preguntas frecuentes', async () => {
  const [services, detail, faqs, missing] = await Promise.all([
    get('/api/services'),
    get('/api/services/frontend'),
    get('/api/services/faq'),
    get(`/api/services/no-existe-${randomUUID()}`, 404),
  ])

  assert.ok(services.some(({ slug, title }) => slug === detail.slug && title === detail.title))
  assert.equal(detail.slug, 'frontend')
  assert.ok(detail.features.length > 0 && detail.deliverables.length > 0)
  assert.ok(faqs.length > 0)
  assert.ok(faqs.every(({ id, question, answer }) => id && question && answer))
  assert.equal(missing.status, 404)
})

test('equipo devuelve perfiles y acepta los enlaces anteriores', async () => {
  const [members, canonical, legacy, missing] = await Promise.all([
    get('/api/team'),
    get('/api/team/rodrigo-canadas'),
    get('/api/team/rodrigo-alamino'),
    get(`/api/team/no-existe-${randomUUID()}`, 404),
  ])

  assert.ok(members.some(({ slug, name }) => slug === canonical.slug && name === canonical.name))
  assert.equal(canonical.slug, 'rodrigo-canadas')
  assert.ok(canonical.skills.length && canonical.tools.length && canonical.contributions.length)
  assert.equal(legacy.id, canonical.id)
  assert.equal(legacy.slug, canonical.slug)
  assert.equal(missing.status, 404)
})

test('proyectos devuelve registros con sus campos opcionales', async () => {
  const projects = await get('/api/projects')

  assert.ok(projects.some(({ slug }) => slug === 'portal-de-clientes'))
  for (const project of projects) {
    assert.ok(project.slug && project.title)
    for (const field of ['summary', 'client', 'result', 'image']) {
      assert.ok(project[field] === null || typeof project[field] === 'string', field)
    }
    assert.ok(Array.isArray(project.stack))
  }
})
