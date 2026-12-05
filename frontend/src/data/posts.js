export const POSTS = [
  {
    slug: 'react-que-va-a-crecer',
    title: 'Cómo estructuramos una app React que va a crecer',
    excerpt:
      'Qué decisiones tomamos antes de escribir el primer componente para que el proyecto no se vuelva difícil de tocar.',
    category: 'React',
    date: '12 nov 2026',
    publishedAt: '2026-11-12',
    readTime: '6 min',
    author: 'lucas-fuentes',
    image: '/images/frontend.png',
    featured: true,
    body: [
      {
        type: 'p',
        text: 'Una aplicación React no se vuelve difícil por la cantidad de componentes, sino por las decisiones que quedaron implícitas. Antes de escribir código definimos dónde vive el estado, cómo se obtienen los datos y qué partes son intercambiables.',
      },
      { type: 'h2', text: 'Separar datos, vista y navegación' },
      {
        type: 'p',
        text: 'Las vistas no llaman directamente a la API. Pasan por una capa de servicios con contratos estables. Así podemos construir la interfaz con mocks y cambiar la fuente de datos sin reescribir pantallas.',
      },
      { type: 'h3', text: 'Componentes con una sola responsabilidad' },
      {
        type: 'p',
        text: 'Un componente que mezcla obtención de datos, formato y presentación es difícil de probar. Preferimos componentes de presentación pequeños y contenedores explícitos.',
      },
      {
        type: 'code',
        text: 'export function ServiceCard({ service }) {\n  return <Card title={service.title} href={service.href} />\n}',
      },
      {
        type: 'ul',
        items: [
          'Servicios aislados para cada recurso',
          'Hooks para estado compartido, no para todo',
          'Rutas declaradas en un único lugar',
        ],
      },
      {
        type: 'quote',
        text: 'Si no sabés dónde vive un dato, el problema no es React: es la estructura.',
      },
      { type: 'h2', text: 'Medir antes de optimizar' },
      {
        type: 'p',
        text: 'Agregamos presupuesto de rendimiento desde el inicio. Sin una medición previa, cualquier optimización es una apuesta.',
      },
    ],
  },
  {
    slug: 'apis-dotnet-antes-de-exponer',
    title: 'APIs en .NET: lo que revisamos antes de exponer un endpoint',
    excerpt:
      'Contratos, errores y autorización. Una lista corta que evita la mayoría de los incidentes evitables.',
    category: '.NET',
    date: '28 oct 2026',
    publishedAt: '2026-10-28',
    readTime: '7 min',
    author: 'rodrigo-rivera',
    image: '/images/backend.png',
    body: [
      {
        type: 'p',
        text: 'Un endpoint nuevo es una promesa pública. Antes de exponerlo revisamos qué recibe, qué devuelve y qué pasa cuando algo falla.',
      },
      { type: 'h2', text: 'Contrato primero' },
      {
        type: 'p',
        text: 'Definimos el contrato y los errores posibles antes de implementar. Si el cliente tiene que adivinar qué significa un 400, el contrato está incompleto.',
      },
      {
        type: 'ul',
        items: [
          'Validación de entrada en servidor',
          'Errores con formato estable',
          'Autorización por recurso, no solo por sesión',
        ],
      },
      { type: 'h3', text: 'Datos consistentes' },
      {
        type: 'p',
        text: 'Las migraciones se revisan como código y se prueban contra una copia realista. Un cambio de esquema sin plan de vuelta atrás es una deuda cara.',
      },
      {
        type: 'quote',
        text: 'La seguridad no es una capa final: es una decisión de diseño.',
      },
    ],
  },
  {
    slug: 'docker-limites-en-produccion',
    title: 'Docker en producción: límites de recursos y qué mirar primero',
    excerpt:
      'Los contenedores sin límites compiten por la misma máquina. Así lo resolvimos sin complicar la operación.',
    category: 'DevOps',
    date: '9 oct 2026',
    publishedAt: '2026-10-09',
    readTime: '5 min',
    author: 'juan-sanchez',
    image: '/images/devops.png',
    body: [
      {
        type: 'p',
        text: 'Un contenedor sin límites puede consumir toda la memoria del host y arrastrar al resto de los servicios. El problema aparece en el peor momento.',
      },
      { type: 'h2', text: 'Límites explícitos' },
      {
        type: 'p',
        text: 'Definimos requests y limits por servicio, y ajustamos con métricas reales. Sin observabilidad, los límites son adivinanzas.',
      },
      {
        type: 'ul',
        items: ['Límites de memoria por contenedor', 'Alertas de reinicios', 'Copias de seguridad verificadas'],
      },
      { type: 'h3', text: 'Un pipeline que se pueda leer' },
      {
        type: 'p',
        text: 'El pipeline tiene pasos con nombres claros y falla rápido. Si algo se rompe, cualquiera del equipo entiende dónde mirar.',
      },
    ],
  },
  {
    slug: 'automatizaciones-ia-que-ahorran',
    title: 'Automatizaciones con IA que sí ahorran tiempo',
    excerpt:
      'Tres criterios para decidir qué automatizar y qué conviene dejar en manos de una persona.',
    category: 'IA',
    date: '21 sep 2026',
    publishedAt: '2026-09-21',
    readTime: '6 min',
    author: 'rodrigo-alamino',
    image: '/images/ai.png',
    body: [
      {
        type: 'p',
        text: 'La IA sirve cuando la tarea es repetitiva, el contexto se puede acotar y el resultado se puede revisar. Fuera de ahí, suele agregar ruido.',
      },
      { type: 'h2', text: 'Empezar por el flujo, no por el modelo' },
      {
        type: 'p',
        text: 'Antes de elegir una herramienta, dibujamos el proceso completo. Muchas veces la mayor mejora está en ordenar la entrada de datos.',
      },
      {
        type: 'ul',
        items: [
          'Tareas con criterio de éxito verificable',
          'Revisión humana en decisiones sensibles',
          'Registro de cada acción automática',
        ],
      },
      {
        type: 'quote',
        text: 'Automatizar un proceso desordenado solo produce errores más rápido.',
      },
    ],
  },
  {
    slug: 'rendimiento-medir-antes-de-optimizar',
    title: 'Rendimiento frontend: medir antes de optimizar',
    excerpt:
      'Qué métricas miramos y por qué el tamaño del bundle no cuenta toda la historia.',
    category: 'Rendimiento',
    date: '2 sep 2026',
    publishedAt: '2026-09-02',
    readTime: '5 min',
    author: 'lucas-fuentes',
    image: '/images/hero-studio.png',
    body: [
      {
        type: 'p',
        text: 'Una página puede pesar poco y sentirse lenta. La diferencia está en cuándo se descarga, se interpreta y se pinta cada recurso.',
      },
      { type: 'h2', text: 'Métricas que importan' },
      {
        type: 'p',
        text: 'Miramos LCP, INP y CLS en dispositivos y redes reales. Un laboratorio rápido no reemplaza la experiencia del usuario.',
      },
      {
        type: 'ul',
        items: ['Imágenes con tamaño correcto', 'Fuentes con display swap', 'JavaScript diferido por ruta'],
      },
      { type: 'h3', text: 'Optimizar con evidencia' },
      {
        type: 'p',
        text: 'Cada cambio se mide antes y después. Si la mejora no aparece en los datos, no era el cuello de botella.',
      },
    ],
  },
  {
    slug: 'del-backlog-al-roadmap',
    title: 'Del backlog al roadmap: cómo priorizamos con el cliente',
    excerpt:
      'Un backlog ordenado por impacto y esfuerzo evita discusiones circulares y fechas inventadas.',
    category: 'Producto',
    date: '14 ago 2026',
    publishedAt: '2026-08-14',
    readTime: '6 min',
    author: 'angela-publiese',
    image: '/images/analysis.png',
    body: [
      {
        type: 'p',
        text: 'Priorizar no es elegir todo lo urgente. Es acordar qué problema resolvemos primero y qué queda explícitamente afuera.',
      },
      { type: 'h2', text: 'Impacto, esfuerzo y riesgo' },
      {
        type: 'p',
        text: 'Cada ítem tiene una hipótesis de impacto y una estimación de esfuerzo. Los riesgos técnicos se adelantan antes de comprometer fechas.',
      },
      {
        type: 'ul',
        items: [
          'Un objetivo por incremento',
          'Criterios de aceptación antes de programar',
          'Revisión de alcance al cerrar cada etapa',
        ],
      },
      {
        type: 'quote',
        text: 'Un roadmap sin criterios de aceptación es una lista de deseos.',
      },
    ],
  },
]

/**
 * @param {string} slug
 */
export function getPostBySlug(slug) {
  return POSTS.find((post) => post.slug === slug)
}

/**
 * @param {string} slug
 * @param {number} [limit=3]
 */
export function getRelatedPosts(slug, limit = 3) {
  const current = getPostBySlug(slug)
  if (!current) return []

  const sameCategory = POSTS.filter((post) => post.slug !== slug && post.category === current.category)
  const others = POSTS.filter((post) => post.slug !== slug && post.category !== current.category)

  return [...sameCategory, ...others].slice(0, limit)
}

export const FEATURED_POST = POSTS.find((post) => post.featured) ?? POSTS[0]

export const BLOG_CATEGORIES = ['Todos', ...new Set(POSTS.map((post) => post.category))]
