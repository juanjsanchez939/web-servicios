import { Link } from 'react-router-dom'
import { Reveal, SectionHeading } from '@/components/ui'
import ServiceCard from '@/components/cards/ServiceCard/ServiceCard'
import { useApiRequest } from '@/hooks/useApiRequest'
import { listServices } from '@/services/servicesService'
import styles from './ServicesPreviewSection.module.css'

export default function ServicesPreviewSection() {
  const { data: services, error, loading } = useApiRequest(listServices)

  return (
    <section className={`section ${styles.section}`} id="servicios">
      <div className="container">
        <Reveal>
          <div className={styles.head}>
            <SectionHeading
              eyebrow="// servicios"
              title="Lo que construimos, de punta a punta"
              description="Cada servicio se conecta con el resto."
              tone="dark"
            />
            <div className={styles.headMeta}>
              <span className={styles.count}>sistema_activo</span>
              <Link className={styles.more} to="/servicios">
                Ver todos los servicios
              </Link>
            </div>
          </div>
        </Reveal>

        {loading && <p className={styles.status}>Cargando servicios…</p>}
        <p role="status" className={error || services?.length === 0 ? styles.status : 'sr-only'}>
          {error && 'No pudimos cargar los servicios.'}
          {services?.length === 0 && 'Todavía no hay servicios disponibles.'}
        </p>
        <div className={styles.grid} aria-busy={loading}>
          {services?.map((service, index) => (
            <Reveal key={service.slug} delay={index * 70} className={styles.cell}>
              <ServiceCard service={service} index={index} />
            </Reveal>
          ))}
        </div>
      </div>
    </section>
  )
}
