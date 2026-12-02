import styles from './Step.module.css'

/**
 * Paso numerado de un proceso.
 * @param {Object} props
 * @param {string} props.number
 * @param {string} props.title
 * @param {string} [props.description]
 */
export default function Step({ number, title, description }) {
  return (
    <div className={styles.step}>
      <span className={styles.number}>{number}</span>
      <div className={styles.body}>
        <h3 className={styles.title}>{title}</h3>
        {description && <p className={styles.description}>{description}</p>}
      </div>
    </div>
  )
}
