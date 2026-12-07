import assert from 'node:assert/strict'
import { randomUUID } from 'node:crypto'
import { before, test } from 'node:test'

const frontendUrl = 'http://localhost:5173'
const mailpitUrl = 'http://localhost:8025'

async function requestJson(url, expectedStatus, options = {}) {
  const response = await fetch(url, {
    ...options,
    redirect: 'error',
    signal: AbortSignal.timeout(15_000),
  })

  const request = `${options.method ?? 'GET'} ${url.pathname}`
  const contentType = response.headers.get('content-type')?.split(';')[0]
  assert.equal(response.status, expectedStatus, request)
  assert.equal(contentType, expectedStatus === 400 ? 'application/problem+json' : 'application/json', request)
  return response.json()
}

function postForm(path, payload, expectedStatus) {
  return requestJson(new URL(path, frontendUrl), expectedStatus, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  })
}

before(async () => {
  const health = await requestJson(new URL('/api/health', frontendUrl), 200)
  assert.equal(health.checks?.postgresql, 'Healthy')
})

test('contacto valida el mensaje, registra la consulta y notifica a Mailpit', async () => {
  const marker = randomUUID().replaceAll('-', '')
  const contact = {
    name: `Integracion ${marker}`,
    email: `contacto-${marker}@example.test`,
    company: 'Empresa de prueba',
    service: 'frontend',
    message: 'Consulta ficticia para verificar la integración con la API local.',
    consent: true,
  }

  const invalid = await postForm('/api/contact', { ...contact, message: 'Corto' }, 400)
  assert.ok(invalid.errors?.message?.length, 'La API debe identificar el campo message')

  const created = await postForm('/api/contact', contact, 201)
  assert.equal(created.ok, true)
  assert.ok(created.id, 'La consulta registrada debe tener un identificador')

  const search = new URL('/api/v1/search', mailpitUrl)
  search.searchParams.set('query', `subject:${marker}`)
  const inbox = await requestJson(search, 200)
  const notifications = inbox.messages?.filter(({ Subject }) => Subject.includes(marker))
  assert.equal(notifications?.length, 1, 'Mailpit debe recibir una sola notificación de esta consulta')
})

test('newsletter valida el email y devuelve la misma suscripción al repetirlo', async () => {
  const email = `newsletter-${randomUUID()}@example.test`
  const invalid = await postForm('/api/newsletter', { email: 'sin-arroba' }, 400)
  assert.ok(invalid.errors?.email?.length, 'La API debe identificar el campo email')

  const created = await postForm('/api/newsletter', { email }, 201)
  assert.ok(created.id, 'La suscripción nueva debe tener un identificador')
  assert.equal(created.ok, true)
  assert.equal(created.alreadySubscribed, false)

  const duplicate = await postForm('/api/newsletter', { email: ` ${email.toUpperCase()} ` }, 200)
  assert.equal(duplicate.id, created.id)
  assert.equal(duplicate.ok, true)
  assert.equal(duplicate.alreadySubscribed, true)
})
