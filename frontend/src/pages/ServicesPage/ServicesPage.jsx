import { Accordion, Button, Reveal, SectionHeading } from '@/components/ui'
import ServiceCard from '@/components/cards/ServiceCard/ServiceCard'
import CTABand from '@/components/sections/CTABand/CTABand'
import { METHOD_STEPS } from '@/data/services'
import { useApiRequest } from '@/hooks/useApiRequest'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import { listServiceFaqs, listServices } from '@/services/servicesService'
import styles from './ServicesPage.module.css'

export default function ServicesPage() {
  const { data: services, error, loading } = useApiRequest(listServices)
  const faqs = useApiRequest(listServiceFaqs)

  useDocumentTitle(
    'Servicios',
    'Frontend, backend, DevOps, full-stack e IA, y gestión de proyecto. Cinco formas de trabajar con Stack-Five.',
  )

  return (
    <>
      <section className={styles.hero}>
        <span className={styles.glow} aria-hidden="true" />
        <Reveal className={`container ${styles.heroInner}`}>
          <p className={styles.eyebrow}>Servicios</p>
          <h1 className={`type-display ${styles.title}`}>
            Ingeniería de producto, de la idea al despliegue
          </h1>
          <p className={styles.subtitle}>
            Cuatro disciplinas y un BA/PM que coordina el conjunto.
          </p>
          <div className={styles.actions}>
            <Button href="/contacto">Hablemos de tu proyecto</Button>
            <Button href="/#proceso" variant="secondary" onDark>
              Ver proceso
            </Button>
          </div>
        </Reveal>
      </section>

      <section className={`section blueprint-grid ${styles.services}`}>
        <div className="container">
          <Reveal>
            <SectionHeading eyebrow="Qué hacemos" title="Formas de trabajar con nosotros" />
          </Reveal>
          {loading && <p>Cargando servicios…</p>}
          <p role="status" className={error || services?.length === 0 ? undefined : 'sr-only'}>
            {error && 'No pudimos cargar los servicios.'}
            {services?.length === 0 && 'Todavía no hay servicios disponibles.'}
          </p>
          <div className={styles.grid} aria-busy={loading}>
            {services?.map((service, index) => (
              <Reveal key={service.slug} delay={index * 60} className={styles.gridItem}>
                <ServiceCard service={service} variant="media" index={index} />
              </Reveal>
            ))}
          </div>
        </div>
      </section>

      <section className={`section blueprint-grid ${styles.method}`}>
        <div className="container">
          <Reveal>
            <SectionHeading eyebrow="Metodología" title="Tres pasos, cero sorpresas" />
          </Reveal>
          <div className={styles.methodGrid}>
            {METHOD_STEPS.map((step, index) => (
              <Reveal key={step.number} delay={index * 80}>
                <article className={styles.methodCard}>
                  <span className={styles.methodNumber}>{step.number}</span>
                  <h3 className={styles.methodTitle}>{step.title}</h3>
                  <p className={styles.methodText}>{step.description}</p>
                </article>
              </Reveal>
            ))}
          </div>
        </div>
      </section>

      <section className={`section blueprint-grid ${styles.faq}`}>
        <div className="container">
          <Reveal>
            <SectionHeading eyebrow="Preguntas frecuentes" title="Lo que suelen preguntarnos" />
          </Reveal>
          <Reveal delay={80} className={styles.faqList}>
            {faqs.loading && <p>Cargando preguntas frecuentes…</p>}
            <p role="status" className={faqs.error || faqs.data?.length === 0 ? undefined : 'sr-only'}>
              {faqs.error && 'No pudimos cargar las preguntas frecuentes.'}
              {faqs.data?.length === 0 && 'Todavía no hay preguntas frecuentes.'}
            </p>
            {faqs.data?.length > 0 && <Accordion items={faqs.data} />}
          </Reveal>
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
