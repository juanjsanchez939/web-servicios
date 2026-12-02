import { Link } from 'react-router-dom'
import { SectionHeading } from '@/components/ui'
import PostCard from '@/components/cards/PostCard/PostCard'
import { POSTS } from '@/data/posts'
import styles from './BlogPreviewSection.module.css'

export default function BlogPreviewSection() {
  const latest = POSTS.slice(0, 3)

  return (
    <section className={`section ${styles.section}`} id="blog">
      <div className="container">
        <div className={styles.head}>
          <SectionHeading
            eyebrow="Blog"
            title="Notas desde el código"
            description="Lo que aprendemos construyendo, sin recetas mágicas ni titulares vacíos."
          />
          <Link className={styles.more} to="/blog">
            Ver blog
          </Link>
        </div>

        <div className={styles.grid}>
          {latest.map((post) => (
            <PostCard key={post.slug} post={post} />
          ))}
        </div>
      </div>
    </section>
  )
}
