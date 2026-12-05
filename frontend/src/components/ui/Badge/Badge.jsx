import styles from './Badge.module.css'

/**
 * Pill de estado o categoría.
 * @param {Object} props
 * @param {'neutral'|'primary'|'primaryDark'|'neutralDark'|'success'|'violet'} [props.tone='neutral']
 */
export default function Badge({ tone = 'neutral', className = '', children }) {
  return <span className={`${styles.badge} ${styles[tone]} ${className}`}>{children}</span>
}
