import { useRef, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { BrandLogo, MenuIcon } from '@/assets/icons'
import { NAV_LINKS } from '@/data/navigation'
import Button from '@/components/ui/Button/Button'
import Container from '../Container/Container'
import MobileMenuDrawer from '../MobileMenuDrawer/MobileMenuDrawer'
import styles from './Navbar.module.css'

function isActive(pathname, href) {
  if (href === '/') return pathname === '/'
  if (href.startsWith('/#')) return false
  return pathname === href || pathname.startsWith(`${href}/`)
}

export default function Navbar() {
  const [menuOpen, setMenuOpen] = useState(false)
  const menuButtonRef = useRef(null)
  const { pathname } = useLocation()

  function closeMenu() {
    setMenuOpen(false)
    setTimeout(() => menuButtonRef.current?.focus(), 0)
  }

  return (
    <>
      <header className={styles.header}>
        <Container className={styles.inner}>
          <BrandLogo href="/" variant="dark" />

          <nav aria-label="Navegación principal" className={styles.nav}>
            <ul className={styles.list}>
              {NAV_LINKS.map((link) => (
                <li key={link.href}>
                  <Link
                    to={link.href}
                    className={`${styles.link} ${isActive(pathname, link.href) ? styles.active : ''}`}
                  >
                    {link.label}
                  </Link>
                </li>
              ))}
            </ul>
          </nav>

          <div className={styles.actions}>
            <Button href="/contacto" size="sm" className={styles.cta}>
              Hablemos
            </Button>
            <button
              type="button"
              ref={menuButtonRef}
              className={styles.menuButton}
              aria-label="Abrir menú"
              aria-expanded={menuOpen}
              aria-controls="mobile-menu"
              onClick={() => setMenuOpen(true)}
            >
              <MenuIcon />
            </button>
          </div>
        </Container>
      </header>

      <MobileMenuDrawer open={menuOpen} onClose={closeMenu} />
    </>
  )
}
