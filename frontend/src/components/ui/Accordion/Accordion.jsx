import { useId, useState } from 'react'
import { ArrowIcon } from '@/assets/icons'
import styles from './Accordion.module.css'

/**
 * Acordeón accesible para FAQ.
 * @param {Object} props
 * @param {Array<{id:string, question:string, answer:React.ReactNode}>} props.items
 * @param {string|null} [props.defaultOpenId]
 */
export default function Accordion({ items, defaultOpenId = null }) {
  const uid = useId()
  const [openId, setOpenId] = useState(defaultOpenId ?? items[0]?.id ?? null)

  return (
    <div className={styles.list}>
      {items.map((item) => {
        const isOpen = openId === item.id
        const triggerId = `${uid}-${item.id}-trigger`
        const panelId = `${uid}-${item.id}-panel`

        return (
          <div key={item.id} className={styles.item}>
            <button
              type="button"
              id={triggerId}
              className={`${styles.trigger} ${isOpen ? styles.open : ''}`}
              aria-expanded={isOpen}
              aria-controls={panelId}
              onClick={() => setOpenId(isOpen ? null : item.id)}
            >
              <span>{item.question}</span>
              <ArrowIcon className={styles.icon} />
            </button>
            <div
              id={panelId}
              role="region"
              aria-labelledby={triggerId}
              className={styles.panel}
              hidden={!isOpen}
            >
              {item.answer}
            </div>
          </div>
        )
      })}
    </div>
  )
}
