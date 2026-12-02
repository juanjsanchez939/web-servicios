import { useEffect } from 'react'

const BASE_TITLE = 'Stack-Five'

/**
 * Fija el título y la meta description por ruta.
 * @param {string} [title]
 * @param {string} [description]
 */
export function useDocumentTitle(title, description) {
  useEffect(() => {
    document.title = title ? `${title} · ${BASE_TITLE}` : `${BASE_TITLE} · Estudio de producto`

    if (!description) return undefined

    let meta = document.querySelector('meta[name="description"]')
    if (!meta) {
      meta = document.createElement('meta')
      meta.setAttribute('name', 'description')
      document.head.appendChild(meta)
    }

    const previous = meta.getAttribute('content')
    meta.setAttribute('content', description)

    return () => {
      if (previous) meta.setAttribute('content', previous)
    }
  }, [title, description])
}
