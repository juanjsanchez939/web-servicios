import styles from './StackBand.module.css'

const DEFAULT_TECH = ['React', 'TypeScript', '.NET', 'Docker', 'PostgreSQL', 'Azure', 'IA']

/**
 * Banda de tecnologías con pills.
 * @param {{items?: string[]}} props
 */
export default function StackBand({ items = DEFAULT_TECH }) {
  return (
    <section className={styles.band} aria-label="Stack tecnológico">
      <div className="container">
        <ul className={styles.list}>
          {items.map((item) => (
            <li key={item} className={styles.pill}>
              <span className={styles.dot} data-tech={item.toLowerCase()} aria-hidden="true" />
              {item}
            </li>
          ))}
        </ul>
      </div>
    </section>
  )
}
