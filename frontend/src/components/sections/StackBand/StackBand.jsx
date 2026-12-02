import { Reveal, TechPill } from '@/components/ui'
import { TECH_STACK } from '@/data/stack'
import styles from './StackBand.module.css'

/**
 * Banda de stack con iconos de marca.
 * @param {{items?: Array<{name:string, icon?:string}>}} props
 */
export default function StackBand({ items = TECH_STACK }) {
  return (
    <section className={styles.band} aria-label="Stack tecnológico">
      <div className={`container ${styles.inner}`}>
        <span className={styles.label}>stack / herramientas</span>
        <Reveal as="ul" className={styles.list}>
          {items.map((item) => (
            <li key={item.name} className={styles.item}>
              <TechPill name={item.name} icon={item.icon} tone="dark" />
            </li>
          ))}
        </Reveal>
      </div>
    </section>
  )
}
