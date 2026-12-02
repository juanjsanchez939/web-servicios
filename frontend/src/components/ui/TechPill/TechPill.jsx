import TechIcon from '../TechIcon/TechIcon'
import styles from './TechPill.module.css'

/**
 * Pill de tecnología con su icono.
 * @param {{name:string, icon?:string, size?:'sm'|'md', tone?:'light'|'dark'}} props
 */
export default function TechPill({ name, icon, size = 'md', tone = 'light' }) {
  return (
    <span className={`${styles.pill} ${styles[tone]}`} data-size={size}>
      <TechIcon icon={icon} size={size === 'sm' ? 14 : 16} />
      <span>{name}</span>
    </span>
  )
}
