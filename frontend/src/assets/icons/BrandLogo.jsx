import { Link } from 'react-router-dom'
import styles from './BrandLogo.module.css'

const SIZES = {
  sm: { iso: 'sm', text: 'sm' },
  md: { iso: 'md', text: 'md' },
  lg: { iso: 'lg', text: 'lg' },
}

/**
 * Wordmark + isotipo [5].
 * @param {Object} props
 * @param {'light'|'dark'} [props.variant='light']
 * @param {string|null} [props.href='/']
 * @param {'sm'|'md'|'lg'} [props.size='md']
 */
export default function BrandLogo({ variant = 'light', href = '/', size = 'md', ...rest }) {
  const scale = SIZES[size] ?? SIZES.md

  const logo = (
    <span className={styles.logo} data-variant={variant}>
      <span className={`${styles.isotipo} ${styles[scale.iso]}`} data-testid="isotipo" aria-hidden="true">
        [5]
      </span>
      <span className={`${styles.wordmark} ${styles[scale.text]}`} data-testid="wordmark">
        Stack<span className={styles.dash}>-</span>Five
      </span>
    </span>
  )

  if (!href) return logo

  return (
    <Link to={href} className={styles.link} aria-label="Stack-Five, ir al inicio" {...rest}>
      {logo}
    </Link>
  )
}
