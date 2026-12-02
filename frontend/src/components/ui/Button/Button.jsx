import { Link } from 'react-router-dom'
import styles from './Button.module.css'

/**
 * Botón del sistema de diseño. Renderiza <button> o un enlace según `as`/`href`.
 * @param {Object} props
 * @param {'primary'|'secondary'|'ghost'} [props.variant='primary']
 * @param {'md'|'sm'} [props.size='md']
 * @param {'button'|'a'} [props.as='button']
 * @param {string} [props.href]
 * @param {boolean} [props.fullWidth]
 * @param {boolean} [props.disabled]
 * @param {boolean} [props.onDark]
 * @param {string} [props.className]
 */
export default function Button({
  variant = 'primary',
  size = 'md',
  as = 'button',
  href,
  fullWidth = false,
  disabled = false,
  className = '',
  onDark = false,
  children,
  ...rest
}) {
  const classes = [
    styles.button,
    styles[variant],
    styles[size],
    fullWidth ? styles.fullWidth : '',
    className,
  ]
    .filter(Boolean)
    .join(' ')

  if (as === 'a' || href) {
    const isInternal = typeof href === 'string' && href.startsWith('/') && !href.startsWith('//')
    const shared = {
      className: classes,
      'aria-disabled': disabled || undefined,
      tabIndex: disabled ? -1 : undefined,
      'data-on-dark': onDark ? 'true' : undefined,
      ...rest,
    }

    if (isInternal) {
      return (
        <Link to={href} {...shared}>
          {children}
        </Link>
      )
    }

    return (
      <a href={href} {...shared}>
        {children}
      </a>
    )
  }

  return (
    <button type="button" className={classes} disabled={disabled} data-on-dark={onDark ? 'true' : undefined} {...rest}>
      {children}
    </button>
  )
}
