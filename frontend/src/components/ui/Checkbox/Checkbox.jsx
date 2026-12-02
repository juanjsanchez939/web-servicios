import styles from '../form.module.css'

/**
 * Checkbox con label enriquecido (admite nodos, p. ej. un enlace legal).
 * @param {Object} props
 * @param {React.ReactNode} props.label
 * @param {string} [props.id]
 * @param {string} [props.error]
 */
export default function Checkbox({ label, id, error, ...rest }) {
  const inputId = id || rest.name
  const errorId = `${inputId}-error`

  return (
    <div className={styles.field}>
      <div className={styles.checkboxRow}>
        <input
          id={inputId}
          type="checkbox"
          className={styles.checkbox}
          aria-invalid={error ? 'true' : undefined}
          aria-describedby={error ? errorId : undefined}
          {...rest}
        />
        <label className={styles.checkboxLabel} htmlFor={inputId}>
          {label}
        </label>
      </div>
      {error && (
        <p id={errorId} className={styles.error}>
          {error}
        </p>
      )}
    </div>
  )
}
