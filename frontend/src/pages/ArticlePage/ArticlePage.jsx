import { useCallback } from 'react'
import { Link, useParams } from 'react-router-dom'
import { Breadcrumbs, Button, ResponsiveImage, SectionHeading } from '@/components/ui'
import { PostCard } from '@/components/cards'
import CTABand from '@/components/sections/CTABand/CTABand'
import { useApiRequest } from '@/hooks/useApiRequest'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import { ApiError } from '@/services/apiClient'
import { readPost } from '@/services/postsService'
import { readTeamMember } from '@/services/teamService'
import styles from './ArticlePage.module.css'

function Block({ block }) {
  switch (block.type) {
    case 'h2':
      return <h2 className={styles.h2}>{block.text}</h2>
    case 'h3':
      return <h3 className={styles.h3}>{block.text}</h3>
    case 'quote':
      return <blockquote className={styles.quote}>{block.text}</blockquote>
    case 'ul':
      return (
        <ul className={styles.list}>
          {block.items.map((item) => (
            <li key={item}>{item}</li>
          ))}
        </ul>
      )
    case 'code':
      return (
        <pre className={styles.code}>
          <code>{block.text}</code>
        </pre>
      )
    default:
      return <p className={styles.p}>{block.text}</p>
  }
}

function ArticleAuthor({ slug, date }) {
  const loadAuthor = useCallback((signal) => readTeamMember(slug, signal), [slug])
  const { data: author } = useApiRequest(loadAuthor)

  return (
    <div className={styles.author}>
      <ResponsiveImage src={author?.image ?? '/images/team.png'} alt="" />
      <div>
        <p className={styles.authorName}>{author?.name ?? 'Equipo Stack-Five'}</p>
        <p className={styles.authorMeta}>{author?.role ?? 'Estudio de producto'} · {date}</p>
      </div>
    </div>
  )
}

export default function ArticlePage() {
  const { slug } = useParams()
  const loadArticle = useCallback((signal) => readPost(slug, signal), [slug])
  const { data: post, error, loading } = useApiRequest(loadArticle)
  const missing = error instanceof ApiError && error.status === 404
  const title = post?.title ?? (missing ? 'Artículo no encontrado' : 'Artículo del blog')

  useDocumentTitle(title, post?.excerpt)

  if (!post) {
    return (
      <section className={`section ${styles.notFound}`}>
        <div className="container">
          <h1 className="type-h1">{title}</h1>
          {loading && <p className={styles.notFoundText}>Cargando artículo…</p>}
          <p role="status" className={error ? styles.notFoundText : 'sr-only'}>
            {missing && 'El artículo que buscas no existe o cambió de enlace.'}
            {error && !missing && 'No pudimos cargar el artículo. Intenta de nuevo más tarde.'}
          </p>
          <Button href="/blog">Ver blog</Button>
        </div>
      </section>
    )
  }

  return (
    <>
      <article>
        <header className={`container ${styles.header}`}>
          <Breadcrumbs
            tone="dark"
            items={[
              { label: 'Inicio', href: '/' },
              { label: 'Blog', href: '/blog' },
              { label: post.title },
            ]}
          />

          <p className={styles.meta}>
            {post.category} · {post.readTime}
          </p>
          <h1 className={`type-h1 ${styles.title}`}>{post.title}</h1>
          <p className={styles.excerpt}>{post.excerpt}</p>

          <ArticleAuthor slug={post.author} date={post.date} />
        </header>

        <div className="container">
          <div className={styles.cover}>
            <ResponsiveImage src={post.image} alt="" />
          </div>
        </div>

        <div className={`container blueprint-grid ${styles.bodyWrap}`}>
          <div className={styles.body}>
            {post.body.map((block, index) => (
              <Block key={`${block.type}-${index}`} block={block} />
            ))}

            <p className={styles.back}>
              <Link to="/blog">← Volver al blog</Link>
            </p>
          </div>
        </div>
      </article>

      {post.related.length > 0 && (
        <section className={`section blueprint-grid ${styles.related}`}>
          <div className="container">
            <SectionHeading eyebrow="Seguí leyendo" title="Artículos relacionados" />
            <div className={styles.relatedGrid}>
              {post.related.map((item) => (
                <PostCard key={item.slug} post={item} />
              ))}
            </div>
          </div>
        </section>
      )}

      <CTABand
        title="¿Estás construyendo algo parecido?"
        description="Cuéntanos el problema y te decimos cómo lo encararíamos."
      />
    </>
  )
}
