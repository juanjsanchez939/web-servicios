import { Button } from '@/components/ui'
import styles from './HeroSection.module.css'

const HERO_CHIPS = ['React', 'TypeScript', '.NET', 'Docker', 'PostgreSQL', 'IA']

export default function HeroSection() {
  return (
    <section className={`${styles.hero} noise`}>
      <span className={styles.glow} aria-hidden="true" />
      <span className={styles.aurora} aria-hidden="true" />
      <span className={styles.dots} aria-hidden="true" />

      <div className={`container ${styles.inner}`}>
        <div className={styles.copy}>
          <p className={styles.eyebrow}>
            <span className={styles.status} aria-hidden="true" />
            Estudio de producto · 5 especialistas
          </p>

          <h1 className={`type-display ${styles.title}`}>
            Software a medida,
            <br />
            del frontend al despliegue.
          </h1>

          <p className={styles.subtitle}>
            Cinco especialistas en React, .NET, DevOps e IA. Diseñamos, construimos y desplegamos
            software que aguanta producción.
          </p>

          <div className={styles.actions}>
            <Button href="/contacto">Hablemos de tu proyecto</Button>
            <Button href="/servicios" variant="secondary" onDark>
              Ver servicios
            </Button>
          </div>

          <ul className={styles.chips} aria-label="Tecnologías principales">
            {HERO_CHIPS.map((chip) => (
              <li key={chip} className={styles.chip}>
                {chip}
              </li>
            ))}
          </ul>
        </div>

        <div className={styles.visual}>
          <img
            src="/images/hero-studio.png"
            alt="Ilustración isométrica de un estudio de software con servicios conectados"
            width="1024"
            height="768"
          />
        </div>
      </div>
    </section>
  )
}
