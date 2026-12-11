import { useEffect, useRef } from 'react'
import styles from './MatrixRain.module.css'

const CHARS = 'アイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワヲン0123456789ABCDEF'
const FONT_SIZE = 14
const SPEED = 50

export default function MatrixRain() {
  const canvasRef = useRef(null)

  useEffect(() => {
    const canvas = canvasRef.current
    if (!canvas) return

    const ctx = canvas.getContext('2d')
    let columns = []

    const resize = () => {
      canvas.width = canvas.offsetWidth
      canvas.height = canvas.offsetHeight
      const colCount = Math.floor(canvas.width / FONT_SIZE)
      columns = Array.from({ length: colCount }, () => Math.random() * -100)
    }

    const draw = () => {
      ctx.fillStyle = 'rgba(3, 7, 15, 0.05)'
      ctx.fillRect(0, 0, canvas.width, canvas.height)
      ctx.fillStyle = 'rgba(34, 211, 238, 0.15)'
      ctx.font = `${FONT_SIZE}px monospace`

      columns.forEach((y, i) => {
        const char = CHARS[Math.floor(Math.random() * CHARS.length)]
        const x = i * FONT_SIZE
        ctx.fillText(char, x, y * FONT_SIZE)

        if (y * FONT_SIZE > canvas.height && Math.random() > 0.975) {
          columns[i] = 0
        }
        columns[i] = y + 1
      })
    }

    resize()
    const interval = setInterval(draw, SPEED)
    window.addEventListener('resize', resize)

    return () => {
      clearInterval(interval)
      window.removeEventListener('resize', resize)
    }
  }, [])

  return <canvas ref={canvasRef} className={styles.canvas} aria-hidden="true" />
}
