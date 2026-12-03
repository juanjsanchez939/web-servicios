import { Link, useParams } from 'react-router-dom'
import { Breadcrumbs, Button, SectionHeading } from '@/components/ui'
import { PostCard } from '@/components/cards'
import CTABand from '@/components/sections/CTABand/CTABand'
import { getPostBySlug, getRelatedPosts } from '@/data/posts'
import { getMemberBySlug } from '@/data/team'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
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

export default function ArticlePage() {
  const { slug } = useParams()
  const post = getPostBySlug(slug)
  const author = post ? getMemberBySlug(post.author) : null

  useDocumentTitle(post ? post.title : 'Artículo no encontrado', post?.excerpt)

  if (!post) {
    return (
      <section className={`section ${styles.notFound}`}>
        <div className="container">
          <h1 className="type-h1">Artículo no encontrado</h1>
          <p className={styles.notFoundText}>
            El artículo que buscas no existe o cambió de enlace.
          </p>
          <Button href="/blog">Ver blog</Button>
        </div>
      </section>
    )
  }

  const related = getRelatedPosts(post.slug, 3)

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

          <div className={styles.author}>
            <img src={author?.image ?? '/images/team.png'} alt="" />
            <div>
              <p className={styles.authorName}>{author?.name ?? 'Equipo Stack-Five'}</p>
              <p className={styles.authorMeta}>
                {author?.role ?? 'Estudio de producto'} · {post.date}
              </p>
            </div>
          </div>
        </header>

        <div className="container">
          <div className={styles.cover}>
            <img src={post.image} alt="" />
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

      <section className={`section blueprint-grid ${styles.related}`}>
        <div className="container">
          <SectionHeading eyebrow="Seguí leyendo" title="Artículos relacionados" />
          <div className={styles.relatedGrid}>
            {related.map((item) => (
              <PostCard key={item.slug} post={item} />
            ))}
          </div>
        </div>
      </section>

      <CTABand
        title="¿Estás construyendo algo parecido?"
        description="Cuéntanos el problema y te decimos cómo lo encararíamos."
      />
    </>
  )
}
