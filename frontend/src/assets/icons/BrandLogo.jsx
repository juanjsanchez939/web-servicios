import { Link } from 'react-router-dom'
import styles from './BrandLogo.module.css'

const SIZES = {
  sm: 'sm',
  md: 'md',
  lg: 'lg',
}

/**
 * Wordmark Stack-Five: texto en Space Grotesk con punto de estado cyan.
 * @param {Object} props
 * @param {'light'|'dark'} [props.variant='light']
 * @param {string|null} [props.href='/']
 * @param {'sm'|'md'|'lg'} [props.size='md']
 */
export default function BrandLogo({ variant = 'light', href = '/', size = 'md', ...rest }) {
  const scale = SIZES[size] ?? SIZES.md

  const logo = (
    <span className={styles.logo} data-variant={variant}>
      <span className={styles.dot} aria-hidden="true" />
      <span className={`${styles.word} ${styles[scale]}`} data-testid="wordmark">
        Stack-Five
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
