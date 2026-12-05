import { Badge } from '@/components/ui'
import styles from './ProjectCard.module.css'

/**
 * Hueco de proyecto con estado "Próximamente" (sin datos inventados).
 * @param {{project: {title:string, description?:string, status?:string}, tone?: 'light'|'dark'}} props
 */
export default function ProjectCard({ project, tone = 'light' }) {
  const status = project.status ?? 'Próximamente'

  return (
    <article className={`${styles.card} ${tone === 'dark' ? styles.dark : ''}`}>
      <div className={styles.thumb} aria-hidden="true">
        <span className={styles.glare} />
        <span className={styles.code}>&lt;/&gt;</span>
      </div>
      <div className={styles.body}>
        {tone === 'dark' ? (
          <span className={styles.badgeDark}>{status}</span>
        ) : (
          <Badge tone="neutral">{status}</Badge>
        )}
        <h3 className={styles.title}>{project.title}</h3>
        {project.description && <p className={styles.description}>{project.description}</p>}
      </div>
    </article>
  )
}
