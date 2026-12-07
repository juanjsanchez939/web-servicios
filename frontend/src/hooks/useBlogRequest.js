import { useEffect, useState } from 'react'

const pending = { data: null, error: null, loading: true }

export function useBlogRequest(request) {
  const [result, setResult] = useState(null)

  useEffect(() => {
    const controller = new AbortController()

    request(controller.signal).then(
      (data) => {
        if (!controller.signal.aborted) setResult({ request, data, error: null, loading: false })
      },
      (error) => {
        if (!controller.signal.aborted) setResult({ request, data: null, error, loading: false })
      },
    )

    return () => controller.abort()
  }, [request])

  return result?.request === request ? result : { ...pending, previousData: result?.data }
}
