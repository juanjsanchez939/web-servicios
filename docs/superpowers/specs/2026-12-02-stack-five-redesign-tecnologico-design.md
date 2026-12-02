# Stack-Five · Rediseño tecnológico — Diseño

Fecha: 2026-12-02
Rama: `front-end`
Figma: https://www.figma.com/design/04bcpHTFEZXTLmrksBbkkf

## 1. Intención

Llevar el sitio de Stack-Five de una estética correcta de "estudio SaaS" a una identidad de **laboratorio de ingeniería**: moderna, técnica y futurista sin caer en el cliché cyberpunk. La referencia visual es la dirección **A · Blueprint terminal** aprobada en Figma.

El visitante debe sentir que entra al sistema operativo del estudio: gente que diseña, construye y despliega software real. La tecnología se muestra como evidencia (consola de deploy, métricas, stack, grid), no como decoración.

## 2. Objetivos

- Reemplazar el sistema visual actual (Sora/Figtree, cards suaves, gradientes genéricos) por uno propio: Space Grotesk + JetBrains Mono, dark-first, grilla técnica y hairlines.
- Hacer la home memorable con un solo gesto fuerte: la consola de producción del hero.
- Unificar las 11 rutas bajo el mismo sistema sin cambiar hechos, nombres, rutas, datos ni textos legales. Se permite reescribir copy de marketing y labels para el nuevo tono.
- Mantener y mejorar accesibilidad, performance y la suite de tests existente.
- Implementar todo con React 19 + CSS Modules, sin librerías nuevas de UI, animación o 3D.

## 3. No objetivos

- Backend, endpoints reales o contenido dinámico. Los mocks siguen igual.
- Cambiar rutas, slugs, textos legales o la estructura de datos.
- Sumar Three.js, Framer Motion, Tailwind, shadcn ni una librería de componentes.
- Modo claro/oscuro con toggle. El sitio es dark-first con secciones claras de respiro.
- Rehacer el logo desde cero. Se conserva la marca, se simplifica su tratamiento.

## 4. Restricciones

- Se trabaja solo en `frontend/`.
- React 19, Vite 8, react-router-dom 7, CSS Modules y variables CSS.
- JavaScript + JSDoc, sin TypeScript.
- Tests con Vitest + Testing Library; lint con oxlint.
- El contenido principal no debe quedar oculto tras la animación ni depender del estado de React para verse. No se agrega prerender/SSG: el sitio sigue siendo una SPA de Vite. La consola es decorativa (`aria-hidden`) y su contenido real va en el DOM.
- Respetar `prefers-reduced-motion`.
- No romper los 56 tests actuales; se actualizan los que dependan del copy o de la estructura visual.

### 4.1 Datos y copy

- Ubicación real: `San Juan · Argentina` (`CONTACT.location`). El "Madrid" del mockup era placeholder y no se publica.
- No se inventan métricas: nada de uptime, latencia, número de deploys ni cifras de clientes. La consola usa estados reales del proyecto (`build`, `test`, `deploy`) sin porcentajes.
- Se permite reescribir copy de marketing, eyebrows, labels y metadatos para el nuevo tono. No se cambian nombres, roles, servicios, rutas, precios ni textos legales.
- Proyectos sigue como placeholder hasta que exista contenido real.

## 5. Direcciones consideradas

| Dirección | Qué propone | Trade-off | Decisión |
|---|---|---|---|
| **A · Blueprint terminal** | Dark navy, grilla, mono, consola de deploy, cyan como señal | Exige disciplina para no recargar; más trabajo de sistema | **Elegida** |
| B · Swiss dev | Clara, editorial, file tree, cobalt | Muy sobria; se aleja de "futurista" y se acerca a documentación | Descartada |
| C · HUD sci-fi | Glow, anillos, service mesh, más espectáculo | Riesgo alto de cliché y de fatiga visual | Descartada |

A conserva la identidad navy/violeta y el acento cyan existentes, pero cambia la jerarquía: el cyan pasa de decoración a **señal de estado**.

## 6. Sistema visual

### 6.1 Color

Base oscura:

| Token | Hex | Uso |
|---|---|---|
| `--ink-950` | `#03070F` | Fondo principal |
| `--ink-900` | `#050A1F` | Fondo de sección |
| `--ink-800` | `#07112E` | Paneles y consola |
| `--ink-700` | `#0B1B42` | Elevación / hover |
| `--line-dark` | `#1E2C57` | Bordes y hairlines |
| `--text-dark-1` | `#F4F6FF` | Titulares |
| `--text-dark-2` | `#A9B4D8` | Cuerpo |
| `--text-dark-3` | `#6F7DA6` | Metadatos |

