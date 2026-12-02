import styles from './TeamCard.module.css'

/**
 * Ficha del equipo.
 * @param {{member: {slug:string, name:string, role:string, image:string, focus?:string}}} props
 */
export default function TeamCard({ member }) {
  return (
    <article className={styles.card}>
      <div className={styles.media}>
        <img src={member.image} alt={`Ilustración de ${member.name}`} loading="lazy" />
      </div>
      <div className={styles.body}>
        <h3 className={styles.name}>
          <a className={styles.link} href={`/equipo/${member.slug}`}>
            {member.name}
          </a>
        </h3>
        <p className={styles.role}>{member.role}</p>
      </div>
    </article>
  )
}
