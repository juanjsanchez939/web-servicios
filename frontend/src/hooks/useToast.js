import { useState } from 'react'

/**
 * Estado de una notificación flotante.
 */
export function useToast() {
  const [toast, setToast] = useState(null)

  function showToast(next) {
    setToast(next)
  }

  function hideToast() {
    setToast(null)
  }

  return { toast, showToast, hideToast }
}
