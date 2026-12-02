# Stack-Five · Rediseño tecnológico — Plan de implementación

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Reemplazar el sistema visual de Stack-Five por la dirección A (Blueprint terminal) y aplicarlo a la home y a las 11 rutas internas, sin backend ni librerías nuevas.

**Architecture:** Se reescriben primero los tokens, fuentes y primitivos compartidos para que todo el sitio herede el nuevo lenguaje. Después se restiliza el layout, las cards y la home (incluida una consola de deploy como gesto principal), y por último las rutas internas, reutilizando los mismos componentes. Todo el trabajo es CSS Modules + React 19; la consola es contenido estático con animación CSS y `aria-hidden`.

**Tech Stack:** React 19, Vite 8, react-router-dom 7, CSS Modules, Vitest, Testing Library, oxlint. Fuentes nuevas: `@fontsource/space-grotesk` y `@fontsource/jetbrains-mono`.

**Spec:** `docs/superpowers/specs/2026-12-02-stack-five-redesign-tecnologico-design.md`

## Global Constraints

- Trabajar solo dentro de `frontend/`.
- No agregar dependencias de runtime salvo los dos paquetes `@fontsource` de fuentes.
- No usar TypeScript, Tailwind, shadcn, Framer Motion, Three.js ni librerías de UI.
- Conservar rutas, slugs, nombres, roles, servicios, datos y textos legales. Se puede reescribir copy de marketing y labels.
- No inventar métricas, uptime, latencia, clientes, imágenes de proyectos ni coordenadas. Ubicación: `San Juan · Argentina`.
- La fila de pills del hero se mantiene eliminada; usar una línea mono de stack.
- El contenido principal no depende de la animación para verse. La consola es `aria-hidden`.
- Respetar `prefers-reduced-motion: reduce`.
- Verificación por tarea: `npm run test:run`, `npm run build`, `npm run lint`.
- Commits pequeños y frecuentes en la rama `front-end`.

## Review Focus

1. **Móvil 390 px:** el hero con consola y las líneas mono largas no deben generar scroll horizontal; el grid debe colapsar a una columna.
2. **Movimiento reducido:** con `prefers-reduced-motion: reduce`, el hero y la consola deben mostrarse completos de inmediato, sin estados intermedios invisibles.
3. **Contraste:** cyan y violeta no se usan como texto de párrafo; el texto secundario sobre dark y el azul sobre paper deben cumplir AA.
4. **Teclado:** foco visible en botones, inputs, links y drawer móvil; el menú sigue cerrando con Escape y devolviendo el foco.
5. **Textos largos:** títulos de servicio, rol y artículo no deben desbordar sus paneles ni empujar el layout.

---

### Task 1: Fundaciones — fuentes, tokens y estilos globales

**Files:**
- Modify: `frontend/package.json`
- Modify: `frontend/src/styles/fonts.css`
- Modify: `frontend/src/styles/tokens.css`
- Modify: `frontend/src/styles/globals.css`
- Modify: `frontend/src/styles/contrast.test.js`

**Interfaces:**
- Produces: tokens `--ink-950`, `--ink-900`, `--ink-800`, `--ink-700`, `--line-dark`, `--text-dark-1/2/3`, `--primary`, `--primary-strong`, `--cyan`, `--violet`, `--success`, `--warning`, `--danger`, `--paper`, `--paper-raised`, `--line-light`, `--text-light-1/2`, `--font-display`, `--font-mono`.
- Produces: alias de compatibilidad `--color-ink-900`, `--color-primary-600`, `--color-surface-50`, etc., apuntando a los valores nuevos para no romper componentes todavía.

- [ ] **Step 1: Escribir el test de contraste nuevo**

En `src/styles/contrast.test.js`, reemplazar las aserciones por:
```js
it('el texto secundario sobre dark cumple AA', () => {
  expect(contrast(token('--text-dark-2'), token('--ink-950'))).toBeGreaterThanOrEqual(4.5)
})

it('el cyan de señal sobre dark cumple AA', () => {
  expect(contrast(token('--cyan'), token('--ink-950'))).toBeGreaterThanOrEqual(4.5)
})

it('el azul de texto sobre paper cumple AA', () => {
  expect(contrast(token('--primary-strong'), token('--paper'))).toBeGreaterThanOrEqual(4.5)
})
```

