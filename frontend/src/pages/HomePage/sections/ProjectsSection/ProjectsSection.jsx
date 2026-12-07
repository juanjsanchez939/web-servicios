import { Reveal, SectionHeading } from '@/components/ui'
import ProjectCard from '@/components/cards/ProjectCard/ProjectCard'
import { useApiRequest } from '@/hooks/useApiRequest'
import { listProjects } from '@/services/projectsService'
import styles from './ProjectsSection.module.css'

export default function ProjectsSection() {
  const { data: projects, error, loading } = useApiRequest(listProjects)
  const count = projects?.length ?? 0

  return (
    <section className={`section ${styles.section} noise`} id="proyectos">
      <div className="container">
        <Reveal>
          <div className={styles.head}>
            <SectionHeading
              tone="dark"
              eyebrow="Proyectos"
              title="Proyectos del equipo"
              description="Solo publicamos casos con autorización del cliente y datos verificables."
            />
            {count > 0 && (
              <span className={styles.note}>{count} {count === 1 ? 'proyecto' : 'proyectos'}</span>
            )}
          </div>
        </Reveal>

        {loading && <p className={styles.status}>Cargando proyectos…</p>}
        <p role="status" className={error || projects?.length === 0 ? styles.status : 'sr-only'}>
          {error && 'No pudimos cargar los proyectos.'}
          {projects?.length === 0 && 'Todavía no hay proyectos disponibles.'}
        </p>
        <div className={styles.grid} aria-busy={loading}>
          {projects?.map((project, index) => (
            <Reveal key={project.slug ?? project.title} delay={index * 70} className={styles.cell}>
              <ProjectCard project={project} tone="dark" />
            </Reveal>
          ))}
        </div>
      </div>
    </section>
  )
}
