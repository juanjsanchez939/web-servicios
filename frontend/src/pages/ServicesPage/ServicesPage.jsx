import { Accordion, Button, SectionHeading } from '@/components/ui'
import ServiceCard from '@/components/cards/ServiceCard/ServiceCard'
import CTABand from '@/components/sections/CTABand/CTABand'
import { METHOD_STEPS, SERVICES, SERVICE_FAQ } from '@/data/services'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import styles from './ServicesPage.module.css'

export default function ServicesPage() {
  useDocumentTitle(
    'Servicios',
    'Frontend, backend, DevOps, full-stack e IA, y gestión de proyecto. Cinco formas de trabajar con Stack-Five.',
  )

  return (
    <>
      <section className={styles.hero}>
        <span className={styles.glow} aria-hidden="true" />
        <div className={`container ${styles.heroInner}`}>
          <p className={styles.eyebrow}>Servicios</p>
          <h1 className={`type-display ${styles.title}`}>
            Ingeniería de producto, de la idea al despliegue
          </h1>
          <p className={styles.subtitle}>
            Cubrimos las cuatro disciplinas que necesita un producto digital, con un BA/PM que
            coordina el conjunto.
          </p>
          <div className={styles.actions}>
            <Button href="/contacto">Hablemos de tu proyecto</Button>
            <Button href="/#proceso" variant="secondary" onDark>
              Ver proceso
            </Button>
          </div>
        </div>
      </section>

      <section className={`section ${styles.services}`}>
        <div className="container">
          <SectionHeading eyebrow="Qué hacemos" title="Cinco formas de trabajar con nosotros" />
          <div className={styles.grid}>
            {SERVICES.map((service) => (
              <div key={service.slug} className={styles.gridItem}>
                <ServiceCard service={service} variant="media" />
              </div>
            ))}
          </div>
        </div>
      </section>

      <section className={`section ${styles.method}`}>
        <div className="container">
          <SectionHeading eyebrow="Metodología" title="Tres pasos, cero sorpresas" />
          <div className={styles.methodGrid}>
            {METHOD_STEPS.map((step) => (
              <article key={step.number} className={styles.methodCard}>
                <span className={styles.methodNumber}>{step.number}</span>
                <h3 className={styles.methodTitle}>{step.title}</h3>
                <p className={styles.methodText}>{step.description}</p>
              </article>
            ))}
          </div>
        </div>
      </section>

      <section className={`section ${styles.faq}`}>
        <div className="container">
          <SectionHeading eyebrow="Preguntas frecuentes" title="Lo que suelen preguntarnos" />
          <div className={styles.faqList}>
            <Accordion items={SERVICE_FAQ} />
          </div>
        </div>
      </section>

      <CTABand
        title="Cuéntanos qué necesitas"
        description="Una conversación corta alcanza para entender el problema y proponer el siguiente paso."
        primary={{ label: 'Empezar un proyecto', href: '/contacto' }}
      />
    </>
  )
}
