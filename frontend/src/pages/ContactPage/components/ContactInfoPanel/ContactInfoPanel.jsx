import { CONTACT } from '@/data/navigation'
import { ResponsiveImage } from '@/components/ui'
import styles from './ContactInfoPanel.module.css'

export default function ContactInfoPanel() {
  return (
    <aside className={styles.panel} aria-label="Datos de contacto">
      <ResponsiveImage className={styles.image} src="/images/contact.png" alt="" />

      <p className={styles.label}>Contacto directo</p>

      <dl className={styles.rows}>
        <div className={styles.row}>
          <dt>Email</dt>
          <dd>
            <a href={`mailto:${CONTACT.email}`}>{CONTACT.email}</a>
          </dd>
        </div>
        <div className={styles.row}>
          <dt>Teléfono</dt>
          <dd>
            <a href={`tel:${CONTACT.phoneHref}`}>{CONTACT.phone}</a>
          </dd>
        </div>
        <div className={styles.row}>
          <dt>Horario</dt>
          <dd>{CONTACT.schedule}</dd>
        </div>
        <div className={styles.row}>
          <dt>Ubicación</dt>
          <dd>{CONTACT.location}</dd>
        </div>
      </dl>

      <div className={styles.callBox}>
        <p className={styles.callTitle}>¿Prefieres una llamada?</p>
        <a
          className={styles.callLink}
          href={`mailto:${CONTACT.email}?subject=Quiero%20agendar%2030%20minutos`}
        >
          Agenda 30 minutos →
        </a>
      </div>
    </aside>
  )
}
