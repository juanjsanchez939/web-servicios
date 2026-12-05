import { useEffect, useRef } from 'react'
import { BrandLogo } from '@/assets/icons'
import { useLockBodyScroll } from '@/hooks/useLockBodyScroll'
import { CONTACT, NAV_LINKS } from '@/data/navigation'
import { Link } from 'react-router-dom'
import Button from '@/components/ui/Button/Button'
import styles from './MobileMenuDrawer.module.css'

const FOCUSABLE = 'a[href], button:not([disabled])'

/**
 * Drawer de navegación móvil con foco atrapado y cierre con Escape.
 * @param {{open:boolean, onClose:() => void}} props
 */
export default function MobileMenuDrawer({ open, onClose }) {
  const panelRef = useRef(null)
  useLockBodyScroll(open)

  useEffect(() => {
    if (!open) return undefined

    const panel = panelRef.current
    const items = panel?.querySelectorAll(FOCUSABLE)
    items?.[0]?.focus()

    const onKeyDown = (event) => {
      if (event.key === 'Escape') {
        onClose()
        return
      }

      if (event.key !== 'Tab' || !panel) return

      const focusables = panel.querySelectorAll(FOCUSABLE)
      if (!focusables.length) return

      const first = focusables[0]
      const last = focusables[focusables.length - 1]

      if (!panel.contains(document.activeElement)) {
        event.preventDefault()
        ;(event.shiftKey ? last : first).focus()
        return
      }

      if (event.shiftKey && document.activeElement === first) {
        event.preventDefault()
        last.focus()
      } else if (!event.shiftKey && document.activeElement === last) {
        event.preventDefault()
        first.focus()
      }
    }

    document.addEventListener('keydown', onKeyDown)
    return () => document.removeEventListener('keydown', onKeyDown)
  }, [open, onClose])

  if (!open) return null

  return (
    <div className={styles.overlay} onClick={onClose}>
      <div
        id="mobile-menu"
        ref={panelRef}
        className={styles.panel}
        role="dialog"
        aria-modal="true"
        aria-label="Menú de navegación"
        onClick={(event) => event.stopPropagation()}
      >
        <div className={styles.head}>
          <BrandLogo href="/" variant="dark" onClick={onClose} />
          <button type="button" className={styles.close} aria-label="Cerrar menú" onClick={onClose}>
            ×
          </button>
        </div>

        <nav aria-label="Navegación móvil">
          <ul className={styles.list}>
            {NAV_LINKS.map((link) => (
              <li key={link.href}>
                <Link className={styles.link} to={link.href} onClick={onClose}>
                  {link.label}
                </Link>
              </li>
            ))}
          </ul>
        </nav>

        <div className={styles.footer}>
          <Button href="/contacto" fullWidth onClick={onClose}>
            Hablemos
          </Button>
          <a className={styles.contact} href={`mailto:${CONTACT.email}`}>
            {CONTACT.email}
          </a>
          <a className={styles.contact} href={`tel:${CONTACT.phoneHref}`}>
            {CONTACT.phone}
          </a>
        </div>
      </div>
    </div>
  )
}
