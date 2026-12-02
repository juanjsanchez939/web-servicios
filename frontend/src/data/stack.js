/**
 * Stack principal del estudio. El orden cuenta la historia:
 * MERN → .NET → DevOps → datos → IA.
 */
export const TECH_STACK = [
  { name: 'React', icon: 'react' },
  { name: 'Node.js', icon: 'nodedotjs' },
  { name: 'Express', icon: 'express' },
  { name: 'MongoDB', icon: 'mongodb' },
  { name: '.NET', icon: 'dotnet' },
  { name: 'TypeScript', icon: 'typescript' },
  { name: 'Docker', icon: 'docker' },
  { name: 'VPS', icon: 'server' },
  { name: 'Postman', icon: 'postman' },
  { name: 'SSH', icon: 'lock' },
  { name: 'PostgreSQL', icon: 'postgresql' },
  { name: 'MySQL', icon: 'mysql' },
  { name: 'Claude', icon: 'claude' },
  { name: 'GPT', icon: 'spark' },
  { name: 'Gemini', icon: 'googlegemini' },
]

const NAME_TO_ICON = {
  React: 'react',
  'React 19': 'react',
  TypeScript: 'typescript',
  '.NET': 'dotnet',
  'C#': 'dotnet',
  Docker: 'docker',
  PostgreSQL: 'postgresql',
  MySQL: 'mysql',
  MongoDB: 'mongodb',
  Express: 'express',
  'Node.js': 'nodedotjs',
  VPS: 'server',
  SSH: 'lock',
  Postman: 'postman',
  Playwright: 'playwright',
  Vite: 'vite',
  'CSS Modules': 'cssmodules',
  'GitHub Actions': 'githubactions',
  Claude: 'claude',
  GPT: 'spark',
  OpenAI: 'spark',
  Gemini: 'googlegemini',
}

/**
 * Devuelve la clave de icono para un nombre de tecnología.
 * @param {string} name
 */
export function iconForName(name) {
  return NAME_TO_ICON[name]
}
