/**
 * Props comunes de los iconos decorativos.
 * @typedef {Object} IconProps
 * @property {number} [size=20]
 * @property {string} [className]
 */

function baseProps(size, className) {
  return {
    width: size,
    height: size,
    viewBox: '0 0 24 24',
    fill: 'none',
    stroke: 'currentColor',
    strokeWidth: 1.75,
    strokeLinecap: 'round',
    strokeLinejoin: 'round',
    'aria-hidden': true,
    focusable: 'false',
    className,
  }
}

/** @param {IconProps} props */
export function CheckIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <path d="M20 6 9 17l-5-5" />
    </svg>
  )
}

/** @param {IconProps} props */
export function ArrowIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <path d="M5 12h14" />
      <path d="m12 5 7 7-7 7" />
    </svg>
  )
}

/** @param {IconProps} props */
export function CodeIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <path d="m16 18 6-6-6-6" />
      <path d="m8 6-6 6 6 6" />
    </svg>
  )
}

/** @param {IconProps} props */
export function ShieldIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <path d="M12 2 20 6v6c0 5-3.4 9-8 10-4.6-1-8-5-8-10V6z" />
      <path d="m9 12 2 2 4-4" />
    </svg>
  )
}

/** @param {IconProps} props */
export function SparkIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <path d="M12 3v4M12 17v4M3 12h4M17 12h4" />
      <path d="m5.6 5.6 2.8 2.8M15.6 15.6l2.8 2.8M18.4 5.6l-2.8 2.8M8.4 15.6l-2.8 2.8" />
    </svg>
  )
}

/** @param {IconProps} props */
export function MailIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <rect x="2" y="4" width="20" height="16" rx="3" />
      <path d="m3 7 9 6 9-6" />
    </svg>
  )
}

/** @param {IconProps} props */
export function MenuIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <path d="M4 7h16M4 12h16M4 17h16" />
    </svg>
  )
}

/** @param {IconProps} props */
export function DatabaseIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <ellipse cx="12" cy="5" rx="8" ry="3" />
      <path d="M4 5v7c0 1.7 3.6 3 8 3s8-1.3 8-3V5" />
      <path d="M4 12v7c0 1.7 3.6 3 8 3s8-1.3 8-3v-7" />
    </svg>
  )
}

/** @param {IconProps} props */
export function LockIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <rect x="4" y="10" width="16" height="11" rx="2.5" />
      <path d="M8 10V7a4 4 0 0 1 8 0v3" />
      <path d="M12 15v2" />
    </svg>
  )
}

/** @param {IconProps} props */
export function ServerIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <rect x="3" y="4" width="18" height="7" rx="2" />
      <rect x="3" y="13" width="18" height="7" rx="2" />
      <path d="M7 7.5h.01M7 16.5h.01" />
      <path d="M11 7.5h6M11 16.5h6" />
    </svg>
  )
}

/** @param {IconProps} props */
export function ChartIcon({ size = 20, className }) {
  return (
    <svg {...baseProps(size, className)}>
      <path d="M4 20h16" />
      <path d="M7 20v-6M12 20V7M17 20v-9" />
    </svg>
  )
}
