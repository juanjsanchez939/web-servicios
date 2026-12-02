import { Link } from 'react-router-dom'
import { SectionHeading } from '@/components/ui'
import TeamCard from '@/components/cards/TeamCard/TeamCard'
import { TEAM } from '@/data/team'
import styles from './TeamPreviewSection.module.css'

export default function TeamPreviewSection() {
  return (
    <section className={`section ${styles.section}`} id="equipo">
      <div className="container">
        <div className={styles.head}>
          <SectionHeading
            eyebrow="Equipo"
            title="Cinco personas, todo el stack"
            description="Un equipo senior, sin capas intermedias. Cada perfil cubre una parte del producto y la conecta con las demás."
          />
          <Link className={styles.more} to="/equipo">
            Conoce al equipo
          </Link>
        </div>

        <div className={styles.grid}>
          {TEAM.map((member) => (
            <TeamCard key={member.slug} member={member} />
          ))}
        </div>
      </div>
    </section>
  )
}
