import { SectionHeading } from '@/components/ui'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import ContactForm from './components/ContactForm/ContactForm'
import ContactInfoPanel from './components/ContactInfoPanel/ContactInfoPanel'
import styles from './ContactPage.module.css'

const NEXT_STEPS = [
  {
    number: '01',
    title: 'Respondemos',
    description: 'En menos de 24 horas laborables, con preguntas concretas o una fecha.',
  },
  {
    number: '02',
    title: 'Llamada de 30 min',
    description: 'Entendemos el contexto y vemos si encajamos.',
  },
  {
    number: '03',
    title: 'Propuesta',
    description: 'Alcance, equipo, plazos y precio por fases.',
  },
]

export default function ContactPage() {
  useDocumentTitle(
    'Contacto',
    'Cuéntanos qué quieres construir. Respondemos en menos de 24 horas laborables.',
  )

  return (
    <>
      <section className={styles.hero}>
        <span className={styles.glow} aria-hidden="true" />
        <div className={`container ${styles.heroInner}`}>
          <p className={styles.eyebrow}>Contacto</p>
          <h1 className={`type-display ${styles.title}`}>Cuéntanos qué quieres construir</h1>
          <p className={styles.subtitle}>
            Completa el formulario o escríbenos directamente. Respondemos en menos de 24 horas
            laborables.
          </p>
        </div>
      </section>

      <section className={`section blueprint-grid ${styles.formSection}`}>
        <div className={`container ${styles.grid}`}>
          <ContactForm />
          <ContactInfoPanel />
        </div>
      </section>

      <section className={`section blueprint-grid ${styles.next}`}>
        <div className="container">
          <SectionHeading eyebrow="Qué pasa después" title="Tres pasos, sin letra pequeña" />
          <div className={styles.steps}>
            {NEXT_STEPS.map((step) => (
              <article key={step.number} className={styles.step}>
                <span className={styles.stepNumber}>{step.number}</span>
                <h3 className={styles.stepTitle}>{step.title}</h3>
                <p className={styles.stepText}>{step.description}</p>
              </article>
            ))}
          </div>
        </div>
      </section>
    </>
  )
}
