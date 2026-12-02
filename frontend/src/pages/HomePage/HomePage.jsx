import { useDocumentTitle } from '@/hooks/useDocumentTitle'

export default function HomePage() {
  useDocumentTitle(
    'Estudio de producto',
    'Stack-Five: cinco especialistas en React, .NET, DevOps e IA.',
  )

  return (
    <section className="container section">
      <h1 className="type-display">Software a medida, del frontend al despliegue.</h1>
    </section>
  )
}
