import { Link } from 'react-router-dom'
import { ArrowIcon, CodeIcon, DatabaseIcon, ShieldIcon, SparkIcon } from '@/assets/icons'
import styles from './ServiceCard.module.css'

const ICONS = {
  code: CodeIcon,
  database: DatabaseIcon,
  shield: ShieldIcon,
  spark: SparkIcon,
  analysis: SparkIcon,
  default: CodeIcon,
}

/**
 * Card de servicio con icono, título y enlace al detalle.
 * @param {{service: {slug:string, title:string, excerpt:string, icon?:string}}} props
 */
export default function ServiceCard({ service }) {
  const Icon = ICONS[service.icon] ?? ICONS.default

  return (
    <article className={styles.card}>
      <span className={styles.icon} aria-hidden="true">
        <Icon size={22} />
      </span>
      <h3 className={styles.title}>
        <Link className={styles.link} to={`/servicios/${service.slug}`}>
          {service.title}
        </Link>
      </h3>
      <p className={styles.excerpt}>{service.excerpt}</p>
      <span className={styles.more} aria-hidden="true">
        Ver servicio
        <ArrowIcon size={16} />
      </span>
    </article>
  )
}
