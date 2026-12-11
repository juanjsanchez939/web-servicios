import { useEffect, useRef, useState } from 'react'
import styles from './TypingText.module.css'

function shouldAnimate() {
  return typeof window !== 'undefined' && 
    typeof window.matchMedia === 'function' &&
    !window.matchMedia('(prefers-reduced-motion: reduce)').matches
}

/**
 * Texto que se escribe como terminal, carácter por carácter.
 * En entornos sin matchMedia (tests), muestra el texto completo.
 * @param {Object} props
 * @param {string} props.text - Texto completo a escribir
 * @param {number} [props.speed=50] - ms por carácter
 * @param {number} [props.delay=0] - ms antes de empezar
 * @param {string} [props.className]
 */
export default function TypingText({ text, speed = 50, delay = 0, className = '' }) {
  const [state, setState] = useState(() => ({
    displayed: shouldAnimate() ? '' : text,
    done: !shouldAnimate(),
  }))
  const indexRef = useRef(0)

  useEffect(() => {
    if (!shouldAnimate()) return

    indexRef.current = 0
    let interval

    const startTimeout = setTimeout(() => {
      interval = setInterval(() => {
        indexRef.current++
        if (indexRef.current < text.length) {
          setState({ displayed: text.slice(0, indexRef.current), done: false })
        } else {
          setState({ displayed: text, done: true })
          clearInterval(interval)
        }
      }, speed)
    }, delay)

    return () => {
      clearTimeout(startTimeout)
      if (interval) clearInterval(interval)
    }
  }, [text, speed, delay])

  return (
    <span className={`${styles.typing} ${className}`}>
      {state.displayed}
      {!state.done && <span className={styles.cursor} aria-hidden="true" />}
    </span>
  )
}
