/**
 * Imagen responsive con AVIF → WebP → PNG fallback.
 * @param {Object} props
 * @param {string} props.src - Ruta base sin extensión (ej: '/images/hero-studio')
 * @param {string} [props.alt='']
 * @param {string} [props.className]
 * @param {number} [props.width]
 * @param {number} [props.height]
 * @param {boolean} [props.loading='lazy']
 * @param {Object} [props.rest]
 */
export default function ResponsiveImage({
  src,
  alt = '',
  className = '',
  width,
  height,
  loading = 'lazy',
  ...rest
}) {
  const base = src.replace(/\.(png|webp|avif)$/, '')

  return (
    <picture>
      <source srcSet={`${base}.avif`} type="image/avif" />
      <source srcSet={`${base}.webp`} type="image/webp" />
      <img
        src={`${base}.png`}
        alt={alt}
        className={className}
        width={width}
        height={height}
        loading={loading}
        decoding="async"
        {...rest}
      />
    </picture>
  )
}