Acentos:

| Token | Hex | Uso |
|---|---|---|
| `--primary` | `#4D7CFE` | Acción principal, links |
| `--cyan` | `#22D3EE` | Estado vivo, foco, señal. Nunca body text |
| `--violet` | `#8B5CF6` | Profundidad, IA, gradientes puntuales |
| `--success` | `#3BE49B` | Checks y confirmaciones |
| `--warning` | `#FFC24B` | Avisos |
| `--danger` | `#FF5D6C` | Errores |

Secciones claras de respiro:

| Token | Hex | Uso |
|---|---|---|
| `--paper` | `#E8ECF4` | Fondo de sección clara |
| `--paper-raised` | `#F5F7FB` | Paneles |
| `--line-light` | `#D2D8E6` | Bordes |
| `--text-light-1` | `#0A0F1E` | Titulares |
| `--text-light-2` | `#4A5068` | Cuerpo |

Regla: una sección clara cada 2–3 oscuras como máximo. El cyan no se usa como color de párrafo ni de superficies grandes.

### 6.2 Tipografía

- **Display y cuerpo:** Space Grotesk (400/500/700). Reemplaza a Sora y Figtree.
- **Datos y código:** JetBrains Mono (400/500). Labels de sistema, métricas, navegación secundaria, código, coordenadas, chips.

Escala:

| Rol | Tamaño / línea | Peso |
|---|---|---|
| Display | 72 / 76 | 700 |
| H1 | 56 / 60 | 700 |
| H2 | 40 / 46 | 700 |
| H3 | 26 / 34 | 500 |
| Body L | 18 / 30 | 400 |
| Body | 16 / 26 | 400 |
| Small | 14 / 22 | 400 |
| Mono label | 11 / 16, tracking 0.04em | 500 |
| Mono data | 12 / 18 | 400 |

Reglas:
- Titulares con tracking negativo (-0.02em a -0.035em) y ancho máximo de 18–22 caracteres por línea en display.
- El mono se usa para información de sistema, no para párrafos.
- No se usa mayúsculas sostenidas en titulares; sí en labels mono cortos.

### 6.3 Layout

- Contenedor 1200, 12 columnas, gutter 24.
- Hero asimétrico 7/5: copy a la izquierda, consola a la derecha.
- Grilla técnica visible solo en el hero y en bandas de transición, con líneas al 4–6% de opacidad.
- Radios: botones 8, paneles 12, consola 14, pills 999. Nada de radios gigantes uniformes.
- Bordes de 1px como estructura; sombras casi inexistentes (solo glow muy contenido en la consola).
- Alineación izquierda por defecto. Centrado solo en CTA final y 404.

### 6.4 Componentes

- **Navbar:** fondo `ink-950` translúcido, hairline inferior, wordmark limpio, links en Space Grotesk 15, botón cyan. En móvil, drawer oscuro con la misma jerarquía.
- **Botones:** primario cyan con texto `ink-950`; secundario outline `line-dark`; en claro, primario `ink-950` con texto blanco. Sin flechas decorativas.
- **Paneles:** borde hairline, fondo `ink-800` o `paper-raised`, radio 12. No todos los bloques son cards: alternar filas, listas de especificación y paneles.
- **Cards de servicio/proyecto/post/equipo:** una sola estructura de panel, con label mono arriba, título y metadatos. Hover: borde cyan al 35%, sin lift exagerado.
- **Formularios:** fondo `ink-800`, borde `line-dark`, foco cyan, error `danger`, texto de ayuda `text-dark-2`.
- **Toast:** panel oscuro con borde de estado e icono; `role="status"`.
- **Footer:** dark, wordmark, columnas de links, `San Juan · Argentina` y estado del sistema en mono. Sin coordenadas ni métricas ficticias.

### 6.5 Logo

Se conserva el wordmark "Stack-Five". Se elimina la inclinación -6° y el eco; se renderiza en Space Grotesk 700 con un punto cyan de estado antes del nombre. Variantes light/dark se mantienen.

## 7. Página por página

### Home (piloto)

