import { Badge } from '@/components/ui'
import styles from './ProjectCard.module.css'

/**
 * Tarjeta de proyecto con los detalles disponibles.
 * @param {{project: {title:string, description?:string, status?:string, summary?:string, client?:string, result?:string, image?:string, stack?:string[]}, tone?: 'light'|'dark'}} props
 */
export default function ProjectCard({ project, tone = 'light' }) {
  const summary = project.summary ?? project.description
  const status = project.status ?? (project.summary || project.result ? null : 'Próximamente')

  return (
    <article className={`${styles.card} ${tone === 'dark' ? styles.dark : ''}`}>
      <div className={styles.thumb} aria-hidden="true">
        {project.image ? (
          <img className={styles.image} src={project.image} alt="" loading="lazy" />
        ) : (
          <>
            <span className={styles.glare} />
            <span className={styles.code}>&lt;/&gt;</span>
          </>
        )}
      </div>
      <div className={styles.body}>
        {status && (tone === 'dark'
          ? <span className={styles.badgeDark}>{status}</span>
          : <Badge tone="neutral">{status}</Badge>)}
        <h3 className={styles.title}>{project.title}</h3>
        {project.client && <p className={styles.description}>{project.client}</p>}
        {summary && <p className={styles.description}>{summary}</p>}
        {project.result && <p className={styles.description}>{project.result}</p>}
        {project.stack?.length > 0 && (
          <ul className={styles.stack} aria-label="Tecnologías">
            {project.stack.map((tech) => <li key={tech}><Badge tone="neutral">{tech}</Badge></li>)}
          </ul>
        )}
      </div>
    </article>
  )
}
