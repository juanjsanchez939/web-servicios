import { Link } from 'react-router-dom'
import { Reveal, SectionHeading } from '@/components/ui'
import TeamCard from '@/components/cards/TeamCard/TeamCard'
import { useApiRequest } from '@/hooks/useApiRequest'
import { listTeam } from '@/services/teamService'
import styles from './TeamPreviewSection.module.css'

export default function TeamPreviewSection() {
  const { data: members, error, loading } = useApiRequest(listTeam)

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

        {loading && <p>Cargando perfiles…</p>}
        <p role="status" className={error || members?.length === 0 ? undefined : 'sr-only'}>
          {error && 'No pudimos cargar los perfiles.'}
          {members?.length === 0 && 'Todavía no hay perfiles disponibles.'}
        </p>
        <div className={styles.grid} aria-busy={loading}>
          {members?.map((member, index) => (
            <Reveal key={member.slug} delay={index * 60} className={styles.cell}>
              <TeamCard member={member} />
            </Reveal>
          ))}
        </div>
      </div>
    </section>
  )
}
