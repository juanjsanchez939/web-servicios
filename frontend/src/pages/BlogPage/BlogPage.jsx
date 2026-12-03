import { useState } from 'react'
import { Link } from 'react-router-dom'
import { PostCard } from '@/components/cards'
import { BLOG_CATEGORIES, FEATURED_POST, POSTS } from '@/data/posts'
import { subscribeNewsletter } from '@/services/newsletterService'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import styles from './BlogPage.module.css'

function FeaturedPost({ post }) {
  return (
    <article className={styles.featured}>
      <div className={styles.featuredMedia}>
        <img src={post.image} alt="" />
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
  const [error, setError] = useState('')

  async function onSubmit(event) {
    event.preventDefault()
    setError('')

    if (!/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(email)) {
      setError('Introduce un email válido.')
      return
    }

    setStatus('loading')

    try {
      await subscribeNewsletter(email)
      setStatus('success')
      setEmail('')
    } catch (requestError) {
      setStatus('error')
      setError(requestError.message)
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

        <form className={styles.newsletterForm} onSubmit={onSubmit} noValidate>
          <label className="sr-only" htmlFor="newsletter-email">
            Email
          </label>
          <input
            id="newsletter-email"
            type="email"
            name="email"
            placeholder="tu@email.com"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            aria-invalid={error ? 'true' : undefined}
            aria-describedby={error ? 'newsletter-error' : undefined}
            className={styles.newsletterInput}
          />
          <button type="submit" className={styles.newsletterButton} disabled={status === 'loading'}>
            {status === 'loading' ? 'Enviando…' : 'Suscribirme'}
          </button>
          {error && (
            <p id="newsletter-error" className={styles.newsletterError} role="alert">
              {error}
            </p>
          )}
          {status === 'success' && (
            <p className={styles.newsletterSuccess} role="status">
              Listo. Vas a recibir la próxima nota.
            </p>
          )}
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
  const posts = POSTS.filter((post) => post.slug !== FEATURED_POST.slug)
  const visible = category === 'Todos' ? posts : posts.filter((post) => post.category === category)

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
            {BLOG_CATEGORIES.map((item) => (
              <button
                key={item}
                type="button"
                className={`${styles.filter} ${category === item ? styles.filterActive : ''}`}
                aria-pressed={category === item}
                onClick={() => setCategory(item)}
              >
                {item}
              </button>
            ))}
          </div>
        </div>
      </section>

      <section className={`section blueprint-grid ${styles.featuredSection}`}>
        <div className="container">
          <p className={styles.sectionLabel}>Destacado</p>
          <FeaturedPost post={FEATURED_POST} />
        </div>
      </section>

      <section className={`section blueprint-grid ${styles.gridSection}`}>
        <div className="container">
          <p className={styles.sectionLabel}>Últimos artículos</p>
          {visible.length ? (
            <div className={styles.grid}>
              {visible.map((post) => (
                <PostCard key={post.slug} post={post} />
              ))}
            </div>
          ) : (
            <p className={styles.empty}>Todavía no hay artículos en esta categoría.</p>
          )}
        </div>
      </section>

      <Newsletter />
    </>
  )
}