- [ ] **Step 2: Ejecutar el test para verlo fallar**

Run: `npm run test:run -- src/styles/contrast.test.js`
Expected: FAIL porque los tokens nuevos no existen.

- [ ] **Step 3: Instalar fuentes y reescribir la base**

Run: `npm install @fontsource/space-grotesk @fontsource/jetbrains-mono`
Run: `npm uninstall @fontsource/sora @fontsource/figtree`

`src/styles/fonts.css`:
```css
@import '@fontsource/space-grotesk/400.css';
@import '@fontsource/space-grotesk/500.css';
@import '@fontsource/space-grotesk/700.css';
@import '@fontsource/jetbrains-mono/400.css';
@import '@fontsource/jetbrains-mono/500.css';
```

En `tokens.css`, definir los tokens nuevos con los valores del spec y dejar los alias antiguos al final:
```css
--color-ink-900: var(--ink-950);
--color-ink-800: var(--ink-800);
--color-primary-600: var(--primary-strong);
--color-primary-500: var(--primary);
--color-primary-on-dark: var(--cyan);
--color-surface-0: var(--paper-raised);
--color-surface-50: var(--paper);
--color-border-200: var(--line-light);
--color-text-900: var(--text-light-1);
--color-text-500: var(--text-light-2);
--color-text-300: var(--text-dark-3);
```

En `globals.css`, actualizar `body` a `var(--ink-950)` / `var(--text-dark-2)`, los headings a `var(--font-display)`, el código y labels a `var(--font-mono)`, y el foco a `outline: 2px solid var(--cyan)`.

- [ ] **Step 4: Verificar**

Run: `npm run test:run -- src/styles/contrast.test.js`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 5: Commit**

```bash
git add frontend/package.json frontend/package-lock.json frontend/src/styles
git commit -m "feat(design): fuentes y tokens del sistema blueprint"
```

---

### Task 2: Wordmark y layout global

**Files:**
- Modify: `frontend/src/assets/icons/BrandLogo.jsx`
- Modify: `frontend/src/assets/icons/BrandLogo.module.css`
- Modify: `frontend/src/components/layout/Navbar/Navbar.module.css`
- Modify: `frontend/src/components/layout/Footer/Footer.jsx`
- Modify: `frontend/src/components/layout/Footer/Footer.module.css`
- Modify: `frontend/src/components/layout/MobileMenuDrawer/MobileMenuDrawer.module.css`
- Modify: `frontend/src/components/layout/MainLayout/MainLayout.module.css`

**Interfaces:**
- Consumes: tokens de Task 1.
- Produces: wordmark sin inclinación, con punto cyan y `aria-label="Stack-Five, ir al inicio"` intacto.
- Produces: navbar sticky dark con hairline y botón cyan; footer con `San Juan · Argentina`.

- [ ] **Step 1: Ajustar el wordmark**

En `BrandLogo.jsx`, eliminar la rotación/eco del SVG y renderizar el texto en `Space Grotesk 700` con un círculo cyan de 6 px antes del nombre. Mantener las variantes `light`/`dark` y el `aria-label` actual.

- [ ] **Step 2: Restilizar navbar y drawer**

En `Navbar.module.css`: fondo `rgba(3,7,15,0.88)`, `backdrop-filter: blur(14px)`, hairline `--line-dark`, links `--text-dark-2`, activo `--cyan`, CTA cyan con texto `--ink-950`. En móvil, drawer `--ink-950` con borde `--line-dark`.

- [ ] **Step 3: Restilizar footer**

En `Footer.jsx`, reemplazar coordenadas por `San Juan · Argentina` y agregar una línea mono `estado: operativo`. En CSS: fondo `--ink-950`, hairline superior, links `--text-dark-2`, metadatos `--font-mono`.

- [ ] **Step 4: Verificar layout**

Run: `npm run test:run -- src/components/layout/Navbar/Navbar.test.jsx src/components/layout/Footer`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 5: Commit**

```bash
git add frontend/src/assets/icons frontend/src/components/layout
git commit -m "feat(design): wordmark y layout global blueprint"
```

---

### Task 3: Primitivos de UI

