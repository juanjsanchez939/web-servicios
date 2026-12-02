import styles from './HeroConsole.module.css'

const LINES = [
  { text: '$ stack-five deploy --prod', tone: 'command' },
  { text: '› build      frontend', tone: 'muted' },
  { text: '  ✓ space grotesk', tone: 'ok' },
  { text: '  ✓ jetbrains mono', tone: 'ok' },
  { text: '› test       suite', tone: 'muted' },
  { text: '  ✓ componentes', tone: 'ok' },
  { text: '  ✓ rutas', tone: 'ok' },
  { text: '› deploy     producción', tone: 'muted' },
  { text: '  ● live', tone: 'signal' },
  { text: '● sistema operativo', tone: 'signal' },
]

export default function HeroConsole() {
  return (
    <div className={styles.console} aria-hidden="true">
      <div className={styles.bar}>
        <span className={styles.dot} />
        <span className={styles.dot} />
        <span className={styles.dot} />
        <span className={styles.file}>deploy.log</span>
        <span className={styles.live}>live</span>
      </div>

      <div className={styles.body}>
        {LINES.map((line, index) => (
          <p
            key={line.text}
            className={`${styles.line} ${styles[line.tone]}`}
            style={{ '--i': index }}
          >
            {line.text}
          </p>
        ))}
      </div>

      <div className={styles.footer}>
        <span>stack-five@prod</span>
        <span className={styles.cursor} />
      </div>
    </div>
  )
}
