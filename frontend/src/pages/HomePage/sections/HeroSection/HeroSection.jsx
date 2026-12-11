import { Button, MatrixRain, TypingText } from '@/components/ui'
import HeroConsole from './HeroConsole'
import styles from './HeroSection.module.css'

export default function HeroSection() {
  return (
    <section className={`${styles.hero} noise`}>
      <MatrixRain />
      <span className={styles.grid} aria-hidden="true" />
      <span className={styles.glow} aria-hidden="true" />
      <span className={styles.aurora} aria-hidden="true" />

      <div className={`container ${styles.inner}`}>
        <div className={styles.copy}>
          <p className={styles.eyebrow}>
            <span className={styles.status} aria-hidden="true" />
            <TypingText text="~/stack-five $ estado: disponible" speed={40} delay={300} />
          </p>

          <h1 className={`type-display ${styles.title}`} data-text="Software que aguanta producción.">
            Software que{' '}
            <br />
            aguanta producción.
          </h1>

          <p className={styles.subtitle}>
            Cinco especialistas en producto, frontend, backend, DevOps e IA. Construimos y
            desplegamos software que no se cae.
          </p>

          <div className={styles.actions}>
            <Button href="/contacto">Hablemos de tu proyecto</Button>
            <Button href="/servicios" variant="secondary" onDark>
              Ver servicios
            </Button>
          </div>
        </div>

        <div className={styles.consoleWrap}>
          <span className={styles.consoleLabel} aria-hidden="true">
            production / deploy
          </span>
          <HeroConsole />
        </div>
      </div>
    </section>
  )
}