**Files:**
- Modify: `frontend/src/components/ui/Button/Button.module.css`
- Modify: `frontend/src/components/ui/Badge/Badge.module.css`
- Modify: `frontend/src/components/ui/TechPill/TechPill.jsx`
- Modify: `frontend/src/components/ui/TechPill/TechPill.module.css`
- Modify: `frontend/src/components/ui/SectionHeading/SectionHeading.module.css`
- Modify: `frontend/src/components/ui/form.module.css`
- Modify: `frontend/src/components/ui/Toast/Toast.module.css`
- Modify: `frontend/src/components/ui/Accordion/Accordion.module.css`
- Modify: `frontend/src/components/ui/Breadcrumbs/Breadcrumbs.module.css`
- Modify: `frontend/src/components/ui/Step/Step.module.css`
- Test: `frontend/src/components/ui/ui.test.jsx`

**Interfaces:**
- Consumes: tokens de Task 1.
- Produces: `TechPill` acepta `tone` con valores `'light' | 'dark'` (default `'light'`); en `dark` usa fondo transparente, borde `--line-dark`, texto `--text-dark-2` y `font-family: var(--font-mono)`.
- Produces: `Button` conserva `variant` (`primary`/`secondary`) y `onDark`; radios 8 px.

- [ ] **Step 1: Agregar test de TechPill dark**

En `ui.test.jsx`:
```jsx
it('TechPill dark usa la variante mono sobre fondo oscuro', () => {
  render(<TechPill name="React" tone="dark" />)
  expect(screen.getByText('React').closest('span')).toHaveClass('dark')
})
```
Importar `TechPill` desde `@/components/ui`.

- [ ] **Step 2: Ejecutar el test para verlo fallar**

Run: `npm run test:run -- src/components/ui/ui.test.jsx`
Expected: FAIL porque `tone` no existe.

- [ ] **Step 3: Implementar TechPill y restilizar primitivos**

En `TechPill.jsx`, agregar `tone = 'light'` y `className={styles[tone]}`. En CSS, `.dark` con los tokens indicados. Restilizar el resto de CSS: botones 8 px, inputs dark, foco cyan, Toast con borde de estado, Accordion con hairlines.

- [ ] **Step 4: Verificar**

Run: `npm run test:run -- src/components/ui/ui.test.jsx`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 5: Commit**

```bash
git add frontend/src/components/ui
git commit -m "feat(design): primitivos UI blueprint"
```

---

### Task 4: Cards

**Files:**
- Modify: `frontend/src/components/cards/ServiceCard/ServiceCard.module.css`
- Modify: `frontend/src/components/cards/PostCard/PostCard.module.css`
- Modify: `frontend/src/components/cards/TeamCard/TeamCard.module.css`
- Modify: `frontend/src/components/cards/ProjectCard/ProjectCard.module.css`
- Modify: `frontend/src/components/cards/*/*.jsx` solo si hace falta agregar labels mono.
- Test: `frontend/src/components/cards/cards.test.jsx`

**Interfaces:**
- Consumes: tokens y primitivos de Tasks 1–3.
- Produces: todas las cards con radio 12, borde hairline, hover de borde cyan, sin sombras grandes ni lifts de 8 px.

- [ ] **Step 1: Agregar una aserción de estructura**

En `cards.test.jsx`, agregar un test que verifique que `ServiceCard` renderiza el título como link y una label mono (por ejemplo `servicio` o el slug). Si el test actual ya cubre el link, ampliarlo.

- [ ] **Step 2: Ejecutar el test**

Run: `npm run test:run -- src/components/cards/cards.test.jsx`
Expected: FAIL o PASS según la aserción; si falla, implementar en el paso siguiente.

- [ ] **Step 3: Restilizar las cards**

Aplicar el mismo panel a las cuatro: `background: var(--ink-800)`, `border: 1px solid var(--line-dark)`, `border-radius: 12px`, hover `border-color: rgba(34,211,238,0.38)`. Las variantes claras usan `--paper-raised` y `--line-light`. Títulos en `--font-display`, metadatos en `--font-mono`.

- [ ] **Step 4: Verificar**

Run: `npm run test:run -- src/components/cards/cards.test.jsx`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 5: Commit**

```bash
git add frontend/src/components/cards
git commit -m "feat(design): cards blueprint"
```

---

### Task 5: Consola del hero

**Files:**
- Create: `frontend/src/pages/HomePage/sections/HeroSection/HeroConsole.jsx`
- Create: `frontend/src/pages/HomePage/sections/HeroSection/HeroConsole.module.css`
- Create: `frontend/src/pages/HomePage/sections/HeroSection/HeroConsole.test.jsx`

