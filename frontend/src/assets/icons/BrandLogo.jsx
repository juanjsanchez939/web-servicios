import { useId } from 'react'
import { Link } from 'react-router-dom'
import styles from './BrandLogo.module.css'

const SIZES = {
  sm: 'sm',
  md: 'md',
  lg: 'lg',
}

/**
 * Wordmark Stack-Five (sin isotipo) en SVG: degradado, inclinado y con eco.
 * @param {Object} props
 * @param {'light'|'dark'} [props.variant='light']
 * @param {string|null} [props.href='/']
 * @param {'sm'|'md'|'lg'} [props.size='md']
 */
export default function BrandLogo({ variant = 'light', href = '/', size = 'md', ...rest }) {
  const scale = SIZES[size] ?? SIZES.md
  const gradientId = `brand-${useId().replace(/:/g, '')}`
  const dark = variant === 'dark'

  const logo = (
    <span className={styles.logo} data-variant={variant}>
      <svg
        className={`${styles.mark} ${styles[scale]}`}
        viewBox="0 0 212 48"
        role="img"
        aria-label="Stack-Five"
        data-testid="wordmark"
        focusable="false"
      >
        <defs>
          <linearGradient id={gradientId} x1="0" y1="0" x2="1" y2="1">
            {dark ? (
              <>
                <stop offset="0" stopColor="#d7deff" />
                <stop offset="0.45" stopColor="#8fa2ff" />
                <stop offset="1" stopColor="#a855f7" />
              </>
            ) : (
              <>
                <stop offset="0" stopColor="#1f3bd6" />
                <stop offset="0.55" stopColor="#2b4dff" />
                <stop offset="1" stopColor="#6e4bff" />
              </>
            )}
          </linearGradient>
        </defs>

        <g transform="rotate(-6 106 26)">
          <text
            className={styles.echo}
            x="3"
            y="38"
            textLength="204"
            lengthAdjust="spacingAndGlyphs"
            aria-hidden="true"
          >
            Stack-Five
          </text>
          <text
            className={styles.text}
            x="0"
            y="36"
            textLength="204"
            lengthAdjust="spacingAndGlyphs"
            fill={`url(#${gradientId})`}
          >
            Stack-Five
          </text>
        </g>
      </svg>
    </span>
  )

  if (!href) return logo

  return (
    <Link to={href} className={styles.link} aria-label="Stack-Five, ir al inicio" {...rest}>
      {logo}
    </Link>
  )
}
