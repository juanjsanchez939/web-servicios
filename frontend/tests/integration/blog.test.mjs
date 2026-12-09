import assert from 'node:assert/strict'
import { randomUUID } from 'node:crypto'
import { test } from 'node:test'

async function get(path, expectedStatus = 200) {
  const response = await fetch(new URL(path, 'http://localhost:5173'), {
    redirect: 'error',
    signal: AbortSignal.timeout(15_000),
  })

  assert.equal(response.status, expectedStatus, path)
  return response.json()
}

test('la API sirve los artículos de portada y permite filtrar y paginar el listado', async () => {
  const [latest, next, featured] = await Promise.all([
    get('/api/posts?page=1&pageSize=3'),
    get('/api/posts?page=2&pageSize=3'),
    get('/api/posts?featured=true&pageSize=1'),
  ])

  assert.equal(latest.items.length, 3, 'La base local debe contener los artículos iniciales')
  assert.ok(next.items.length > 0)
  assert.ok(next.items.every(({ slug }) => latest.items.every((item) => item.slug !== slug)))
  assert.equal(featured.items.length, 1)
  assert.equal(featured.items[0].featured, true)

  const [first] = latest.items
  const dates = [...latest.items, ...next.items].map((post) => post.publishedAt)
  assert.deepEqual(dates, [...dates].sort().reverse())
  assert.ok(latest.categories.includes(first.category))
  const filtered = await get(`/api/posts?${new URLSearchParams({ category: first.category })}`)
  assert.ok(filtered.items.some((post) => post.slug === first.slug))
  assert.ok(filtered.items.every((post) => post.category === first.category))
})

test('el detalle incluye los bloques y relacionados, y distingue un slug inexistente', async () => {
  const [post, missing] = await Promise.all([
    get('/api/posts/react-que-va-a-crecer'),
    get(`/api/posts/no-existe-${randomUUID()}`, 404),
  ])

  assert.equal(post.slug, 'react-que-va-a-crecer')
  assert.ok(post.author)
  assert.ok(post.body.some((block) => block.type === 'p' && block.text))
  assert.ok(post.body.some((block) => block.type === 'ul' && block.items.length > 0))
  assert.ok(post.related.length > 0 && post.related.length <= 3)
  assert.ok(post.related.every((article) => article.slug !== post.slug))
  assert.equal(missing.status, 404)
})