**Interfaces:**
- Produces: `export default function HeroConsole()` sin props.
- Renderiza un `<div aria-hidden="true">` con barra de ventana, título `deploy.log` y una lista de líneas. Todas las líneas están en el DOM desde el primer render; la animación es CSS con `animation-delay` por índice y se desactiva con `prefers-reduced-motion`.
- Contenido de líneas (sin métricas falsas):
```js
const LINES = [
  ['$ stack-five deploy --prod', 'command'],
  ['› build      frontend', 'muted'],
  ['  ✓ space grotesk', 'ok'],
  ['  ✓ jetbrains mono', 'ok'],
  ['› test       suite', 'muted'],
  ['  ✓ componentes', 'ok'],
  ['  ✓ rutas', 'ok'],
  ['› deploy     producción', 'muted'],
  ['  ✓ live', 'ok'],
  ['● sistema operativo', 'signal'],
]
```

- [ ] **Step 1: Escribir el test**

```jsx
import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import HeroConsole from './HeroConsole'

describe('HeroConsole', () => {
  it('muestra el comando y los checks de deploy', () => {
    render(<HeroConsole />)
    expect(screen.getByText('$ stack-five deploy --prod')).toBeInTheDocument()
    expect(screen.getByText('deploy.log')).toBeInTheDocument()
    expect(screen.getAllByText(/✓/)).toHaveLength(4)
  })
})
```

- [ ] **Step 2: Ejecutar el test para verlo fallar**

Run: `npm run test:run -- src/pages/HomePage/sections/HeroSection/HeroConsole.test.jsx`
Expected: FAIL porque el componente no existe.

- [ ] **Step 3: Implementar HeroConsole**

Crear el componente y el CSS. La ventana usa `--ink-800`, borde `--line-dark`, radio 14, barra superior `--ink-700`, tres dots decorativos y `font-family: var(--font-mono)`. Cada línea lleva `style={{ '--i': index }}` y `animation: console-in 320ms both; animation-delay: calc(var(--i) * 90ms)`. En `@media (prefers-reduced-motion: reduce)`, `animation: none`.

- [ ] **Step 4: Verificar**

Run: `npm run test:run -- src/pages/HomePage/sections/HeroSection/HeroConsole.test.jsx`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 5: Commit**

```bash
git add frontend/src/pages/HomePage/sections/HeroSection
git commit -m "feat(design): consola de deploy del hero"
```

---

### Task 6: Hero de la home

**Files:**
- Modify: `frontend/src/pages/HomePage/sections/HeroSection/HeroSection.jsx`
- Modify: `frontend/src/pages/HomePage/sections/HeroSection/HeroSection.module.css`
- Test: `frontend/src/pages/HomePage/HomePage.test.jsx`

**Interfaces:**
- Consumes: `HeroConsole` de Task 5.
- Produces: H1 exacto `Software que aguanta producción.`; subtítulo que no repite el H1; línea mono de stack; CTAs existentes.

- [ ] **Step 1: Actualizar el test del H1**

En `HomePage.test.jsx`, cambiar la aserción a:
```js
expect(
  screen.getByRole('heading', { level: 1, name: /Software que aguanta producción/ }),
).toBeInTheDocument()
```

- [ ] **Step 2: Ejecutar el test para verlo fallar**

Run: `npm run test:run -- src/pages/HomePage/HomePage.test.jsx`
Expected: FAIL porque el H1 actual es "Software a medida...".

- [ ] **Step 3: Reescribir HeroSection**

Estructura: grid 7/5, copy a la izquierda y `<HeroConsole />` a la derecha. Eyebrow mono con punto de estado. H1 en dos líneas, 72/76 desktop y 44/48 móvil. Subtítulo: `Cinco especialistas en producto, frontend, backend, DevOps e IA. Construimos y desplegamos software que no se cae.` Línea mono de stack: `React · TypeScript · .NET · Docker · PostgreSQL · IA`, sin pills. Fondo `--ink-950`, grilla técnica de 80 px con opacidad 0.05, glows cyan/violeta contenidos.

- [ ] **Step 4: Verificar**

Run: `npm run test:run -- src/pages/HomePage/HomePage.test.jsx`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 5: Commit**

