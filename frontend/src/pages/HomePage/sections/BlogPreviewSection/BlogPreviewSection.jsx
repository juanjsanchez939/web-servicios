import { Link } from 'react-router-dom'
import { Reveal, SectionHeading } from '@/components/ui'
import PostCard from '@/components/cards/PostCard/PostCard'
import { POSTS } from '@/data/posts'
import styles from './BlogPreviewSection.module.css'

export default function BlogPreviewSection() {
  const latest = POSTS.slice(0, 3)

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

        <div className={styles.grid}>
          {latest.map((post, index) => (
            <Reveal key={post.slug} delay={index * 70} className={styles.cell}>
              <PostCard post={post} />
            </Reveal>
          ))}
        </div>
      </div>
    </section>
  )
}
