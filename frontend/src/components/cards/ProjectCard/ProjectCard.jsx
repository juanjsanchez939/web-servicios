import { Badge } from '@/components/ui'
import styles from './ProjectCard.module.css'

/**
 * Hueco de proyecto con estado "Próximamente" (sin datos inventados).
 * @param {{project: {title:string, description?:string, status?:string}}} props
 */
export default function ProjectCard({ project }) {
  return (
    <article className={styles.card}>
      <div className={styles.thumb} aria-hidden="true">
        <span className={styles.glare} />
        <span className={styles.code}>&lt;/&gt;</span>
      </div>
      <div className={styles.body}>
        <Badge tone="neutral">{project.status ?? 'Próximamente'}</Badge>
        <h3 className={styles.title}>{project.title}</h3>
        {project.description && <p className={styles.description}>{project.description}</p>}
      </div>
    </article>
  )
}
