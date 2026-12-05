import { useLayoutEffect, useRef, useState } from 'react'
import styles from './Reveal.module.css'

function canAnimate() {
  if (typeof window === 'undefined') return false
  if (typeof IntersectionObserver === 'undefined') return false
  if (typeof window.matchMedia === 'function' && window.matchMedia('(prefers-reduced-motion: reduce)').matches) {
    return false
  }
  return true
}

/**
 * Revela el contenido cuando entra en el viewport.
 * Si no hay IntersectionObserver o el usuario prefiere menos movimiento,
 * el contenido se muestra de inmediato (sin parpadeo).
 * @param {Object} props
 * @param {React.ElementType} [props.as='div']
 * @param {'up'|'fade'|'left'|'right'|'scale'} [props.variant='up']
 * @param {number} [props.delay=0] retardo en ms (para escalonar)
 * @param {string} [props.className]
 */
export default function Reveal({
  as: Tag = 'div',
  variant = 'up',
  delay = 0,
  className = '',
  children,
  ...rest
}) {
  const ref = useRef(null)
  const [visible, setVisible] = useState(() => !canAnimate())

  useLayoutEffect(() => {
    const node = ref.current
    if (!node || visible) return undefined

    const observer = new IntersectionObserver(
      (entries) => {
        if (entries.some((entry) => entry.isIntersecting)) {
          setVisible(true)
          observer.disconnect()
        }
      },
      { threshold: 0.12, rootMargin: '0px 0px -48px 0px' },
    )

    observer.observe(node)
    return () => observer.disconnect()
  }, [visible])

  const classes = [styles.reveal, styles[variant], visible ? styles.visible : '', className]
    .filter(Boolean)
    .join(' ')

  return (
    <Tag ref={ref} className={classes} style={{ '--reveal-delay': `${delay}ms` }} {...rest}>
      {children}
    </Tag>
  )
}
