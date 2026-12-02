import { useEffect } from 'react'
import { useLocation } from 'react-router-dom'

const MAX_ATTEMPTS = 24
const RETRY_MS = 50

export default function ScrollToTop() {
  const { pathname, hash } = useLocation()

  useEffect(() => {
    if (!hash) {
      window.scrollTo({ top: 0, left: 0, behavior: 'instant' })
      return undefined
    }

    const id = hash.replace('#', '')
    let cancelled = false
    let attempts = 0

    function tryScroll() {
      if (cancelled) return

      const target = document.getElementById(id)
      if (target) {
        target.scrollIntoView({ behavior: 'smooth', block: 'start' })
        return
      }

      attempts += 1
      if (attempts < MAX_ATTEMPTS) setTimeout(tryScroll, RETRY_MS)
    }

    tryScroll()

    return () => {
      cancelled = true
    }
  }, [pathname, hash])

  return null
}
