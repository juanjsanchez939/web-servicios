import { Button } from '@/components/ui'
import HeroConsole from './HeroConsole'
import styles from './HeroSection.module.css'

export default function HeroSection() {
  return (
    <section className={`${styles.hero} noise`}>
      <span className={styles.grid} aria-hidden="true" />
      <span className={styles.glow} aria-hidden="true" />
      <span className={styles.aurora} aria-hidden="true" />

      <div className={`container ${styles.inner}`}>
        <div className={styles.copy}>
          <p className={styles.eyebrow}>
            <span className={styles.status} aria-hidden="true" />
            ~/stack-five $ estado: disponible
          </p>

          <h1 className={`type-display ${styles.title}`}>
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

          <p className={styles.stack}>
            <span className={styles.stackLabel}>stack</span>
            React · TypeScript · .NET · Docker · PostgreSQL · IA
          </p>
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
