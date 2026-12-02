import { BrandLogo } from '@/assets/icons'
import { SocialIcon } from '@/components/ui'
import { CONTACT, SERVICE_LINKS } from '@/data/navigation'
import { Link } from 'react-router-dom'
import Container from '../Container/Container'
import styles from './Footer.module.css'

const STUDIO_LINKS = [
  { label: 'Equipo', href: '/equipo' },
  { label: 'Proyectos', href: '/#proyectos' },
  { label: 'Blog', href: '/blog' },
  { label: 'Contacto', href: '/contacto' },
]

export default function Footer() {
  return (
    <footer className={styles.footer}>
      <Container>
        <div className={styles.grid}>
          <div className={styles.brand}>
            <BrandLogo variant="dark" href="/" />
            <p className={styles.claim}>
              Cinco especialistas en React, .NET, DevOps e IA. Diseñamos, construimos y desplegamos
              software que aguanta producción.
            </p>
            <div className={styles.socials}>
              <SocialIcon network="linkedin" href="https://www.linkedin.com" />
              <SocialIcon network="github" href="https://github.com/juanjsanchez939" />
              <SocialIcon network="x" href="https://x.com" />
            </div>
            <span className={styles.status}>estado: operativo</span>
          </div>

          <nav aria-label="Servicios" className={styles.column}>
            <h2 className={styles.heading}>Servicios</h2>
            <ul className={styles.list}>
              {SERVICE_LINKS.map((service) => (
                <li key={service.slug}>
                  <Link className={styles.link} to={`/servicios/${service.slug}`}>
                    {service.title}
                  </Link>
                </li>
              ))}
            </ul>
          </nav>

          <nav aria-label="Estudio" className={styles.column}>
            <h2 className={styles.heading}>Estudio</h2>
            <ul className={styles.list}>
              {STUDIO_LINKS.map((linkItem) => (
                <li key={linkItem.href}>
                  <Link className={styles.link} to={linkItem.href}>
                    {linkItem.label}
                  </Link>
                </li>
              ))}
            </ul>
          </nav>

          <div className={styles.column}>
            <h2 className={styles.heading}>Contacto</h2>
            <ul className={styles.list}>
              <li>
                <a className={styles.link} href={`mailto:${CONTACT.email}`}>
                  {CONTACT.email}
                </a>
              </li>
              <li>
                <a className={styles.link} href={`tel:${CONTACT.phoneHref}`}>
                  {CONTACT.phone}
                </a>
              </li>
              <li className={styles.muted}>{CONTACT.location}</li>
              <li className={styles.muted}>{CONTACT.schedule}</li>
            </ul>
          </div>
        </div>

        <div className={styles.legal}>
          <p>© 2026 Stack-Five. Todos los derechos reservados.</p>
          <div className={styles.legalLinks}>
            <Link to="/privacidad">Privacidad</Link>
            <Link to="/terminos">Términos</Link>
          </div>
        </div>
      </Container>
    </footer>
  )
}
