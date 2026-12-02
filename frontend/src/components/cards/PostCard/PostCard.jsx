import { Link } from 'react-router-dom'
import { Badge } from '@/components/ui'
import styles from './PostCard.module.css'

/**
 * Card de artículo del blog.
 * @param {{post: {slug:string, title:string, excerpt:string, category:string, date:string, readTime:string, image:string}}} props
 */
export default function PostCard({ post }) {
  return (
    <article className={styles.card}>
      <div className={styles.media}>
        <img src={post.image} alt="" loading="lazy" />
      </div>
      <div className={styles.body}>
        <div className={styles.meta}>
          <Badge tone="primaryDark">{post.category}</Badge>
          <span className={styles.metaText}>
            {post.date} · {post.readTime}
          </span>
        </div>
        <h3 className={styles.title}>
          <Link className={styles.link} to={`/blog/${post.slug}`}>
            {post.title}
          </Link>
        </h3>
        <p className={styles.excerpt}>{post.excerpt}</p>
      </div>
    </article>
  )
}
