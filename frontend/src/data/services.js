export const SERVICES = [
  {
    slug: 'frontend',
    title: 'Desarrollo Frontend',
    shortTitle: 'Frontend',
    excerpt: 'React y TypeScript. Interfaces rápidas y accesibles.',
    icon: 'code',
    image: '/images/frontend.png',
    idealFor: 'Productos con interfaz compleja',
    duration: '4–8 semanas',
    summary:
      'Interfaces rápidas, accesibles y mantenibles con React y TypeScript. Construimos el frontend como un sistema, no como una suma de pantallas.',
    features: [
      'Componentes reutilizables con React y TypeScript',
      'Estado y datos sin sobrecargar la interfaz',
      'Accesibilidad AA, foco visible y navegación por teclado',
      'Rendimiento medido antes de optimizar',
      'Design system y tokens compartidos con el resto del producto',
      'Pruebas de componentes y de flujos críticos',
    ],
    deliverables: [
      'Aplicación React desplegable',
      'Design system implementado y documentado',
      'Informe de rendimiento y accesibilidad',
    ],
    stack: ['React', 'TypeScript', 'Vite', 'CSS Modules', 'Playwright'],
  },
  {
    slug: 'backend',
    title: 'Backend y APIs',
    shortTitle: 'Backend',
    excerpt: 'Servicios en .NET con datos y seguridad bien resueltos.',
    icon: 'database',
    image: '/images/backend.png',
    idealFor: 'Productos con reglas de negocio y datos sensibles',
    duration: '4–8 semanas',
    summary:
      'Servicios robustos en .NET, con datos y seguridad bien resueltos. Contratos claros y decisiones documentadas antes de exponer un endpoint.',
    features: [
      'APIs HTTP con contratos documentados',
      'Modelo de datos y migraciones controladas',
      'Autenticación, autorización y validación en servidor',
      'Integración con bases de datos relacionales',
      'Colas, tareas en segundo plano y correo transaccional',
      'Pruebas de casos de uso y de integración',
    ],
    deliverables: [
      'API .NET desplegable con OpenAPI',
      'Modelo de datos y migraciones',
      'Documentación de endpoints y errores',
    ],
    stack: ['.NET', 'C#', 'PostgreSQL', 'EF Core', 'Azure'],
  },
  {
    slug: 'devops',
    title: 'DevOps y Cloud',
    shortTitle: 'DevOps',
    excerpt: 'Docker, CI/CD y bases de datos.',
    icon: 'shield',
    image: '/images/devops.png',
    idealFor: 'Equipos que necesitan entregar sin fricción',
    duration: '3–6 semanas',
    summary:
      'Docker, CI/CD y bases de datos para desplegar sin sorpresas. Automatizamos la entrega y dejamos la infraestructura observable.',
    features: [
      'Contenedores Docker para desarrollo y producción',
      'Pipelines de integración y despliegue continuo',
      'Infraestructura como código y entornos reproducibles',
      'Bases de datos administradas con copias verificadas',
      'Métricas, logs y alertas útiles',
      'Guías de operación y respuesta a incidentes',
    ],
    deliverables: [
      'Pipeline CI/CD funcionando',
      'Infraestructura declarada en código',
      'Runbook de operación y respaldo',
    ],
    stack: ['Docker', 'Azure', 'GitHub Actions', 'PostgreSQL', 'Linux'],
  },
  {
    slug: 'ia-fullstack',
    title: 'Full-stack e IA',
    shortTitle: 'Full-stack e IA',
    excerpt: 'Automatizaciones e integración con Google Workspace.',
    icon: 'spark',
    image: '/images/ai.png',
    idealFor: 'Procesos manuales que se pueden automatizar',
    duration: '3–6 semanas',
    summary:
      'Automatizaciones, asistentes e integración con Google Workspace. Sumamos IA donde aporta trazabilidad, no donde decora.',
    features: [
      'Automatizaciones entre formularios, correo y hojas de cálculo',
      'Integración con Google Workspace y APIs internas',
      'Asistentes con contexto acotado y revisión humana',
      'Extracción y clasificación de documentos',
      'Trazabilidad de cada acción automática',
      'Costos y límites medidos antes de escalar',
    ],
    deliverables: [
      'Automatización desplegada y monitoreada',
      'Documentación de flujos y credenciales',
      'Guía de uso para el equipo',
    ],
    stack: ['TypeScript', '.NET', 'Google Workspace', 'OpenAI', 'n8n'],
  },
  {
    slug: 'analisis',
    title: 'Análisis y gestión',
    shortTitle: 'Análisis',
    excerpt: 'Alcance, roadmap y seguimiento con un BA/PM dentro del equipo.',
    icon: 'analysis',
    image: '/images/analysis.png',
    idealFor: 'Productos que necesitan orden antes de escalar',
    duration: '2–4 semanas',
    summary:
      'Alcance, roadmap y seguimiento con un BA/PM dentro del equipo. Traducimos el negocio a un plan ejecutable y lo acompañamos hasta el final.',
    features: [
      'Relevamiento de procesos y requisitos',
      'Alcance por incrementos y criterios de aceptación',
      'Priorización con impacto y esfuerzo',
      'Seguimiento de riesgos y dependencias',
      'Documentación viva para el equipo',
      'Un único punto de contacto con el cliente',
    ],
    deliverables: [
      'Mapa de alcance y roadmap',
      'Historias con criterios de aceptación',
      'Tablero de seguimiento',
    ],
    stack: ['Google Workspace', 'Figma', 'Notion', 'Miro'],
  },
]

