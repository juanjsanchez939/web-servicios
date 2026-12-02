import { Reveal, SectionHeading } from '@/components/ui'
import ProjectCard from '@/components/cards/ProjectCard/ProjectCard'
import { PROJECTS } from '@/data/projects'
import styles from './ProjectsSection.module.css'

export default function ProjectsSection() {
  return (
    <section className={`section ${styles.section} noise`} id="proyectos">
      <div className="container">
        <Reveal>
          <div className={styles.head}>
            <SectionHeading
              tone="dark"
              eyebrow="Proyectos"
              title="Casos reales, en preparación"
              description="Solo publicamos casos con autorización del cliente y datos verificables."
            />
            <span className={styles.note}>5 casos en preparación</span>
          </div>
        </Reveal>

        <div className={styles.grid}>
          {PROJECTS.map((project, index) => (
            <Reveal key={project.title} delay={index * 70} className={styles.cell}>
              <ProjectCard project={project} tone="dark" />
            </Reveal>
          ))}
        </div>
      </div>
    </section>
  )
}
