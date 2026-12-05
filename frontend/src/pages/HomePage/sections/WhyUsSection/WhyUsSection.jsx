import { CheckIcon } from '@/assets/icons'
import { Reveal, SectionHeading } from '@/components/ui'
import styles from './WhyUsSection.module.css'

const REASONS = [
  {
    title: 'Trato directo',
    text: 'Hablas siempre con quien está en el código.',
  },
  {
    title: 'Perfil híbrido',
    text: 'Frontend, backend, infraestructura e IA en el mismo equipo.',
  },
  {
    title: 'Entrega completa',
    text: 'Del descubrimiento al despliegue y el soporte.',
  },
]

const STATS = [
  { value: '5', label: 'especialistas' },
  { value: '1', label: 'equipo' },
  { value: '4', label: 'disciplinas' },
  { value: '0', label: 'traspasos' },
]

export default function WhyUsSection() {
  return (
    <section className={`section ${styles.section}`} id="por-que">
      <div className={`container ${styles.inner}`}>
        <Reveal variant="left" className={styles.copy}>
          <SectionHeading
            eyebrow="Por qué Stack-Five"
            title="Un equipo pequeño que responde por lo que construye"
            description="Sin capas ni traspasos: las cinco personas que diseñan tu producto son las que lo programan y lo despliegan."
          />

          <ul className={styles.reasons}>
            {REASONS.map((reason) => (
              <li key={reason.title} className={styles.reason}>
                <span className={styles.check} aria-hidden="true">
                  <CheckIcon size={16} />
                </span>
                <div>
                  <h3 className={styles.reasonTitle}>{reason.title}</h3>
                  <p className={styles.reasonText}>{reason.text}</p>
                </div>
              </li>
            ))}
          </ul>
        </Reveal>

        <Reveal variant="right" delay={120} className={styles.panel}>
          <p className={styles.panelLabel}>Stack-Five / Equipo</p>
          <dl className={styles.stats}>
            {STATS.map((stat) => (
              <div key={stat.label} className={styles.stat}>
                <dt className={styles.statLabel}>{stat.label}</dt>
                <dd className={styles.statValue}>{stat.value}</dd>
              </div>
            ))}
          </dl>
        </Reveal>
      </div>
    </section>
  )
}
