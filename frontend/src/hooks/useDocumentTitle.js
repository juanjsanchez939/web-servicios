import { useEffect } from 'react'

const BASE_TITLE = 'Stack-Five'
const BASE_DESCRIPTION = 'Cinco especialistas en React, .NET, DevOps e IA. Software que aguanta producción.'

function setMeta(property, content) {
  let meta = document.querySelector(`meta[property="${property}"]`)
  if (!meta) {
    meta = document.createElement('meta')
    meta.setAttribute('property', property)
    document.head.appendChild(meta)
  }
  const previous = meta.getAttribute('content')
  meta.setAttribute('content', content)
  return previous
}

/**
 * Fija el título, meta description y Open Graph por ruta.
 * @param {string} [title]
 * @param {string} [description]
 */
export function useDocumentTitle(title, description) {
  useEffect(() => {
    const fullTitle = title ? `${title} · ${BASE_TITLE}` : `${BASE_TITLE} · Estudio de producto`
    const desc = description || BASE_DESCRIPTION

    document.title = fullTitle

    // Meta description
    let metaDesc = document.querySelector('meta[name="description"]')
    if (!metaDesc) {
      metaDesc = document.createElement('meta')
      metaDesc.setAttribute('name', 'description')
      document.head.appendChild(metaDesc)
    }
    const prevDesc = metaDesc.getAttribute('content')
    metaDesc.setAttribute('content', desc)

    // Open Graph
    const prevOgTitle = setMeta('og:title', fullTitle)
    const prevOgDesc = setMeta('og:description', desc)

    return () => {
      if (prevDesc) metaDesc.setAttribute('content', prevDesc)
      if (prevOgTitle) setMeta('og:title', prevOgTitle)
      if (prevOgDesc) setMeta('og:description', prevOgDesc)
    }
  }, [title, description])
}
