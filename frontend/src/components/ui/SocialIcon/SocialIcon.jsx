import styles from './SocialIcon.module.css'

const NETWORK_PATHS = {
  linkedin: (
    <path d="M6.94 8.5H3.56V20h3.38V8.5ZM5.25 3a1.97 1.97 0 1 0 0 3.94 1.97 1.97 0 0 0 0-3.94ZM20.4 13.6c0-3.1-1.66-4.54-3.87-4.54-1.78 0-2.58.98-3.02 1.67V8.5H10.1V20h3.4v-6.42c0-1.7.32-2.6 1.77-2.6 1.4 0 1.72 1.02 1.72 2.66V20h3.4v-6.4Z" />
  ),
  github: (
    <path d="M12 2a10 10 0 0 0-3.16 19.49c.5.09.68-.22.68-.48v-1.7c-2.78.6-3.37-1.34-3.37-1.34-.45-1.16-1.1-1.47-1.1-1.47-.9-.62.07-.6.07-.6 1 .07 1.53 1.03 1.53 1.03.9 1.52 2.34 1.08 2.91.83.09-.65.35-1.09.63-1.34-2.22-.25-4.56-1.11-4.56-4.94 0-1.09.39-1.98 1.03-2.68-.1-.25-.45-1.27.1-2.65 0 0 .84-.27 2.75 1.02a9.5 9.5 0 0 1 5 0c1.91-1.29 2.75-1.02 2.75-1.02.55 1.38.2 2.4.1 2.65.64.7 1.03 1.59 1.03 2.68 0 3.84-2.34 4.68-4.57 4.93.36.31.68.92.68 1.85v2.74c0 .27.18.58.69.48A10 10 0 0 0 12 2Z" />
  ),
  x: (
    <path d="M17.53 3H21l-7.19 8.21L22 21h-6.56l-5.14-6.72L4.4 21H1l7.66-8.76L2 3h6.69l4.65 6.14L17.53 3Zm-1.15 16h1.82L7.7 4.9H5.76L16.38 19Z" />
  ),
}

export const NETWORKS = {
  linkedin: 'LinkedIn',
  github: 'GitHub',
  x: 'X',
}

/**
 * Icono social enlazado.
 * @param {Object} props
 * @param {'linkedin'|'github'|'x'} props.network
 * @param {string} props.href
 */
export default function SocialIcon({ network, href }) {
  return (
    <a
      href={href}
      className={styles.link}
      aria-label={NETWORKS[network] ?? network}
      target="_blank"
      rel="noreferrer noopener"
    >
      <svg viewBox="0 0 24 24" width="18" height="18" fill="currentColor" aria-hidden="true" focusable="false">
        {NETWORK_PATHS[network]}
      </svg>
    </a>
  )
}
