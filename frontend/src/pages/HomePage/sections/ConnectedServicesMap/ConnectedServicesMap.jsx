import { Link } from 'react-router-dom'
import { CodeIcon, DatabaseIcon, ShieldIcon, SparkIcon, ArrowIcon } from '@/assets/icons'
import { SectionHeading } from '@/components/ui'
import styles from './ConnectedServicesMap.module.css'

const NODES = [
  { slug: 'frontend', label: 'Frontend', icon: CodeIcon, position: styles.topLeft },
  { slug: 'backend', label: 'Backend', icon: DatabaseIcon, position: styles.topRight },
  { slug: 'devops', label: 'DevOps', icon: ShieldIcon, position: styles.right },
  { slug: 'ia-fullstack', label: 'IA', icon: SparkIcon, position: styles.bottomRight },
  { slug: 'analisis', label: 'Gestión', icon: ArrowIcon, position: styles.bottomLeft },
]

export default function ConnectedServicesMap() {
  return (
    <section className={`section ${styles.section} noise`} id="mapa-servicios">
      <div className={`container ${styles.inner}`}>
        <div className={styles.copy}>
          <SectionHeading
            tone="dark"
            eyebrow="Mapa de servicios"
            title="Cinco piezas, un solo sistema"
            description="Cada disciplina se conecta con las demás. Un mismo equipo sostiene el frontend, los datos, la infraestructura y la entrega."
          />
          <p className={styles.note}>
            El núcleo es el equipo de cinco personas. Las conexiones son el trabajo compartido entre
            disciplinas.
          </p>
        </div>

        <div className={styles.map}>
          <svg className={styles.lines} viewBox="0 0 400 400" aria-hidden="true" focusable="false">
            <circle cx="200" cy="200" r="150" />
            <path d="M200 200 120 90M200 200 300 100M200 200 350 220M200 200 280 320M200 200 100 300" />
          </svg>

          <span className={styles.core} aria-hidden="true">
            [5]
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
                  <Icon size={16} />
                </span>
                {node.label}
              </Link>
            )
          })}
        </div>
      </div>
    </section>
  )
}
