import { useEffect } from 'react'
import { CheckIcon } from '@/assets/icons'
import styles from './Toast.module.css'

/**
 * Notificación flotante de éxito o error.
 * @param {Object} props
 * @param {boolean} props.open
 * @param {'success'|'error'} [props.tone='success']
 * @param {string} props.title
 * @param {string} [props.message]
 * @param {() => void} [props.onClose]
 */
export default function Toast({ open, tone = 'success', title, message, onClose }) {
  useEffect(() => {
    if (!open) return undefined

    const onKeyDown = (event) => {
      if (event.key === 'Escape') onClose?.()
    }

    document.addEventListener('keydown', onKeyDown)
    return () => document.removeEventListener('keydown', onKeyDown)
  }, [open, onClose])

  if (!open) return null

  return (
    <div className={`${styles.toast} ${styles[tone]}`} role="status" aria-live="polite">
      <span className={styles.icon} aria-hidden="true">
        <CheckIcon />
      </span>
      <div className={styles.body}>
        <p className={styles.title}>{title}</p>
        {message && <p className={styles.message}>{message}</p>}
      </div>
      {onClose && (
        <button type="button" className={styles.close} aria-label="Cerrar notificación" onClick={onClose}>
          ×
        </button>
      )}
    </div>
  )
}
