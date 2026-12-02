import { MailIcon } from '@/assets/icons'
import { CONTACT } from '@/data/navigation'
import Container from '../Container/Container'
import styles from './TopBar.module.css'

export default function TopBar() {
  return (
    <div className={styles.bar}>
      <Container className={styles.inner}>
        <p className={styles.tagline}>Estudio de producto · 5 especialistas</p>
        <div className={styles.contacts}>
          <a className={styles.contact} href={`mailto:${CONTACT.email}`}>
            <MailIcon size={14} />
            {CONTACT.email}
          </a>
          <a className={styles.contact} href={`tel:${CONTACT.phoneHref}`}>
            {CONTACT.phone}
          </a>
          <span className={styles.location}>{CONTACT.location}</span>
        </div>
      </Container>
    </div>
  )
}
