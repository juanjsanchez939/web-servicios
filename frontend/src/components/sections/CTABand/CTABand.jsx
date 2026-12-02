import { Button } from '@/components/ui'
import styles from './CTABand.module.css'

/**
 * Banda de llamada a la acción con degradado de marca.
 * @param {Object} props
 * @param {string} props.title
 * @param {string} [props.description]
 * @param {{label:string, href:string}} [props.primary]
 */
export default function CTABand({
  title = 'Construimos algo juntos',
  description = 'Contanos qué necesitás y te respondemos con un siguiente paso concreto.',
  primary = { label: 'Hablemos de tu proyecto', href: '/contacto' },
}) {
  return (
    <section className={styles.wrap}>
      <div className="container">
        <div className={styles.band}>
          <div className={styles.copy}>
            <h2 className={`type-h2 ${styles.title}`}>{title}</h2>
            <p className={styles.description}>{description}</p>
          </div>
          <Button href={primary.href} variant="secondary" className={styles.cta}>
            {primary.label}
          </Button>
        </div>
      </div>
    </section>
  )
}
