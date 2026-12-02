import { Link } from 'react-router-dom'
import { SectionHeading } from '@/components/ui'
import ServiceCard from '@/components/cards/ServiceCard/ServiceCard'
import { SERVICES } from '@/data/services'
import styles from './ServicesPreviewSection.module.css'

export default function ServicesPreviewSection() {
  return (
    <section className={`section ${styles.section}`} id="servicios">
      <div className="container">
        <div className={styles.head}>
          <SectionHeading
            eyebrow="Servicios"
            title="Lo que construimos, de punta a punta"
            description="Cinco disciplinas, un solo equipo. Cada servicio se conecta con el resto del proyecto."
          />
          <Link className={styles.more} to="/servicios">
            Ver todos los servicios
          </Link>
        </div>

        <div className={styles.grid}>
          {SERVICES.map((service) => (
            <ServiceCard key={service.slug} service={service} />
          ))}
        </div>
      </div>
    </section>
  )
}
