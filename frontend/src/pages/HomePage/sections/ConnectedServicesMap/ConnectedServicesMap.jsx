import { Link } from 'react-router-dom'
import { CodeIcon, DatabaseIcon, ShieldIcon, SparkIcon, ArrowIcon } from '@/assets/icons'
import { SectionHeading } from '@/components/ui'
import styles from './ConnectedServicesMap.module.css'

const NODES = [
  { slug: 'frontend', label: 'Frontend', meta: 'interfaz', icon: CodeIcon, position: styles.topLeft },
  { slug: 'backend', label: 'Backend', meta: 'datos', icon: DatabaseIcon, position: styles.topRight },
  { slug: 'devops', label: 'DevOps', meta: 'entrega', icon: ShieldIcon, position: styles.right },
  { slug: 'ia-fullstack', label: 'IA', meta: 'automatización', icon: SparkIcon, position: styles.bottomRight },
  { slug: 'analisis', label: 'Gestión', meta: 'alcance', icon: ArrowIcon, position: styles.bottomLeft },
]

export default function ConnectedServicesMap() {
  return (
    <section className={`section ${styles.section} noise`} id="mapa-servicios">
      <div className={`container ${styles.inner}`}>
        <div className={styles.copy}>
          <SectionHeading
            tone="dark"
            eyebrow="// sistema · servicios"
            title="Cinco piezas, un solo sistema"
            description="Cada disciplina se conecta con las demás. Un mismo equipo sostiene el frontend, los datos, la infraestructura y la entrega."
          />
          <p className={styles.note}>
            El núcleo es el equipo de cinco personas. Las conexiones son el trabajo compartido entre
            disciplinas.
          </p>
        </div>

        <div className={styles.map}>
          <span className={styles.mapLabel} aria-hidden="true">
            system.map / live
          </span>

          <svg className={styles.lines} viewBox="0 0 400 400" aria-hidden="true" focusable="false">
            <circle className={styles.orbit} cx="200" cy="200" r="168" />
            <circle className={styles.orbitInner} cx="200" cy="200" r="118" />
            <path d="M200 200 120 90M200 200 300 100M200 200 350 220M200 200 280 320M200 200 100 300" />
          </svg>

          <span className={styles.core} aria-hidden="true">
            <span className={styles.corePulse} />
            <span className={styles.coreValue}>5</span>
            <span className={styles.coreLabel}>equipo</span>
          </span>

          {NODES.map((node) => {
            const Icon = node.icon
            return (
              <Link
                key={node.slug}
                to={`/servicios/${node.slug}`}
                className={`${styles.node} ${node.position}`}
              >
                <span className={styles.nodeIcon} aria-hidden="true">
                  <Icon size={22} />
                </span>
                <span className={styles.nodeText}>
                  <span className={styles.nodeLabel}>{node.label}</span>
                  <span className={styles.nodeMeta}>{node.meta}</span>
                </span>
              </Link>
            )
          })}
        </div>
      </div>
    </section>
  )
}
