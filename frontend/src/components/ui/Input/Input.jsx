import styles from '../form.module.css'

/**
 * Campo de texto con label, hint y error accesibles.
 * @param {Object} props
 * @param {string} props.label
 * @param {string} [props.id]
 * @param {string} [props.error]
 * @param {string} [props.hint]
 */
export default function Input({ label, id, error, hint, className = '', ...rest }) {
  const inputId = id || rest.name
  const errorId = `${inputId}-error`
  const hintId = `${inputId}-hint`

  return (
    <div className={styles.field}>
      {label && (
        <label className={styles.label} htmlFor={inputId}>
          {label}
        </label>
      )}
      <input
        id={inputId}
        className={`${styles.control} ${error ? styles.invalid : ''} ${className}`}
        aria-invalid={error ? 'true' : undefined}
        aria-describedby={error ? errorId : hint ? hintId : undefined}
        {...rest}
      />
      {hint && !error && (
        <p id={hintId} className={styles.hint}>
          {hint}
        </p>
      )}
      {error && (
        <p id={errorId} className={styles.error}>
          {error}
        </p>
      )}
    </div>
  )
}
