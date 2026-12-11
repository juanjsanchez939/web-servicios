import { Link } from 'react-router-dom'
import { ResponsiveImage } from '@/components/ui'
import styles from './TeamCard.module.css'

/**
 * Ficha del equipo.
 * @param {{member: {slug:string, name:string, role:string, image:string, focus?:string}}} props
 */
export default function TeamCard({ member }) {
  return (
    <article className={styles.card}>
      <div className={styles.media}>
        <ResponsiveImage src={member.image} alt={`Ilustración de ${member.name}`} />
      </div>
      <div className={styles.body}>
        <h3 className={styles.name}>
          <Link className={styles.link} to={`/equipo/${member.slug}`}>
            {member.name}
          </Link>
        </h3>
        <p className={styles.role}>{member.role}</p>
      </div>
    </article>
  )
}
