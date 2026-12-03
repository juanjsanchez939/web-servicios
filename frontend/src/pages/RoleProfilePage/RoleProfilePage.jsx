import { Link, useParams } from 'react-router-dom'
import { Breadcrumbs, Button, SectionHeading } from '@/components/ui'
import CTABand from '@/components/sections/CTABand/CTABand'
import { CheckIcon } from '@/assets/icons'
import { getMemberBySlug } from '@/data/team'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import styles from './RoleProfilePage.module.css'

export default function RoleProfilePage() {
  const { rol } = useParams()
  const member = getMemberBySlug(rol)

  useDocumentTitle(member ? member.name : 'Perfil no encontrado', member?.bio)

  if (!member) {
    return (
      <section className={`section ${styles.notFound}`}>
        <div className="container">
          <h1 className="type-h1">Perfil no encontrado</h1>
          <p className={styles.notFoundText}>
            La persona que buscas no está en el equipo o cambió de enlace.
          </p>
          <Button href="/equipo">Ver equipo</Button>
        </div>
      </section>
    )
  }

  return (
    <>
      <section className={`blueprint-grid ${styles.hero}`}>
        <div className="container">
          <Breadcrumbs
            items={[
              { label: 'Inicio', href: '/' },
              { label: 'Equipo', href: '/equipo' },
              { label: member.name },
            ]}
          />

          <div className={styles.heroGrid}>
            <div className={styles.copy}>
              <p className={styles.eyebrow}>Equipo · {member.shortRole}</p>
              <h1 className={`type-display ${styles.title}`}>{member.name}</h1>
              <p className={styles.role}>{member.role}</p>
              <p className={styles.bio}>{member.bio}</p>
              <div className={styles.actions}>
                <Button href="/contacto">Hablemos</Button>
                <Button href="/equipo" variant="secondary">
                  Ver equipo
                </Button>
              </div>
            </div>

            <div className={styles.visual}>
              <img src={member.image} alt={`Ilustración de ${member.name}`} />
            </div>
          </div>
        </div>
      </section>

      <section className={`section blueprint-grid ${styles.details}`}>
        <div className="container">
          <SectionHeading eyebrow="Perfil" title="Qué aporta al equipo" />
          <div className={styles.detailsGrid}>
            <div className={styles.column}>
              <h3 className={styles.columnTitle}>Habilidades</h3>
              <ul className={styles.pills}>
                {member.skills.map((skill) => (
                  <li key={skill} className={styles.pill}>
                    {skill}
                  </li>
                ))}
              </ul>

              <h3 className={styles.columnTitle}>Herramientas</h3>
              <ul className={styles.pills}>
                {member.tools.map((tool) => (
                  <li key={tool} className={styles.pill}>
                    {tool}
                  </li>
                ))}
              </ul>
            </div>

            <div className={styles.column}>
              <h3 className={styles.columnTitle}>Aportes</h3>
              <ul className={styles.contributions}>
                {member.contributions.map((contribution) => (
                  <li key={contribution} className={styles.contribution}>
                    <span className={styles.check} aria-hidden="true">
                      <CheckIcon size={15} />
                    </span>
                    {contribution}
                  </li>
                ))}
              </ul>
            </div>
          </div>

          <p className={styles.back}>
            <Link to="/equipo">← Volver al equipo</Link>
          </p>
        </div>
      </section>

      <CTABand
        title={`¿Sumamos a ${member.name.split(' ')[0]} a tu equipo?`}
        description="Cuéntanos qué necesitas y te conectamos con el perfil adecuado."
      />
    </>
  )
}
