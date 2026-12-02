import { Link } from 'react-router-dom'
import styles from './Breadcrumbs.module.css'

/**
 * Migas de pan.
 * @param {Object} props
 * @param {Array<{label:string, href?:string}>} props.items
 * @param {'light'|'dark'} [props.tone='light']
 */
export default function Breadcrumbs({ items, tone = 'light' }) {
  return (
    <nav aria-label="Migas de pan" className={`${styles.nav} ${styles[tone]}`}>
      <ol className={styles.list}>
        {items.map((item, index) => {
          const isLast = index === items.length - 1
          return (
            <li key={`${item.label}-${index}`} className={styles.item}>
              {item.href && !isLast ? (
                <Link to={item.href} className={styles.link}>
                  {item.label}
                </Link>
              ) : (
                <span aria-current={isLast ? 'page' : undefined} className={styles.current}>
                  {item.label}
                </span>
              )}
              {!isLast && (
                <span className={styles.separator} aria-hidden="true">
                  /
                </span>
              )}
            </li>
          )
        })}
      </ol>
    </nav>
  )
}