```bash
git add frontend/src/pages/HomePage/sections/HeroSection frontend/src/pages/HomePage/HomePage.test.jsx
git commit -m "feat(design): hero blueprint de la home"
```

---

### Task 7: Home — stack, servicios y mapa

**Files:**
- Modify: `frontend/src/components/sections/StackBand/StackBand.jsx`
- Modify: `frontend/src/components/sections/StackBand/StackBand.module.css`
- Modify: `frontend/src/pages/HomePage/sections/ServicesPreviewSection/ServicesPreviewSection.jsx`
- Modify: `frontend/src/pages/HomePage/sections/ServicesPreviewSection/ServicesPreviewSection.module.css`
- Modify: `frontend/src/pages/HomePage/sections/ConnectedServicesMap/ConnectedServicesMap.module.css`
- Test: `frontend/src/pages/HomePage/HomePage.test.jsx`

**Interfaces:**
- Consumes: `TechPill` con `tone="dark"`.
- Produces: `StackBand` oscuro con pills mono; servicios en panel paper; mapa con nodos/lineas cyan.

- [ ] **Step 1: Ajustar StackBand**

Pasar `tone="dark"` a cada `TechPill` y cambiar `.band` a `background: var(--ink-900)`, borde `--line-dark`.

- [ ] **Step 2: Restilizar servicios y mapa**

`ServicesPreviewSection`: fondo `--paper`, título en `--text-light-1`, labels mono en `--primary-strong`, grid 3+2. `ConnectedServicesMap`: mantener la interacción y los cinco links; cambiar líneas a `rgba(34,211,238,0.35)` y nodos a `--ink-800` con borde cyan.

- [ ] **Step 3: Verificar**

Run: `npm run test:run -- src/pages/HomePage/HomePage.test.jsx`
Expected: PASS, incluidos los cinco servicios y los cinco links del mapa.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 4: Commit**

```bash
git add frontend/src/components/sections/StackBand frontend/src/pages/HomePage/sections
git commit -m "feat(design): stack, servicios y mapa de la home"
```

---

### Task 8: Home — secciones restantes

**Files:**
- Modify: `frontend/src/pages/HomePage/sections/WhyUsSection/WhyUsSection.jsx` y `.module.css`
- Modify: `frontend/src/components/sections/ProcessSection/ProcessSection.module.css`
- Modify: `frontend/src/pages/HomePage/sections/ProjectsSection/ProjectsSection.module.css`
- Modify: `frontend/src/pages/HomePage/sections/TeamPreviewSection/TeamPreviewSection.module.css`
- Modify: `frontend/src/pages/HomePage/sections/BlogPreviewSection/BlogPreviewSection.module.css`
- Modify: `frontend/src/components/sections/CTABand/CTABand.module.css`
- Test: `frontend/src/pages/HomePage/HomePage.test.jsx`

**Interfaces:**
- Consumes: cards de Task 4 y tokens de Task 1.
- Produces: WhyUs en filas con métricas existentes; Process con numeración real 01–04; Projects mantiene exactamente cinco `Próximamente`; Team, Blog y CTA con el nuevo sistema.

- [ ] **Step 1: Verificar el placeholder de proyectos**

El test existente `muestra cinco proyectos próximamente sin cifras inventadas` debe seguir pasando sin cambios. No agregar stacks, imágenes ni estados nuevos a `PROJECTS`.

- [ ] **Step 2: Restilizar las secciones**

Alternar dark/paper: WhyUs dark con filas y hairlines; Process paper con pasos numerados; Projects dark con paneles; Team paper; Blog dark; CTA con fondo `linear-gradient(135deg, var(--primary-strong), var(--violet))` y texto blanco. Sin sombras grandes.

- [ ] **Step 3: Verificar**

Run: `npm run test:run -- src/pages/HomePage/HomePage.test.jsx`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 4: Commit**

```bash
git add frontend/src/pages/HomePage/sections frontend/src/components/sections
git commit -m "feat(design): secciones restantes de la home"
```

---

### Task 9: Servicios y detalle

**Files:**
- Modify: `frontend/src/pages/ServicesPage/ServicesPage.module.css`
- Modify: `frontend/src/pages/ServiceDetailPage/ServiceDetailPage.jsx`
- Modify: `frontend/src/pages/ServiceDetailPage/ServiceDetailPage.module.css`
- Test: `frontend/src/pages/ServicesPage/ServicesPage.test.jsx`
- Test: `frontend/src/pages/ServiceDetailPage/ServiceDetailPage.test.jsx`

