import styles from '../form.module.css'

/**
 * Select nativo con label y error.
 * @param {Object} props
 * @param {string} props.label
 * @param {string} [props.id]
 * @param {string} [props.error]
 * @param {Array<{value:string,label:string}>} [props.options=[]]
 * @param {string} [props.placeholder]
 */
export default function Select({ label, id, error, options = [], placeholder, ...rest }) {
  const inputId = id || rest.name
  const errorId = `${inputId}-error`

  return (
    <div className={styles.field}>
      {label && (
        <label className={styles.label} htmlFor={inputId}>
          {label}
        </label>
      )}
      <select
        id={inputId}
        className={`${styles.control} ${error ? styles.invalid : ''}`}
        aria-invalid={error ? 'true' : undefined}
        aria-describedby={error ? errorId : undefined}
        {...rest}
      >
        {placeholder && <option value="">{placeholder}</option>}
        {options.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
      {error && (
        <p id={errorId} className={styles.error}>
          {error}
        </p>
      )}
    </div>
  )
}
