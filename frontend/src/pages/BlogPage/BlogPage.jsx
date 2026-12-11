import { useCallback, useState } from 'react'
import { Link } from 'react-router-dom'
import { PostCard } from '@/components/cards'
import { Button, ResponsiveImage } from '@/components/ui'
import { useApiRequest } from '@/hooks/useApiRequest'
import { ApiError } from '@/services/apiClient'
import { subscribeNewsletter } from '@/services/newsletterService'
import { listPosts } from '@/services/postsService'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import { EMAIL_PATTERN } from '@/utils/validators'
import styles from './BlogPage.module.css'

const loadFeatured = (signal) => listPosts({ featured: true, pageSize: 1 }, signal)

function FeaturedPost({ post }) {
  return (
    <article className={styles.featured}>
      <div className={styles.featuredMedia}>
        <ResponsiveImage src={post.image} alt="" />
      </div>
      <div className={styles.featuredBody}>
        <p className={styles.meta}>
          {post.category} · {post.readTime}
        </p>
        <h2 className={styles.featuredTitle}>
          <Link to={`/blog/${post.slug}`}>{post.title}</Link>
        </h2>
        <p className={styles.featuredExcerpt}>{post.excerpt}</p>
        <Link className={styles.readMore} to={`/blog/${post.slug}`}>
          Leer artículo →
        </Link>
      </div>
    </article>
  )
}

function Newsletter() {
  const [email, setEmail] = useState('')
  const [status, setStatus] = useState('idle')
  const [error, setError] = useState(null)
  const isSubmitting = status === 'loading'

  function onEmailChange(event) {
    setEmail(event.target.value)
    setStatus('idle')
    setError(null)
  }

  async function onSubmit(event) {
    event.preventDefault()
    if (isSubmitting) return

    const address = email.trim()

    if (!EMAIL_PATTERN.test(address)) {
      setStatus('error')
      setError({ message: 'Introduce un email válido.', isFieldError: true })
      return
    }

    setError(null)
    setStatus('loading')

    try {
      await subscribeNewsletter(address)
      setStatus('success')
      setEmail('')
    } catch (requestError) {
      const emailErrors = requestError instanceof ApiError && requestError.status === 400
        ? requestError.fieldErrors?.email
        : undefined
      const fieldMessage = Array.isArray(emailErrors)
        ? emailErrors.find((message) => typeof message === 'string' && message.trim())
        : undefined
      setStatus('error')
      setError({ message: fieldMessage ?? requestError.message, isFieldError: Boolean(fieldMessage) })
    }
  }

  return (
    <section className={styles.newsletter}>
      <div className={`container ${styles.newsletterInner}`}>
        <div>
          <h2 className={`type-h2 ${styles.newsletterTitle}`}>Una nota técnica al mes. Sin ruido.</h2>
          <p className={styles.newsletterText}>
            Un correo corto con lo que aprendimos construyendo. Sin promociones ni seguimiento.
          </p>
        </div>

        <form className={styles.newsletterForm} method="post" onSubmit={onSubmit} noValidate>
          <label className="sr-only" htmlFor="newsletter-email">
            Email
          </label>
          <input
            id="newsletter-email"
            type="email"
            name="email"
            autoComplete="email"
            placeholder="tu@email.com"
            value={email}
            onChange={onEmailChange}
            required
            disabled={isSubmitting}
            aria-invalid={error?.isFieldError ? 'true' : undefined}
            aria-describedby={error?.isFieldError ? 'newsletter-error' : undefined}
            className={styles.newsletterInput}
          />
          <button type="submit" className={styles.newsletterButton} disabled={isSubmitting}>
            {isSubmitting ? 'Enviando…' : 'Suscribirme'}
          </button>
          <p id="newsletter-error" className={error ? styles.newsletterError : 'sr-only'} role="alert">
            {error?.message}
          </p>
          <p className={status === 'success' ? styles.newsletterSuccess : 'sr-only'} role="status">
            {status === 'success' && 'Listo. Tu suscripción está registrada.'}
          </p>
        </form>
      </div>
    </section>
  )
}

export default function BlogPage() {
  useDocumentTitle(
    'Blog',
    'Notas técnicas sobre React, .NET, DevOps, IA y producto escritas por el equipo de Stack-Five.',
  )

  const [category, setCategory] = useState('Todos')
  const [page, setPage] = useState(1)
  const loadPosts = useCallback((signal) => listPosts({ category, page }, signal), [category, page])
  const featured = useApiRequest(loadFeatured)
  const listing = useApiRequest(loadPosts)
  const featuredPost = featured.data?.items[0]
  const categories = listing.data?.categories ?? featured.data?.categories ?? listing.previousData?.categories ?? []
  const visible = listing.data?.items.filter((post) => post.slug !== featuredPost?.slug) ?? []
  const totalPages = listing.data?.totalPages ?? listing.previousData?.totalPages ?? 0
  const loadError = listing.error ? 'No pudimos cargar los artículos.' :
    featured.error ? 'No pudimos cargar el artículo destacado.' : null

  function selectCategory(item) {
    setCategory(item)
    setPage(1)
  }

  return (
    <>
      <section className={styles.hero}>
        <span className={styles.glow} aria-hidden="true" />
        <div className={`container ${styles.heroInner}`}>
          <p className={styles.eyebrow}>Blog</p>
          <h1 className={`type-display ${styles.title}`}>Notas desde el código</h1>
          <p className={styles.subtitle}>
            Lo que aprendemos construyendo, diseñando y automatizando. Sin recetas mágicas.
          </p>

          <div className={styles.filters} role="group" aria-label="Filtrar por categoría">
            {categories.map((item) => (
              <button
                key={item}
                type="button"
                className={`${styles.filter} ${category === item ? styles.filterActive : ''}`}
                aria-pressed={category === item}
                onClick={() => selectCategory(item)}
              >
                {item}
              </button>
            ))}
          </div>
        </div>
      </section>

      {featuredPost && (
        <section className={`section blueprint-grid ${styles.featuredSection}`}>
          <div className="container">
            <p className={styles.sectionLabel}>Destacado</p>
            <FeaturedPost post={featuredPost} />
          </div>
        </section>
      )}

      <section className={`section blueprint-grid ${styles.gridSection}`}>
        <div className="container">
          <p className={styles.sectionLabel}>Últimos artículos</p>
          <p role="status" className={loadError ? styles.empty : 'sr-only'}>{loadError}</p>
          <div aria-busy={listing.loading}>
            {listing.loading && <p className={styles.empty}>Cargando artículos…</p>}
            {listing.data && visible.length === 0 && (
              <p className={styles.empty}>Todavía no hay artículos en esta categoría.</p>
            )}
            {visible.length > 0 && (
              <div className={styles.grid}>
                {visible.map((post) => (
                  <PostCard key={post.slug} post={post} />
                ))}
              </div>
            )}
          </div>
          {totalPages > 1 && (
            <div className={styles.pagination} role="group" aria-label="Páginas del blog">
              <Button variant="secondary" disabled={listing.loading || page === 1}
                onClick={() => setPage(page - 1)}>
                Anterior
              </Button>
              <span>Página {page} de {totalPages}</span>
              <Button variant="secondary" disabled={listing.loading || page >= totalPages}
                onClick={() => setPage(page + 1)}>
                Siguiente
              </Button>
            </div>
          )}
        </div>
      </section>

      <Newsletter />
    </>
  )
}