**Interfaces:**
- Consumes: `TechPill` dark, `SectionHeading`, `Breadcrumbs`.
- Produces: listado en paper con labels mono; detalle con hero dark, stack en pills dark y contenido en paper.

- [ ] **Step 1: Ejecutar los tests actuales como línea base**

Run: `npm run test:run -- src/pages/ServicesPage src/pages/ServiceDetailPage`
Expected: PASS.

- [ ] **Step 2: Restilizar sin cambiar datos ni slugs**

Aplicar tokens y estructura de paneles. Mantener todos los textos de servicio, entregables y links. Reemplazar cualquier fondo/sombra vieja por `--paper`, `--ink-950` y hairlines.

- [ ] **Step 3: Verificar**

Run: `npm run test:run -- src/pages/ServicesPage src/pages/ServiceDetailPage`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 4: Commit**

```bash
git add frontend/src/pages/ServicesPage frontend/src/pages/ServiceDetailPage
git commit -m "feat(design): páginas de servicios"
```

---

### Task 10: Equipo y perfiles

**Files:**
- Modify: `frontend/src/pages/TeamPage/TeamPage.jsx`
- Modify: `frontend/src/pages/TeamPage/TeamPage.module.css`
- Modify: `frontend/src/pages/RoleProfilePage/RoleProfilePage.module.css`
- Test: `frontend/src/pages/TeamPage/TeamPage.test.jsx`
- Test: `frontend/src/pages/RoleProfilePage/RoleProfilePage.test.jsx`

**Interfaces:**
- Consumes: `TeamCard`, `TechPill` dark.
- Produces: grid de retratos con labels mono y perfil con stack dark.

- [ ] **Step 1: Ejecutar tests base**

Run: `npm run test:run -- src/pages/TeamPage src/pages/RoleProfilePage`
Expected: PASS.

- [ ] **Step 2: Restilizar**

TeamPage en paper, fotos con borde hairline, roles en mono. RoleProfile con hero dark, retrato y stack. Mantener nombres, roles y bios.

- [ ] **Step 3: Verificar**

Run: `npm run test:run -- src/pages/TeamPage src/pages/RoleProfilePage`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 4: Commit**

```bash
git add frontend/src/pages/TeamPage frontend/src/pages/RoleProfilePage
git commit -m "feat(design): equipo y perfiles"
```

---

### Task 11: Blog y artículo

**Files:**
- Modify: `frontend/src/pages/BlogPage/BlogPage.module.css`
- Modify: `frontend/src/pages/ArticlePage/ArticlePage.module.css`
- Test: `frontend/src/pages/BlogPage/BlogPage.test.jsx`
- Test: `frontend/src/pages/ArticlePage/ArticlePage.test.jsx`

**Interfaces:**
- Consumes: `PostCard`, `Breadcrumbs`.
- Produces: listado editorial dark; artículo con medida de lectura `68ch`, metadata mono y contenido paper.

- [ ] **Step 1: Ejecutar tests base**

Run: `npm run test:run -- src/pages/BlogPage src/pages/ArticlePage`
Expected: PASS.

- [ ] **Step 2: Restilizar**

Blog en dark con cards y labels mono. Artículo en paper, título display, fecha/autor en mono, ancho `68ch`, links `--primary-strong`.

- [ ] **Step 3: Verificar**

Run: `npm run test:run -- src/pages/BlogPage src/pages/ArticlePage`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 4: Commit**

```bash
git add frontend/src/pages/BlogPage frontend/src/pages/ArticlePage
git commit -m "feat(design): blog y artículo"
```

---

### Task 12: Contacto y formularios

**Files:**
- Modify: `frontend/src/pages/ContactPage/ContactPage.module.css`
- Modify: `frontend/src/pages/ContactPage/components/ContactForm/ContactForm.module.css`
- Modify: `frontend/src/pages/ContactPage/components/ContactInfoPanel/ContactInfoPanel.module.css`
- Test: `frontend/src/pages/ContactPage/ContactPage.test.jsx`

**Interfaces:**
- Consumes: `Input`, `Select`, `Checkbox`, `Textarea`, `Toast`, `Button`.
- Produces: formulario en panel `--ink-800`, foco cyan, errores `--danger`, info panel con `San Juan · Argentina` y horario existentes.

