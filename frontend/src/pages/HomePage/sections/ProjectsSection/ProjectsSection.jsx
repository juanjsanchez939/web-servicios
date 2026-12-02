import { SectionHeading } from '@/components/ui'
import ProjectCard from '@/components/cards/ProjectCard/ProjectCard'
import { PROJECTS } from '@/data/projects'
import styles from './ProjectsSection.module.css'

export default function ProjectsSection() {
  return (
    <section className={`section ${styles.section}`} id="proyectos">
      <div className="container">
        <div className={styles.head}>
          <SectionHeading
            tone="dark"
            eyebrow="Proyectos"
            title="Casos reales, en preparación"
            description="No publicamos métricas que no podamos respaldar. Cuando un cliente autorice su caso, vas a encontrar acá el alcance y las decisiones."
          />
          <span className={styles.note}>5 casos en preparación</span>
        </div>

        <div className={styles.grid}>
          {PROJECTS.map((project) => (
            <ProjectCard key={project.title} project={project} tone="dark" />
          ))}
        </div>
      </div>
    </section>
  )
}
