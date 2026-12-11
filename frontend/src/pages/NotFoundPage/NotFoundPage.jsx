import { Button, ResponsiveImage } from '@/components/ui'
import Container from '@/components/layout/Container/Container'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import styles from './NotFoundPage.module.css'

export default function NotFoundPage() {
  useDocumentTitle('Página no encontrada', 'La página que buscas no existe o cambió de lugar.')

  return (
    <section className={styles.section}>
      <Container className={styles.inner}>
        <ResponsiveImage className={styles.image} src="/images/lost.png" alt="" />
        <p className={styles.log}>// sistema · ruta no encontrada</p>
        <p className={styles.code}>404</p>
        <h1 className={`type-h1 ${styles.title}`}>Esta página no existe</h1>
        <p className={styles.text}>
          Puede que el enlace esté roto o que la página haya cambiado de lugar. Volvamos a un sitio
          conocido.
        </p>
        <Button href="/">Volver al inicio</Button>
      </Container>
    </section>
  )
}
