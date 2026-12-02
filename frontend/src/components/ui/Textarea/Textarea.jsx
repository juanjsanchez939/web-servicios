import styles from '../form.module.css'

/**
 * Área de texto multilínea.
 * @param {Object} props
 * @param {string} props.label
 * @param {string} [props.id]
 * @param {string} [props.error]
 * @param {string} [props.hint]
 * @param {number} [props.rows=5]
 */
export default function Textarea({ label, id, error, hint, rows = 5, ...rest }) {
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
      <textarea
        id={inputId}
        rows={rows}
        className={`${styles.control} ${styles.textarea} ${error ? styles.invalid : ''}`}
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
