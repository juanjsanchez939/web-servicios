import { Link } from 'react-router-dom'
import { ArrowIcon, ChartIcon, CodeIcon, DatabaseIcon, ShieldIcon, SparkIcon } from '@/assets/icons'
import { ResponsiveImage } from '@/components/ui'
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
 * @param {{slug:string, title:string, excerpt:string, icon?:string, image?:string, stack?:string[]}} props.service
 * @param {'default'|'media'} [props.variant='default']
 * @param {number} [props.index]
 */
export default function ServiceCard({ service, variant = 'default', index = 0 }) {
  const Icon = ICONS[service.icon] ?? ICONS.default
  const href = `/servicios/${service.slug}`
  const code = String(index + 1).padStart(2, '0')

  const header = (
    <div className={styles.top} aria-hidden="true">
      <span className={styles.index}>{code}</span>
      <span className={styles.file}>{service.slug}.service</span>
      <span className={styles.signal} />
    </div>
  )

  const stack = service.stack?.length ? (
    <ul className={styles.stack}>
      {service.stack.slice(0, 3).map((tech) => (
        <li key={tech}>{tech}</li>
      ))}
    </ul>
  ) : null

  if (variant === 'media' && service.image) {
    return (
      <article className={`${styles.card} ${styles.mediaCard}`}>
        {header}
        <div className={styles.media}>
          <ResponsiveImage src={service.image} alt="" />
        </div>
        <div className={styles.mediaBody}>
          <h3 className={styles.title}>
            <Link className={styles.link} to={href}>
              {service.title}
            </Link>
          </h3>
          <p className={styles.excerpt}>{service.excerpt}</p>
          {stack}
          <span className={styles.more} aria-hidden="true">
            ver servicio
            <ArrowIcon size={16} />
          </span>
        </div>
      </article>
    )
  }

  return (
    <article className={styles.card}>
      {header}
      <span className={styles.icon} aria-hidden="true">
        <Icon size={22} />
      </span>
      <h3 className={styles.title}>
        <Link className={styles.link} to={href}>
          {service.title}
        </Link>
      </h3>
      <p className={styles.excerpt}>{service.excerpt}</p>
      {stack}
      <span className={styles.more} aria-hidden="true">
        ver servicio
        <ArrowIcon size={16} />
      </span>
    </article>
  )
}
