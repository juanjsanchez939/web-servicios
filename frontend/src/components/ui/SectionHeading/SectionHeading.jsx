import styles from './SectionHeading.module.css'

/**
 * Encabezado de sección con eyebrow, título y descripción.
 * @param {Object} props
 * @param {string} [props.eyebrow]
 * @param {string} props.title
 * @param {string} [props.description]
 * @param {'left'|'center'} [props.align='left']
 * @param {'light'|'dark'} [props.tone='light']
 * @param {'h1'|'h2'|'h3'} [props.as='h2']
 */
export default function SectionHeading({
  eyebrow,
  title,
  description,
  align = 'left',
  tone = 'light',
  as: Tag = 'h2',
  className = '',
}) {
  return (
    <div className={`${styles.wrap} ${styles[align]} ${styles[tone]} ${className}`}>
      {eyebrow && <p className={styles.eyebrow}>{eyebrow}</p>}
      <Tag className={`type-${Tag} ${styles.title}`}>{title}</Tag>
      {description && <p className={styles.description}>{description}</p>}
    </div>
  )
}
