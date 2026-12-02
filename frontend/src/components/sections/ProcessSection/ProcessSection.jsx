import { SectionHeading, Step } from '@/components/ui'
import styles from './ProcessSection.module.css'

/**
 * Proceso de trabajo en pasos numerados.
 * @param {Object} props
 * @param {Array<{number:string, title:string, description:string}>} props.steps
 * @param {string} [props.eyebrow]
 * @param {string} [props.title]
 * @param {string} [props.description]
 */
export default function ProcessSection({
  steps,
  eyebrow = 'Proceso',
  title = 'Cómo trabajamos',
  description = 'Cuatro etapas, con entregables claros en cada una.',
}) {
  return (
    <section className={`section ${styles.section}`} id="proceso">
      <div className="container">
        <SectionHeading eyebrow={eyebrow} title={title} description={description} />
        <ol className={styles.grid}>
          {steps.map((step) => (
            <Step key={step.number} number={step.number} title={step.title} description={step.description} />
          ))}
        </ol>
      </div>
    </section>
  )
}
