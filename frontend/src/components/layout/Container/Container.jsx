import styles from './Container.module.css'

/**
 * Contenedor de 1200 px con padding responsive.
 * @param {Object} props
 * @param {React.ElementType} [props.as='div']
 * @param {string} [props.className]
 */
export default function Container({ as: Tag = 'div', className = '', children, ...rest }) {
  return (
    <Tag className={`${styles.container} ${className}`} {...rest}>
      {children}
    </Tag>
  )
}
