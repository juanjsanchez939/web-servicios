import {
  siClaude,
  siCssmodules,
  siDocker,
  siDotnet,
  siExpress,
  siGithubactions,
  siGooglegemini,
  siLinux,
  siMongodb,
  siMysql,
  siNodedotjs,
  siPostgresql,
  siPostman,
  siReact,
  siTypescript,
  siVite,
} from 'simple-icons'
import { LockIcon, ServerIcon, SparkIcon } from '@/assets/icons'

const BRAND_ICONS = {
  react: siReact,
  typescript: siTypescript,
  dotnet: siDotnet,
  docker: siDocker,
  postgresql: siPostgresql,
  mysql: siMysql,
  mongodb: siMongodb,
  express: siExpress,
  nodedotjs: siNodedotjs,
  claude: siClaude,
  googlegemini: siGooglegemini,
  postman: siPostman,
  linux: siLinux,
  githubactions: siGithubactions,
  vite: siVite,
  cssmodules: siCssmodules,
}

const CUSTOM_ICONS = {
  lock: LockIcon,
  server: ServerIcon,
  spark: SparkIcon,
}

/**
 * Icono de una tecnología. Usa el logo de marca (Simple Icons, CC0) o un icono propio.
 * @param {{icon?: string, size?: number, className?: string}} props
 */
export default function TechIcon({ icon, size = 16, className = '' }) {
  const brand = icon ? BRAND_ICONS[icon] : null

  if (brand) {
    return (
      <svg
        className={className}
        viewBox="0 0 24 24"
        width={size}
        height={size}
        fill={`#${brand.hex}`}
        aria-hidden="true"
        focusable="false"
      >
        <path d={brand.path} />
      </svg>
    )
  }

  const Custom = icon ? CUSTOM_ICONS[icon] : null
  if (Custom) return <Custom size={size} className={className} />

  return null
}
