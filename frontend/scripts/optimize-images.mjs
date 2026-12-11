import sharp from 'sharp'
import { readdirSync, statSync } from 'node:fs'
import { join, basename, extname } from 'node:path'

const IMAGES_DIR = join(process.cwd(), 'public', 'images')
const OUTPUT_DIR = join(process.cwd(), 'public', 'images')
const QUALITY_WEBP = 82
const QUALITY_AVIF = 55

async function optimize() {
  const files = readdirSync(IMAGES_DIR).filter((f) => extname(f) === '.png')
  let totalBefore = 0
  let totalAfter = 0

  console.log(`Optimizando ${files.length} imágenes...\n`)

  for (const file of files) {
    const inputPath = join(IMAGES_DIR, file)
    const name = basename(file, '.png')
    const beforeSize = statSync(inputPath).size
    totalBefore += beforeSize

    // WebP
    const webpPath = join(OUTPUT_DIR, `${name}.webp`)
    await sharp(inputPath).webp({ quality: QUALITY_WEBP, effort: 6 }).toFile(webpPath)
    const webpSize = statSync(webpPath).size

    // AVIF
    const avifPath = join(OUTPUT_DIR, `${name}.avif`)
    await sharp(inputPath).avif({ quality: QUALITY_AVIF, effort: 6 }).toFile(avifPath)
    const avifSize = statSync(avifPath).size

    totalAfter += Math.min(webpSize, avifSize)

    const savings = ((1 - Math.min(webpSize, avifSize) / beforeSize) * 100).toFixed(1)
    console.log(
      `${name.padEnd(20)} PNG: ${(beforeSize / 1024).toFixed(0)}KB → WebP: ${(webpSize / 1024).toFixed(0)}KB | AVIF: ${(avifSize / 1024).toFixed(0)}KB (${savings}% menos)`,
    )
  }

  console.log(
    `\nTotal: ${(totalBefore / 1024 / 1024).toFixed(2)}MB → ${(totalAfter / 1024 / 1024).toFixed(2)}MB (${((1 - totalAfter / totalBefore) * 100).toFixed(1)}% menos)`,
  )
}

optimize().catch(console.error)
