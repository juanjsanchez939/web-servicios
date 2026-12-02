import { SectionHeading } from '@/components/ui'
import TeamCard from '@/components/cards/TeamCard/TeamCard'
import CTABand from '@/components/sections/CTABand/CTABand'
import { CheckIcon } from '@/assets/icons'
import { TEAM } from '@/data/team'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import styles from './TeamPage.module.css'

const PRINCIPLES = [
  {
    title: 'Criterio técnico',
    text: 'Decisiones de ingeniería tomadas por las personas que las van a mantener.',
  },
  {
    title: 'Transparencia',
    text: 'Alcance, plazos y costos visibles desde el inicio del proyecto.',
  },
  {
    title: 'Continuidad',
    text: 'El conocimiento queda en el equipo y documentado, no en una sola persona.',
  },
]

const TEAM_STACK = [
  'React',
  'TypeScript',
  '.NET',
  'C#',
  'Docker',
  'PostgreSQL',
  'Azure',
  'OpenAI',
  'Google Workspace',
]

export default function TeamPage() {
  useDocumentTitle(
    'Equipo',
    'Cinco especialistas en frontend, backend, DevOps, full-stack e IA, y gestión de producto.',
  )

  return (
    <>
      <section className={styles.hero}>
        <span className={styles.glow} aria-hidden="true" />
        <div className={`container ${styles.heroInner}`}>
          <p className={styles.eyebrow}>Equipo</p>
          <h1 className={`type-display ${styles.title}`}>Cinco especialistas, un solo equipo</h1>
          <p className={styles.subtitle}>
            Sin intermediarios: quien diseña la solución es quien la programa y quien la despliega.
          </p>
        </div>
      </section>

      <div className={styles.band}>
        <img src="/images/team.png" alt="Ilustración del equipo trabajando en un producto digital" />
      </div>

      <section className={`section ${styles.method}`}>
        <div className={`container ${styles.methodGrid}`}>
          <div className={styles.copy}>
            <SectionHeading
              eyebrow="Cómo trabajamos"
              title="Un equipo pequeño, con criterio y sin capas"
              description="Stack-Five nace de la idea de que un producto digital no necesita una estructura enorme: necesita cinco personas que sepan qué hacen y hablen entre ellas."
            />
            <p className={styles.paragraph}>
              Trabajamos con alcance claro, entregas semanales y decisiones documentadas. Si algo no
              encaja, lo decimos antes de facturarlo.
            </p>
          </div>

          <ul className={styles.principles}>
            {PRINCIPLES.map((principle) => (
              <li key={principle.title} className={styles.principle}>
                <span className={styles.check} aria-hidden="true">
                  <CheckIcon size={15} />
                </span>
                <div>
                  <h3 className={styles.principleTitle}>{principle.title}</h3>
                  <p className={styles.principleText}>{principle.text}</p>
                </div>
              </li>
            ))}
          </ul>
        </div>
      </section>

      <section className={`section ${styles.people}`}>
        <div className="container">
          <SectionHeading eyebrow="Personas" title="Quién está detrás" />
          <div className={styles.grid}>
            {TEAM.map((member) => (
              <TeamCard key={member.slug} member={member} />
            ))}
          </div>
        </div>
      </section>

      <section className={styles.stackSection}>
        <div className="container">
          <p className={styles.stackLabel}>Stack del equipo</p>
          <ul className={styles.stackList}>
            {TEAM_STACK.map((tech) => (
              <li key={tech} className={styles.stackPill}>
                {tech}
              </li>
            ))}
          </ul>
        </div>
      </section>

      <div className={styles.ctaWrap}>
        <CTABand
          title="Tu producto en manos de cinco personas"
          description="Un equipo senior, sin capas intermedias. Contanos qué necesitás."
          primary={{ label: 'Hablemos', href: '/contacto' }}
        />
      </div>
    </>
  )
}
