import { Breadcrumbs } from '@/components/ui'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import { LEGAL_UPDATED } from '@/data/legal'
import styles from './LegalDocumentLayout.module.css'

/**
 * Layout de documento legal con índice lateral.
 * @param {{doc: {eyebrow:string, title:string, intro:string, sections: Array<{heading:string, paragraphs:string[]}>}}} props
 */
export default function LegalDocumentLayout({ doc }) {
  useDocumentTitle(doc.title, doc.intro)

  return (
    <article className={`blueprint-grid ${styles.page}`}>
      <div className="container">
        <Breadcrumbs
          items={[
            { label: 'Inicio', href: '/' },
            { label: doc.title },
          ]}
        />

        <p className={styles.eyebrow}>{doc.eyebrow}</p>
        <h1 className={`type-h1 ${styles.title}`}>{doc.title}</h1>
        <p className={styles.updated}>{LEGAL_UPDATED}</p>

        <div className={styles.grid}>
          <aside className={styles.index} aria-label="En esta página">
            <p className={styles.indexLabel}>En esta página</p>
            <ul className={styles.indexList}>
              {doc.sections.map((section, index) => (
                <li key={section.heading}>
                  <a href={`#seccion-${index + 1}`}>{section.heading}</a>
                </li>
              ))}
            </ul>
          </aside>

          <div className={styles.body}>
            <p className={styles.intro}>{doc.intro}</p>
            {doc.sections.map((section, index) => (
              <section key={section.heading} id={`seccion-${index + 1}`} className={styles.section}>
                <h2 className={styles.sectionTitle}>{section.heading}</h2>
                {section.paragraphs.map((paragraph) => (
                  <p key={paragraph} className={styles.paragraph}>
                    {paragraph}
                  </p>
                ))}
              </section>
            ))}
          </div>
        </div>
      </div>
    </article>
  )
}
