import { Link } from 'react-router-dom'
import { Reveal, SectionHeading } from '@/components/ui'
import TeamCard from '@/components/cards/TeamCard/TeamCard'
import { TEAM } from '@/data/team'
import styles from './TeamPreviewSection.module.css'

export default function TeamPreviewSection() {
  return (
    <section className={`section blueprint-grid ${styles.section}`} id="equipo">
      <div className="container">
        <Reveal>
          <div className={styles.head}>
            <SectionHeading
              eyebrow="Equipo"
              title="Cinco personas, todo el stack"
              description="Un equipo senior, sin capas intermedias. Cada perfil cubre una parte del producto."
            />
            <Link className={styles.more} to="/equipo">
              Conoce al equipo
            </Link>
          </div>
        </Reveal>

        <div className={styles.grid}>
          {TEAM.map((member, index) => (
            <Reveal key={member.slug} delay={index * 60} className={styles.cell}>
              <TeamCard member={member} />
            </Reveal>
          ))}
        </div>
      </div>
    </section>
  )
}
