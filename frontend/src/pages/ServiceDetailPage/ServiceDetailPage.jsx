import { useCallback } from 'react'
import { Link, useParams } from 'react-router-dom'
import { Button, Breadcrumbs, ResponsiveImage, SectionHeading, TechPill } from '@/components/ui'
import CTABand from '@/components/sections/CTABand/CTABand'
import ProcessSection from '@/components/sections/ProcessSection/ProcessSection'
import { CheckIcon } from '@/assets/icons'
import { PROCESS_STEPS } from '@/data/services'
import { iconForName } from '@/data/stack'
import { useApiRequest } from '@/hooks/useApiRequest'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import { ApiError } from '@/services/apiClient'
import { readService } from '@/services/servicesService'
import styles from './ServiceDetailPage.module.css'

export default function ServiceDetailPage() {
  const { slug } = useParams()
  const loadService = useCallback((signal) => readService(slug, signal), [slug])
  const { data: service, error, loading } = useApiRequest(loadService)
  const notFound = error instanceof ApiError && error.status === 404
  const title = service?.title ?? (notFound ? 'Servicio no encontrado' : 'Detalle del servicio')

  useDocumentTitle(
    title,
    service?.summary,
  )

  if (!service) {
    return (
      <section className={`section ${styles.notFound}`}>
        <div className="container">
          <h1 className="type-h1">{title}</h1>
          {loading && <p className={styles.notFoundText}>Cargando servicio…</p>}
          <p role="status" className={error ? styles.notFoundText : 'sr-only'}>
            {notFound && 'El servicio que buscas no existe o cambió de nombre. Puedes ver el listado completo.'}
            {error && !notFound && 'No pudimos cargar el servicio. Intenta de nuevo más tarde.'}
          </p>
          <Button href="/servicios">Ver servicios</Button>
        </div>
      </section>
    )
  }

  return (
    <>
      <section className={styles.hero}>
        <div className="container">
          <Breadcrumbs
            tone="dark"
            items={[
              { label: 'Inicio', href: '/' },
              { label: 'Servicios', href: '/servicios' },
              { label: service.title },
            ]}
          />

          <div className={styles.heroGrid}>
            <div className={styles.copy}>
              <p className={styles.eyebrow}>Servicio</p>
              <h1 className={`type-display ${styles.title}`}>{service.title}</h1>
              <p className={styles.summary}>{service.summary}</p>
              <div className={styles.actions}>
                <Button href="/contacto">Hablemos</Button>
                <Button href="/servicios" variant="secondary" onDark>
                  Ver servicios
                </Button>
              </div>
            </div>

            <aside className={styles.panel} aria-label="Resumen del servicio">
              <p className={styles.panelLabel}>Resumen</p>
              <dl className={styles.panelRows}>
                <div className={styles.panelRow}>
                  <dt>Ideal para</dt>
                  <dd>{service.idealFor}</dd>
                </div>
                <div className={styles.panelRow}>
                  <dt>Stack</dt>
                  <dd>{service.stack.slice(0, 2).join(' · ')}</dd>
                </div>
                <div className={styles.panelRow}>
                  <dt>Entrega</dt>
                  <dd>{service.duration}</dd>
                </div>
              </dl>
              <p className={styles.panelNote}>Incluye discovery y handoff al equipo.</p>
            </aside>
          </div>
        </div>
      </section>

      <div className="container">
        <div className={styles.band}>
          <ResponsiveImage src={service.image} alt="" />
        </div>
      </div>

      <section className={`section blueprint-grid ${styles.includes}`}>
        <div className="container">
          <SectionHeading eyebrow="Alcance" title="Qué incluye" />
          <ul className={styles.checklist}>
            {service.features.map((feature) => (
              <li key={feature} className={styles.checkItem}>
                <span className={styles.check} aria-hidden="true">
                  <CheckIcon size={15} />
                </span>
                {feature}
              </li>
            ))}
          </ul>
        </div>
      </section>

      <section className={`section blueprint-grid ${styles.deliverables}`}>
        <div className="container">
          <SectionHeading eyebrow="Entregables" title="Lo que queda en tus manos" />
          <div className={styles.deliverablesGrid}>
            {service.deliverables.map((item, index) => (
              <article key={item} className={styles.deliverable}>
                <span className={styles.deliverableNumber}>{String(index + 1).padStart(2, '0')}</span>
                <h3 className={styles.deliverableTitle}>{item}</h3>
              </article>
            ))}
          </div>

          <div className={styles.stack}>
            <p className={styles.stackLabel}>Stack habitual</p>
            <ul className={styles.stackList}>
              {service.stack.map((tech) => (
                <li key={tech} className={styles.stackPill}>
                  <TechPill name={tech} icon={iconForName(tech)} size="sm" />
                </li>
              ))}
            </ul>
          </div>
        </div>
      </section>

      <ProcessSection
        steps={PROCESS_STEPS}
        eyebrow="Proceso"
        title="Cómo encaramos este servicio"
        description="Las mismas cuatro etapas en todos los proyectos, con entregables claros."
      />

      <section className={styles.related}>
        <div className="container">
          <p className={styles.relatedLabel}>Caso relacionado</p>
          <h2 className={`type-h2 ${styles.relatedTitle}`}>El primer caso está en preparación</h2>
          <p className={styles.relatedText}>
            Solo publicamos casos con autorización y datos verificables. Mientras tanto, podemos
            mostrarte el proceso en una llamada.
          </p>
          <Link className={styles.relatedLink} to="/#proyectos">
            Ver proyectos
          </Link>
        </div>
      </section>

      <CTABand
        title={`¿Necesitas ${service.shortTitle.toLowerCase()}?`}
        description="Cuéntanos el contexto y te proponemos un siguiente paso concreto."
      />
    </>
  )
}