export const PROCESS_STEPS = [
  {
    number: '01',
    title: 'Descubrimiento',
    description: 'Entendemos el negocio, los usuarios y las restricciones reales.',
  },
  {
    number: '02',
    title: 'Diseño técnico',
    description: 'Definimos arquitectura, alcance y criterios de entrega.',
  },
  {
    number: '03',
    title: 'Desarrollo',
    description: 'Construimos por incrementos con revisiones y pruebas.',
  },
  {
    number: '04',
    title: 'Despliegue y soporte',
    description: 'Publicamos, medimos y acompañamos la operación.',
  },
]

export const METHOD_STEPS = [
  {
    number: '01',
    title: 'Definimos',
    description: 'Alcance, riesgos y criterios de aceptación antes de tocar código.',
  },
  {
    number: '02',
    title: 'Construimos',
    description: 'Sprints semanales con demo, feedback y decisiones documentadas.',
  },
  {
    number: '03',
    title: 'Desplegamos',
    description: 'CI/CD, monitoreo y soporte para que aguante producción.',
  },
]

export const SERVICE_FAQ = [
  {
    id: 'empezados',
    question: '¿Trabajáis con proyectos ya empezados?',
    answer:
      'Sí. Revisamos el estado, documentamos lo que hay y proponemos un plan para continuar sin romper lo que funciona.',
  },
  {
    id: 'precio',
    question: '¿Cómo fijáis el precio?',
    answer:
      'Por alcance y fases. Empezamos con una discovery corta y un presupuesto cerrado por entrega.',
  },
  {
    id: 'interlocutor',
    question: '¿Quién es mi interlocutor?',
    answer: 'El BA/PM del equipo. Está en las reuniones y en el día a día del proyecto.',
  },
  {
    id: 'lanzamiento',
    question: '¿Qué pasa después del lanzamiento?',
    answer: 'Incluimos un periodo de soporte y podemos quedar para mantenimiento y evolución.',
  },
]

/**
 * @param {string} slug
 */
export function getServiceBySlug(slug) {
  return SERVICES.find((service) => service.slug === slug)
}

export const SERVICE_OPTIONS = SERVICES.map((service) => ({
  value: service.slug,
  label: service.title,
}))
