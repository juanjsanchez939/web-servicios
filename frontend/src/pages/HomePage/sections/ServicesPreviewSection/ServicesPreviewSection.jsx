import { Link } from 'react-router-dom'
import { Reveal, SectionHeading } from '@/components/ui'
import ServiceCard from '@/components/cards/ServiceCard/ServiceCard'
import { SERVICES } from '@/data/services'
import styles from './ServicesPreviewSection.module.css'

export default function ServicesPreviewSection() {
  return (
    <section className={`section ${styles.section}`} id="servicios">
      <div className="container">
        <Reveal>
          <div className={styles.head}>
            <SectionHeading
              eyebrow="// servicios · 05 módulos"
              title="Lo que construimos, de punta a punta"
              description="Cinco disciplinas, un solo equipo. Cada servicio se conecta con el resto."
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

        <div className={styles.grid}>
          {SERVICES.map((service, index) => (
            <Reveal key={service.slug} delay={index * 70} className={styles.cell}>
              <ServiceCard service={service} index={index} />
            </Reveal>
          ))}
        </div>
      </div>
    </section>
  )
}