- [ ] **Step 1: Ejecutar tests base**

Run: `npm run test:run -- src/pages/ContactPage`
Expected: PASS.

- [ ] **Step 2: Restilizar**

Mantener validación, mocks y textos. Cambiar solo contenedores, inputs, foco, error y Toast. El CTA usa el botón primario cyan con texto oscuro.

- [ ] **Step 3: Verificar**

Run: `npm run test:run -- src/pages/ContactPage`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 4: Commit**

```bash
git add frontend/src/pages/ContactPage
git commit -m "feat(design): contacto"
```

---

### Task 13: Legales y 404

**Files:**
- Modify: `frontend/src/components/sections/LegalDocumentLayout/LegalDocumentLayout.module.css`
- Modify: `frontend/src/pages/LegalPages/PrivacyPage.jsx` solo si necesita wrapper visual.
- Modify: `frontend/src/pages/LegalPages/TermsPage.jsx` solo si necesita wrapper visual.
- Modify: `frontend/src/pages/NotFoundPage/NotFoundPage.jsx`
- Modify: `frontend/src/pages/NotFoundPage/NotFoundPage.module.css`
- Test: `frontend/src/pages/LegalPages/LegalPages.test.jsx`
- Test: `frontend/src/routes/AppRoutes.test.jsx`

**Interfaces:**
- Consumes: tokens, `Button`.
- Produces: legales en paper con índice lateral; 404 con consola de error y link a home.

- [ ] **Step 1: Ejecutar tests base**

Run: `npm run test:run -- src/pages/LegalPages src/routes/AppRoutes.test.jsx`
Expected: PASS.

- [ ] **Step 2: Restilizar**

Legales: una columna de 68ch, índice sticky en desktop, sin tocar el contenido legal. 404: fondo dark, `404 · ruta no encontrada` en mono, H1 y botón a home.

- [ ] **Step 3: Verificar**

Run: `npm run test:run -- src/pages/LegalPages src/routes/AppRoutes.test.jsx`
Expected: PASS.
Run: `npm run build`
Expected: build correcto.

- [ ] **Step 4: Commit**

```bash
git add frontend/src/components/sections/LegalDocumentLayout frontend/src/pages/LegalPages frontend/src/pages/NotFoundPage
git commit -m "feat(design): legales y 404"
```

---

### Task 14: QA final

**Files:**
- Modify: cualquiera que falle en la verificación.
- Test: suite completa.

**Interfaces:**
- Consumes: todo el rediseño.
- Produces: build limpio, tests verdes, sin overflow a 390/768/1440.

- [ ] **Step 1: Correr la suite completa**

Run: `npm run test:run`
Expected: todos los tests pasan.

- [ ] **Step 2: Correr build y lint**

Run: `npm run build`
Expected: build correcto.
Run: `npm run lint`
Expected: sin errores.

- [ ] **Step 3: QA visual**

Con el dev server en `http://localhost:5173`, revisar home, servicios, detalle, equipo, blog, contacto, legales y 404 a 1440, 768 y 390. Confirmar que no hay scroll horizontal y que el foco es visible.

- [ ] **Step 4: Capturas**

Guardar capturas finales en `design/reference/redesign/` (home desktop, home mobile, servicios, contacto). No se commitean si pesan demasiado; usar para revisión.

- [ ] **Step 5: Commit final**

```bash
git add -A frontend docs/superpowers
git commit -m "feat(design): rediseño tecnológico completo"
```

---

## Self-Review

- **Spec coverage:** tokens, tipografía, layout, nav/footer, primitivos, cards, hero con consola, stack, servicios, mapa, why us, proceso, proyectos placeholder, equipo, blog, CTA, rutas internas, legales, 404, accesibilidad y QA están cubiertos por Tasks 1–14.
- **Decisiones cerradas:** fuentes exactas, tokens exactos, copy del H1, contenido de la consola, ubicación, proyectos placeholder, sin dependencias nuevas.
- **Riesgo principal:** el volumen de CSS. Se mitiga restilizando primero los primitivos compartidos y verificando build/tests después de cada tarea.
- **Fuera de alcance:** optimización de imágenes, backend, nuevos datos de proyectos, cambio de logo de marca.
