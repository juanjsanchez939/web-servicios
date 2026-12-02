import { Suspense } from 'react'
import { Outlet, useLocation } from 'react-router-dom'
import TopBar from '../TopBar/TopBar'
import Navbar from '../Navbar/Navbar'
import Footer from '../Footer/Footer'
import styles from './MainLayout.module.css'

function PageFallback() {
  return (
    <div className="container section" role="status" aria-live="polite">
      Cargando…
    </div>
  )
}

export default function MainLayout() {
  const { pathname } = useLocation()

  return (
    <div className={styles.shell}>
      <a className={styles.skip} href="#contenido">
        Saltar al contenido
      </a>
      <TopBar />
      <Navbar key={pathname} />
      <main id="contenido" className={styles.main}>
        <Suspense fallback={<PageFallback />}>
          <Outlet />
        </Suspense>
      </main>
      <Footer />
    </div>
  )
}
