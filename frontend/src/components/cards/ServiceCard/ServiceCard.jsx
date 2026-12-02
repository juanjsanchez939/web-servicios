import { Link } from 'react-router-dom'
import { ArrowIcon, ChartIcon, CodeIcon, DatabaseIcon, ShieldIcon, SparkIcon } from '@/assets/icons'
import styles from './ServiceCard.module.css'

const ICONS = {
  code: CodeIcon,
  database: DatabaseIcon,
  shield: ShieldIcon,
  spark: SparkIcon,
  analysis: ChartIcon,
  default: CodeIcon,
}

/**
 * Card de servicio. `variant="media"` muestra la ilustración del servicio.
 * @param {Object} props
 * @param {{slug:string, title:string, excerpt:string, icon?:string, image?:string}} props.service
 * @param {'default'|'media'} [props.variant='default']
 */
export default function ServiceCard({ service, variant = 'default' }) {
  const Icon = ICONS[service.icon] ?? ICONS.default
  const href = `/servicios/${service.slug}`

  if (variant === 'media' && service.image) {
    return (
      <article className={`${styles.card} ${styles.mediaCard}`}>
        <div className={styles.media}>
          <img src={service.image} alt="" loading="lazy" />
        </div>
        <div className={styles.mediaBody}>
          <h3 className={styles.title}>
            <Link className={styles.link} to={href}>
              {service.title}
            </Link>
          </h3>
          <p className={styles.excerpt}>{service.excerpt}</p>
          <span className={styles.more} aria-hidden="true">
            Ver servicio
            <ArrowIcon size={16} />
          </span>
        </div>
      </article>
    )
  }

  return (
    <article className={styles.card}>
      <span className={styles.icon} aria-hidden="true">
        <Icon size={22} />
      </span>
      <h3 className={styles.title}>
        <Link className={styles.link} to={href}>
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
