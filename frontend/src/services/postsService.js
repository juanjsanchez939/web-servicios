import { ApiError, apiFetch, USE_MOCKS } from './apiClient'

export async function listPosts(
  { category = 'Todos', featured, page = 1, pageSize = 12 } = {},
  signal,
) {
  if (import.meta.env.DEV && USE_MOCKS) {
    const { BLOG_CATEGORIES, POSTS } = await import('@/data/posts')
    const matches = POSTS.filter((post) =>
      (category === 'Todos' || post.category === category) &&
      (featured === undefined || Boolean(post.featured) === featured),
    )
    const start = (page - 1) * pageSize

    return {
      items: matches.slice(start, start + pageSize),
      categories: BLOG_CATEGORIES,
      page,
      totalPages: Math.ceil(matches.length / pageSize),
    }
  }

  const query = new URLSearchParams({ page, pageSize })
  if (category !== 'Todos') query.set('category', category)
  if (featured !== undefined) query.set('featured', featured)

  const result = await apiFetch(`/posts?${query}`, { signal })
  if (!Array.isArray(result?.items) || !Array.isArray(result.categories)) {
    throw new Error('La API no devolvió un listado de artículos válido.')
  }

  return result
}

export async function readPost(slug, signal) {
  if (import.meta.env.DEV && USE_MOCKS) {
    const { getPostBySlug, getRelatedPosts } = await import('@/data/posts')
    const post = getPostBySlug(slug)
    if (!post) throw new ApiError('Artículo no encontrado.', 404)

    return { ...post, related: getRelatedPosts(slug) }
  }

  const post = await apiFetch(`/posts/${encodeURIComponent(slug)}`, { signal })
  if (!post?.title || !Array.isArray(post.body) || !Array.isArray(post.related)) {
    throw new Error('La API no devolvió un artículo válido.')
  }

  return post
}