1. **Hero:** eyebrow mono `~/stack-five $ estado: disponible`, H1 "Software que aguanta producción.", subtítulo, CTAs, una línea mono de stack (sin la fila de pills que el usuario pidió quitar) y consola de deploy a la derecha. La consola muestra build/test/deploy con checks reales del proyecto (sin uptime ni métricas inventadas); en móvil baja debajo del copy y se simplifica a 3 líneas.
2. **Stack band:** franja oscura con pills mono y hairlines; sin fondo claro.
3. **Servicios:** grilla 3+2 en panel claro tipo "spec sheet", con label mono por servicio.
4. **Mapa de servicios conectados:** se conserva la interacción, se reestiliza a nodos/lineas técnicas sobre dark.
5. **Por qué nosotros:** métricas y argumentos en filas, no cards idénticas. Solo se muestran datos que ya existen en el contenido.
6. **Proceso:** secuencia real 01–04, ahora sí justifica numeración.
7. **Proyectos:** se conserva el placeholder actual de "cinco proyectos próximamente". El rediseño es de paneles, labels y jerarquía: no se inventan imágenes, stacks ni estados.
8. **Equipo:** retratos y roles, label mono.
9. **Blog:** tres posts, imagen y metadata.
10. **CTA final:** bloque cyan/azul con tipografía grande y botón.

### Rutas internas

- **Servicios / detalle:** hero de título + stack; detalle con contenido, entregables y CTA. Mismo sistema de paneles.
- **Equipo / rol:** grid de retratos; perfil con rol, stack y bio.
- **Blog / artículo:** listado editorial; artículo con medida de lectura de 68ch y mono para fecha/autor.
- **Contacto:** formulario en panel oscuro, panel de info a la derecha, validación existente.
- **Legales:** layout de documento con índice lateral en desktop, una columna en móvil.
- **404:** consola de error `404 · ruta no encontrada` con salida a home.

## 8. Movimiento

- Un solo momento orquestado: entrada del hero (eyebrow → título → subtítulo → CTAs → consola) y, dentro de la consola, los checks aparecen en secuencia una vez.
- Scroll reveal solo en encabezados de sección, con IntersectionObserver y `Reveal` existente. Sin animar cada card.
- Hover: borde/color, no transformaciones de 8px.
- `prefers-reduced-motion: reduce`: todo aparece de inmediato, sin secuencia.

## 9. Implementación React

- Fuentes: agregar `@fontsource/space-grotesk` y `@fontsource/jetbrains-mono`; retirar Sora y Figtree de `main.jsx`/`fonts.css`.
- Tokens: reescribir `src/styles/tokens.css` y ajustar `globals.css`.
- Nuevo componente `HeroConsole` dentro de `HeroSection`, con líneas de estado en un array y render progresivo con `useEffect` + `useState`; contenido real en el DOM, `aria-hidden` en la parte animada.
- Restilizar primitivos (`Button`, `Badge`, `TechPill`, `SectionHeading`, `Reveal`, inputs, Toast) antes de las páginas.
- `StackBand` pasa a dark y usa `TechPill` en variante mono.
- Mantener `Reveal` y `useDocumentTitle`; no agregar dependencias.
- Actualizar tests de estructura/copy afectados y agregar un test de `HeroConsole` (render de las líneas base y respeto a reduced motion si es viable).
- Verificación: `npm run test:run`, `npm run build`, `npm run lint`, y QA visual a 1440/768/390 sin overflow.

## 10. Fases

1. Fundaciones: fuentes, tokens, globals, logo, layout, nav, footer.
2. Primitivos UI y cards.
3. Home completa.
4. Rutas internas.
5. QA, tests, build y revisión de contraste.

Cada fase se commitea por separado. La home es el piloto visual antes de extender.

## 11. Validación

- Contraste AA en texto y foco visible en todos los controles.
- Sin overflow horizontal a 390, 768 y 1440.
- Navegación por teclado y menú móvil con foco atrapado.
- `npm run build` sin warnings nuevos.
- Los 56 tests (o su reemplazo actualizado) pasan.
- Capturas antes/después de home, servicios, contacto y blog.

## 12. Decisiones dejadas al builder

- Nombres exactos de las clases CSS y división de archivos.
- Si el wordmark se implementa como SVG o texto estilizado, siempre que mantenga la marca.
- Ajustes finos de escala tipográfica en mobile.
- Copy definitivo de la consola (debe sonar a un deploy real, en español, sin métricas inventadas).
- Estrategia de imágenes: se reutilizan los PNG existentes; la optimización WebP/AVIF queda fuera de alcance.
