export const TEAM = [
  {
    slug: 'angela-pugliese',
    name: 'Ángela Pugliese',
    role: 'BA/PM · Analista y Project Manager',
    shortRole: 'BA/PM',
    image: '/images/role-pm.png',
    bio: 'Convierte el negocio en alcance ejecutable y coordina el proyecto.',
    skills: ['Relevamiento', 'Alcance y roadmap', 'Priorización', 'Documentación'],
    tools: ['Google Workspace', 'Notion', 'Figma', 'Miro'],
    contributions: [
      'Un único punto de contacto para el cliente',
      'Criterios de aceptación claros antes de programar',
      'Seguimiento de riesgos y dependencias',
    ],
  },
  {
    slug: 'rodrigo-rivera',
    name: 'Rodrigo Rivera',
    role: 'Backend Engineer · .NET',
    shortRole: 'Backend',
    image: '/images/role-backend.png',
    bio: 'Diseña servicios y modelos de datos que aguantan producción sin sorpresas.',
    skills: ['APIs HTTP', 'Modelo de datos', 'Seguridad', 'Pruebas de integración'],
    tools: ['.NET', 'C#', 'PostgreSQL', 'EF Core', 'Azure'],
    contributions: [
      'Contratos de API documentados',
      'Migraciones controladas',
      'Validación y autorización en servidor',
    ],
  },
  {
    slug: 'lucas-fuentes',
    name: 'Lucas Fuentes',
    role: 'Frontend Engineer · React/TS',
    shortRole: 'Frontend',
    image: '/images/role-frontend.png',
    bio: 'Construye interfaces rápidas y accesibles con componentes reutilizables.',
    skills: ['React', 'TypeScript', 'Accesibilidad', 'Rendimiento'],
    tools: ['React', 'Vite', 'CSS Modules', 'Storybook', 'Playwright'],
    contributions: [
      'Design system implementado',
      'Navegación por teclado y foco visible',
      'Medición de rendimiento antes de optimizar',
    ],
  },
  {
    slug: 'rodrigo-canadas',
    name: 'Rodrigo Cañadas',
    role: 'Full-stack & IA',
    shortRole: 'Full-stack e IA',
    image: '/images/role-fullstack.png',
    bio: 'Conecta frontend, backend y automatizaciones para eliminar trabajo manual.',
    skills: ['Integraciones', 'Automatización', 'IA aplicada', 'Full-stack'],
    tools: ['TypeScript', '.NET', 'Google Workspace', 'OpenAI', 'n8n'],
    contributions: [
      'Automatizaciones con revisión humana',
      'Integraciones con herramientas del cliente',
      'Costos y límites medidos antes de escalar',
    ],
  },
  {
    slug: 'juan-sanchez',
    name: 'Juan Sanchez',
    role: 'DevOps & Cloud',
    shortRole: 'DevOps',
    image: '/images/role-devops.png',
    bio: 'Deja la infraestructura reproducible, observable y con respaldos comprobados.',
    skills: ['Contenedores', 'CI/CD', 'Cloud', 'Observabilidad'],
    tools: ['Docker', 'Azure', 'GitHub Actions', 'PostgreSQL', 'Linux'],
    contributions: [
      'Pipelines de entrega automatizados',
      'Infraestructura declarada en código',
      'Runbook de operación y respaldo',
    ],
  },
]

const legacySlugs = new Map([
  ['angela-publiese', 'angela-pugliese'],
  ['rodrigo-alamino', 'rodrigo-canadas'],
])

/**
 * @param {string} slug
 */
export function getMemberBySlug(slug) {
  const canonicalSlug = legacySlugs.get(slug) ?? slug
  return TEAM.find((member) => member.slug === canonicalSlug)
}
