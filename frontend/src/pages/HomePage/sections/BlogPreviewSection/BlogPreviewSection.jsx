import { Link } from 'react-router-dom'
import { Reveal, SectionHeading } from '@/components/ui'
import PostCard from '@/components/cards/PostCard/PostCard'
import { useBlogRequest } from '@/hooks/useBlogRequest'
import { listPosts } from '@/services/postsService'
import styles from './BlogPreviewSection.module.css'

const loadLatest = (signal) => listPosts({ pageSize: 3 }, signal)

export default function BlogPreviewSection() {
  const { data, error, loading } = useBlogRequest(loadLatest)
  const latest = data?.items ?? []

  return (
    <section className={`section ${styles.section}`} id="blog">
      <div className="container">
        <Reveal>
          <div className={styles.head}>
            <SectionHeading
              tone="dark"
              eyebrow="Blog"
              title="Notas desde el código"
              description="Lo que aprendemos construyendo, sin recetas mágicas."
            />
            <Link className={styles.more} to="/blog">
              Ver blog
            </Link>
          </div>
        </Reveal>

        <div aria-busy={loading}>
          {loading && <p className={styles.status}>Cargando artículos…</p>}
          {!error && !loading && latest.length === 0 && (
            <p className={styles.status}>Todavía no hay artículos publicados.</p>
          )}
          <div className={styles.grid}>
            {latest.map((post, index) => (
              <Reveal key={post.slug} delay={index * 70} className={styles.cell}>
                <PostCard post={post} />
              </Reveal>
            ))}
          </div>
        </div>
        <p role="status" className={error ? styles.status : 'sr-only'}>
          {error && 'No pudimos cargar los artículos.'}
        </p>
      </div>
    </section>
  )
}
