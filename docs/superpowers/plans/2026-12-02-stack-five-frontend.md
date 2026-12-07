# Stack-Five · Frontend Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Construir el frontend completo de Stack-Five (10 rutas + 404) en React + Vite + CSS Modules, fiel a los mockups de `design/reference/`, listo para conectar luego con la API .NET 10.

**Architecture:** SPA con React Router. Tokens de diseño como variables CSS en `src/styles/tokens.css`; cada componente/section encapsula su layout en `*.module.css`. Las vistas consumen datos desde `src/services/` con fallback a mocks de `src/data/` (`VITE_USE_MOCKS`). Estructura de carpetas según `implementation_plan.md` §2.

**Tech Stack:** React 19, Vite 7, react-router-dom 7, CSS Modules, JavaScript + JSDoc, Vitest + Testing Library (lógica y comportamiento), Playwright MCP (verificación visual).

**Spec:**
- `implementation_plan.md` (arquitectura, rutas, estructura)
- `docs/superpowers/specs/2026-11-29-stack-five-mockups-design.md` (sistema visual y copy)
- `docs/handoff-stack-five.md` (estados, ilustraciones, equipo real, accesibilidad)
- `design/tokens.json` (valores exactos de tokens)

## Global Constraints

- Idioma: español neutro. Marca: Stack-Five. Wordmark con guion en `primary/600`, isotipo `[5]`.
- Colores: `--color-ink-900:#040D43`, `--color-ink-800:#0A165E`, `--color-primary-600:#2B4DFF`, `--color-primary-500:#4C6BFF`, `--color-primary-700:#1F3BD6`, `--color-violet-500:#6E4BFF`, `--color-violet-400:#A855F7`, `--color-surface-0:#FFFFFF`, `--color-surface-50:#F5F6FA`, `--color-border-200:#E4E7F0`, `--color-text-900:#0B1020`, `--color-text-500:#585B6F`, `--color-text-300:#9AA0B5`, `--color-success-500:#22C55E`, `--color-danger-500:#DC2626`.
- Tipografía: Sora 600/700 (títulos), Figtree 400/500/600 (cuerpo/UI). Display 64/68 −2 %, H1 48/56 −1.5 %, H2 36/44 −1 %, H3 24/32 −0.5 %, Body L 18/30, Body 16/26, Small 14/22, Caption 12/18 +2 %, Label 13/18 +4 %.
- Radios: card 16, input 10, button 10, pill 999, band 24 (tokens.json es la fuente; el handoff menciona 20/12 — se conserva tokens.json y se anota como ruling).
- Layout: desktop 1440 / contenedor 1200 / 12 columnas / gutter 24; tablet 768 / contenedor 688 / gutter 20; móvil 390 / contenedor 342.
- Espacios: 4, 8, 12, 16, 24, 32, 48, 64, 96, 128.
- Rutas: `/`, `/servicios`, `/servicios/:slug`, `/equipo`, `/equipo/:rol`, `/blog`, `/blog/:slug`, `/contacto`, `/privacidad`, `/terminos`, `*` → 404. `Proyectos` es ancla `#proyectos` en Home.
- Copy fijo: H1 Home "Software a medida, del frontend al despliegue."; subtítulo "Somos cinco especialistas en React, .NET, DevOps e IA. Diseñamos, construimos y desplegamos productos digitales que aguantan producción."; 5 servicios (Frontend, Backend y APIs, DevOps y Cloud, Full-stack e IA, Análisis y gestión); proceso 01 Descubrimiento · 02 Diseño técnico · 03 Desarrollo · 04 Despliegue y soporte.
- Equipo real (handoff): Ángela Pugliese (BA/PM), Rodrigo Rivera (Backend), Lucas Fuentes (Frontend), Rodrigo Cañadas (Full-stack e IA), Juan Sanchez (DevOps). Verificar roles exactos en `design/reference/v-team-roles.png` antes de escribir `team.js`.
- Proyectos: 5 huecos "Próximamente". Sin cifras ni testimonios inventados.
- Assets: usar `design/illustrations/*.png` copiados a `frontend/public/images/`. Sin fotos de stock.
- A11y: contraste AA, foco visible (ring azul 2 px), targets táctiles ≥44 px, menú móvil cierra con Escape y atrapa foco.
- JS, no TS. Sin librerías de UI/CSS externas (no Tailwind, no MUI). Solo React, Router, fontsource, Vitest/RTL en dev.
- Commits por tarea. Nunca en `main`: rama `front-end`.

## Review Focus

- **Contraste en superficies oscuras:** textos de apoyo sobre `ink/900` deben usar `text/300` o más claro y cumplir AA; verificar en Hero, CTABand y Footer con axe/RTL y captura.
- **Rutas inválidas:** `/servicios/no-existe`, `/equipo/no-existe`, `/blog/no-existe` deben mostrar 404 (o estado "no encontrado" con CTA), nunca pantalla en blanco ni `undefined`.
- **Formulario de contacto:** email inválido, consentimiento sin marcar y fallo de red deben mostrar error por campo / Toast de error y no perder lo escrito.
- **Menú móvil:** abre/cierra con botón, cierra con Escape, bloquea scroll del body y no deja el foco fuera del drawer.
- **Fidelidad responsive:** a 390 px nada debe desbordar horizontalmente (scrollWidth === clientWidth) y los CTAs ocupan ancho completo.

---

### Task 1: Scaffolding frontend, tokens y estilos globales

**Files:**
- Create: `frontend/package.json`, `frontend/index.html`, `frontend/vite.config.js`, `frontend/jsconfig.json`, `frontend/.env.example`
- Create: `frontend/src/main.jsx`, `frontend/src/App.jsx`, `frontend/src/styles/tokens.css`, `frontend/src/styles/fonts.css`, `frontend/src/styles/globals.css`
- Create: `frontend/vitest.setup.js`, `frontend/src/test/smoke.test.jsx`
- Create: `frontend/public/images/` (copiar `design/illustrations/*.png`)

**Interfaces:**
- Consumes: `design/tokens.json`.
- Produces: variables CSS `--color-*`, `--font-heading`, `--font-body`, `--text-display`…`--text-label`, `--radius-*`, `--space-*`, `--container-*`; alias `@` → `src`.

- [ ] **Step 1: Crear el proyecto Vite en `frontend/`** con template react, instalando `react-router-dom`, `@fontsource/sora`, `@fontsource/figtree`, y dev-deps `vitest @vitest/coverage-v8 jsdom @testing-library/react @testing-library/user-event @testing-library/jest-dom`.
- [ ] **Step 2: Escribir el test de humo** `src/test/smoke.test.jsx`: renderiza `<App />` dentro de `MemoryRouter` y espera que exista un `main` con `role="main"` (o texto "Stack-Five").
- [ ] **Step 3: Ejecutar** `npm test -- --run` → debe FALLAR (App no existe aún).
- [ ] **Step 4: Implementar** `main.jsx` (importa fonts/tokens/globals y monta `BrowserRouter`), `App.jsx` (por ahora renderiza `Outlet`/placeholder con `<main>`), `vite.config.js` (`resolve.alias['@'] = '/src'`, proxy `/api` → `http://localhost:5000`, `test.environment='jsdom'`, `setupFiles`), `jsconfig.json` (`baseUrl`, `paths`), `.env.example` (`VITE_API_URL=/api`, `VITE_USE_MOCKS=true`).
- [ ] **Step 5: Escribir `tokens.css`** con los valores de `design/tokens.json` y `globals.css` (reset, `:focus-visible` ring 2 px, `body` con `--font-body`, utilidades `.container`, `.sr-only`), `fonts.css` con imports de fontsource.
- [ ] **Step 6: Ejecutar** `npm test -- --run` → PASS y `npm run build` → `dist/` sin errores.
- [ ] **Step 7: Commit** `feat(frontend): scaffold Vite con tokens y estilos base`.

### Task 2: Iconos y marca

**Files:**
- Create: `frontend/src/assets/icons/{CheckIcon,ArrowIcon,CodeIcon,ShieldIcon,SparkIcon,MailIcon,MenuIcon,DatabaseIcon}.jsx`, `BrandLogo.jsx`, `index.js`
- Test: `frontend/src/assets/icons/icons.test.jsx`

**Interfaces:**
- Consumes: nada.
- Produces: componentes `({size=20, className, ...props})` que renderizan `<svg aria-hidden="true" focusable="false">`; `BrandLogo({variant='light'|'dark', href='/'})`; `IconTech` opcional para pills (React, TS, .NET, Docker, PostgreSQL, Azure, IA) como texto/emoji neutro, sin logos de terceros.

- [ ] **Step 1: Test fallido** que renderiza cada icono y `BrandLogo` y verifica `svg` presente y texto "Stack" + "-" + "Five".
- [ ] **Step 2: Ejecutar** `npm test -- --run src/assets/icons` → FAIL.
- [ ] **Step 3: Implementar** los 8 SVG con `currentColor`, `strokeWidth=1.75`, viewBox 24, y el wordmark/isotipo.
- [ ] **Step 4: Ejecutar** test → PASS.
- [ ] **Step 5: Commit** `feat(frontend): iconos base y marca Stack-Five`.

### Task 3: Primitivos UI

**Files:**
- Create: `frontend/src/components/ui/{Button,Badge,Input,Checkbox,Accordion,Breadcrumbs,SectionHeading,Step,SocialIcon,Toast}/` (`*.jsx` + `*.module.css`)
- Create: `frontend/src/components/ui/index.js`
- Test: `frontend/src/components/ui/ui.test.jsx`

**Interfaces:**
- Consumes: tokens CSS, iconos.
- Produces:
  - `Button({variant='primary'|'secondary'|'ghost', size='md'|'sm', as='button'|'a', href, fullWidth, disabled, children})`
  - `Badge({tone='neutral'|'primary'|'success'|'violet', children})`
  - `Input({label, id, error, hint, ...props})`, `Textarea({label, id, error, rows=5, ...props})`, `Select({label, id, error, options:[{value,label}], ...props})`, `Checkbox({label, id, error, ...props})`
  - `Accordion({items:[{id, question, answer}], defaultOpenId})` con `aria-expanded`/`aria-controls`.
  - `Breadcrumbs({items:[{label, href?}]})`
  - `SectionHeading({eyebrow, title, description, align='left'|'center', tone='light'|'dark'})`
  - `Step({number, title, description})`
  - `SocialIcon({network, href})` (LinkedIn, GitHub, X) con `aria-label`.
  - `Toast({open, tone='success'|'error', title, message, onClose})` con `role="status"` y cierre con Escape.

- [ ] **Step 1: Tests fallidos** en `ui.test.jsx`: (a) `Button` aplica clase de variante y respeta `disabled`; (b) `Input` con `error` muestra mensaje y `aria-invalid="true"`; (c) `Accordion` abre el primer ítem y alterna con click; (d) `Toast` visible expone `role="status"` y `onClose` al pulsar Escape.
- [ ] **Step 2: Ejecutar** `npm test -- --run src/components/ui` → FAIL.
- [ ] **Step 3: Implementar** los componentes con CSS Modules (hover/focus/disabled/error, ring accesible, targets 44 px en móvil).
- [ ] **Step 4: Ejecutar** tests → PASS.
- [ ] **Step 5: Commit** `feat(frontend): primitivos UI del sistema de diseño`.

### Task 4: Cards

**Files:**
- Create: `frontend/src/components/cards/{ServiceCard,PostCard,TeamCard,ProjectCard}/` (`*.jsx` + `*.module.css`)
- Create: `frontend/src/components/cards/index.js`
- Test: `frontend/src/components/cards/cards.test.jsx`

**Interfaces:**
- Consumes: `Button`, `Badge`, iconos.
- Produces:
  - `ServiceCard({service:{slug,title,excerpt,icon}, index})` enlaza a `/servicios/{slug}`.
  - `PostCard({post:{slug,title,excerpt,category,date,readTime,image}})` enlaza a `/blog/{slug}`.
  - `TeamCard({member:{slug,name,role,image}, index})` enlaza a `/equipo/{slug}`.
  - `ProjectCard({project:{title,status='Próximamente',description}, index})` sin enlace.

- [ ] **Step 1: Tests fallidos:** cada card renderiza título y el `href` correcto; `ProjectCard` muestra "Próximamente" y no es un link.
- [ ] **Step 2: Ejecutar** → FAIL.
- [ ] **Step 3: Implementar** cards con imagen a sangre, sombra difusa, hover translateY(-2px), radios de token.
- [ ] **Step 4: Ejecutar** tests → PASS.
- [ ] **Step 5: Commit** `feat(frontend): cards de servicio, post, equipo y proyecto`.

### Task 5: Layout global, rutas y 404

**Files:**
- Create: `frontend/src/components/layout/{Container,TopBar,Navbar,MobileMenuDrawer,Footer,MainLayout}/`
- Create: `frontend/src/routes/AppRoutes.jsx`, `frontend/src/pages/NotFoundPage/NotFoundPage.jsx`
- Create: `frontend/src/hooks/{useDocumentTitle,useLockBodyScroll}.js`, `frontend/src/data/navigation.js`
- Modify: `frontend/src/App.jsx`
- Test: `frontend/src/routes/AppRoutes.test.jsx`

**Interfaces:**
- Consumes: UI primitives, iconos, `BrandLogo`.
- Produces: `MainLayout` (TopBar + Navbar + `<Outlet/>` + Footer); `AppRoutes` con las 11 entradas (10 rutas + 404) usando `React.lazy` y `<Suspense fallback={<PageSkeleton/>}>`; `useDocumentTitle(title, description?)`; `NAV_LINKS` = Inicio, Servicios, Proyectos (`/#proyectos`), Equipo, Blog + CTA "Hablemos" → `/contacto`.

- [ ] **Step 1: Test fallido:** render de `<AppRoutes/>` en `MemoryRouter` con ruta `/ruta-inexistente` muestra el bloque 404 y un link a `/`; con `/` (stub de Home) muestra el Navbar con 5 links.
- [ ] **Step 2: Ejecutar** → FAIL.
- [ ] **Step 3: Implementar** layout, drawer móvil (Escape, foco, scroll lock), footer de 4 columnas, 404 con ilustración `lost.png`, títulos por ruta.
- [ ] **Step 4: Ejecutar** tests → PASS y `npm run build` → OK.
- [ ] **Step 5: Commit** `feat(frontend): layout global, navegación y 404`.

### Task 6: Home

**Files:**
- Create: `frontend/src/pages/HomePage/HomePage.jsx` + `sections/{HeroSection,ConnectedServicesMap,WhyUsSection,ProjectsSection,TeamPreviewSection,BlogPreviewSection}/`
- Create: `frontend/src/components/sections/{CTABand,StackBand,ProcessSection}/`
- Create: `frontend/src/data/{services,projects,team,posts}.js` (versión inicial; se completa en Tasks 7–9)
- Test: `frontend/src/pages/HomePage/HomePage.test.jsx`

**Interfaces:**
- Consumes: cards, layout, primitivos, `ProcessSection({steps})`, `StackBand({items})`, `CTABand({title, description, primaryHref, secondaryHref})`.
- Produces: `SERVICES` (5 objetos con `slug`, `title`, `excerpt`, `icon`, `features`, `deliverables`, `stack`, `process`), `PROJECTS` (5), `TEAM` (5), `POSTS` (6). Home renderiza en el orden del spec §8.

- [ ] **Step 1: Test fallido:** Home muestra el H1 exacto, 5 `ServiceCard`, 5 `ProjectCard` con "Próximamente" y el CTA "Hablemos".
- [ ] **Step 2: Ejecutar** → FAIL.
- [ ] **Step 3: Implementar** Hero (2 columnas texto + tarjeta de código, glow radial y patrón de puntos), banda de stack, mapa conectado de 5 nodos + núcleo `[5]` (estático, sin micro-interacciones), por qué, proceso, proyectos, equipo, blog, CTA.
- [ ] **Step 4: Ejecutar** tests → PASS y capturas Playwright a 1440 y 390 comparadas con `design/reference/final-home.png` y `v-home-*.png`.
- [ ] **Step 5: Commit** `feat(frontend): home completa`.

### Task 7: Servicios y detalle de servicio

**Files:**
- Create: `frontend/src/pages/ServicesPage/` (+ `sections/{ServicesHero,ServicesGrid,ServicesFAQ}`)
- Create: `frontend/src/pages/ServiceDetailPage/` (+ `sections/{ServiceDetailHero,IncludesList,DeliverablesSection,RelatedCase}`)
- Modify: `frontend/src/data/services.js` (contenido completo de los 5 servicios)
- Test: `frontend/src/pages/ServicesPage/ServicesPage.test.jsx`, `frontend/src/pages/ServiceDetailPage/ServiceDetailPage.test.jsx`

**Interfaces:**
- Consumes: `SERVICES`, `Accordion`, `Breadcrumbs`, `SectionHeading`, `CTABand`.
- Produces: `getServiceBySlug(slug)` en `src/data/services.js` (devuelve `undefined` si no existe); detalle renderiza checklist de `features`, `deliverables`, `stack`, `process`.

- [ ] **Step 1: Tests fallidos:** `/servicios` muestra 5 servicios y 4 FAQ; `/servicios/frontend` muestra el título y sus entregables; slug inexistente muestra estado "Servicio no encontrado" con link a `/servicios`.
- [ ] **Step 2: Ejecutar** → FAIL.
- [ ] **Step 3: Implementar** ambas vistas y el contenido de los 5 servicios (sin cifras inventadas).
- [ ] **Step 4: Ejecutar** tests → PASS; capturas 1440/768/390 contra `v-serv-page.png`, `v-det.png`.
- [ ] **Step 5: Commit** `feat(frontend): páginas de servicios y detalle`.

### Task 8: Equipo y perfil de rol

**Files:**
- Create: `frontend/src/pages/TeamPage/` (+ `sections/{TeamHero,ManifestoSection,TeamGridSection}`)
- Create: `frontend/src/pages/RoleProfilePage/RoleProfilePage.jsx`
- Modify: `frontend/src/data/team.js` (perfiles completos: bio, skills, tools, aportes)
- Test: `frontend/src/pages/TeamPage/TeamPage.test.jsx`, `frontend/src/pages/RoleProfilePage/RoleProfilePage.test.jsx`

**Interfaces:**
- Consumes: `TEAM`, `TeamCard`, `CTABand`, `Breadcrumbs`; imágenes `role-*.png`.
- Produces: `getMemberBySlug(slug)`; perfil con hero, habilidades, herramientas, aportes y CTA de contacto.

- [ ] **Step 1: Tests fallidos:** `/equipo` muestra 5 fichas con los nombres reales del handoff; `/equipo/rodrigo-rivera` muestra rol Backend; slug inexistente → "Perfil no encontrado".
- [ ] **Step 2: Ejecutar** → FAIL.
- [ ] **Step 3: Implementar** ambas vistas y el contenido de los 5 perfiles.
- [ ] **Step 4: Ejecutar** tests → PASS; capturas 1440/390 contra `v-teamgrid.png`, `v-team-roles.png`.
- [ ] **Step 5: Commit** `feat(frontend): equipo y perfiles de rol`.

### Task 9: Blog y artículo

**Files:**
- Create: `frontend/src/pages/BlogPage/` (+ `sections/{FeaturedPostSection,BlogGridSection,NewsletterSection}`)
- Create: `frontend/src/pages/ArticlePage/` (+ `sections/{ArticleBody,RelatedPosts}`)
- Modify: `frontend/src/data/posts.js` (6 artículos con `body` en bloques `{type:'h2'|'h3'|'p'|'ul'|'quote', ...}`)
- Test: `frontend/src/pages/BlogPage/BlogPage.test.jsx`, `frontend/src/pages/ArticlePage/ArticlePage.test.jsx`

**Interfaces:**
- Consumes: `POSTS`, `PostCard`, `Breadcrumbs`, `CTABand`.
- Produces: `getPostBySlug(slug)`, `getRelatedPosts(slug, limit=3)`.

- [ ] **Step 1: Tests fallidos:** `/blog` muestra destacado + 6 posts; `/blog/<slug>` renderiza título, autor y cuerpo; slug inexistente → "Artículo no encontrado".
- [ ] **Step 2: Ejecutar** → FAIL.
- [ ] **Step 3: Implementar** blog, filtros por categoría (estado local), artículo con portada y relacionados.
- [ ] **Step 4: Ejecutar** tests → PASS; capturas 1440/390 contra `v-blog.png`, `v-art.png`.
- [ ] **Step 5: Commit** `feat(frontend): blog y páginas de artículo`.

### Task 10: Contacto, validación y capa de servicios

**Files:**
- Create: `frontend/src/pages/ContactPage/` (+ `components/{ContactForm,ContactInfoPanel}`)
- Create: `frontend/src/services/{apiClient,contactService,newsletterService,contentService}.js`
- Create: `frontend/src/utils/validators.js`, `frontend/src/hooks/useToast.js`
- Test: `frontend/src/utils/validators.test.js`, `frontend/src/services/contactService.test.js`, `frontend/src/pages/ContactPage/ContactPage.test.jsx`

**Interfaces:**
- Consumes: `Input`, `Select`, `Textarea`, `Checkbox`, `Toast`, `Button`; `SERVICE_OPTIONS` de `SERVICES`.
- Produces:
  - `validateContact(values) -> {valid:boolean, errors:{name?,email?,service?,message?,consent?}}` (email regex, mensaje ≥20, consentimiento obligatorio).
  - `submitContact(payload) -> Promise<{ok:true}>` que hace `POST /api/contact` vía `apiClient`; con `VITE_USE_MOCKS !== 'false'` resuelve el mock tras 600 ms.
  - `subscribeNewsletter(email)` → `POST /api/newsletter`.

- [ ] **Step 1: Tests fallidos:** validators (email inválido, mensaje corto, consentimiento false, caso válido); `submitContact` hace POST al endpoint y lanza error legible si `response.ok === false`; formulario muestra 3 errores y, al enviar válido, muestra Toast de éxito.
- [ ] **Step 2: Ejecutar** → FAIL.
- [ ] **Step 3: Implementar** formulario completo, panel de datos, "qué pasa después" y FAQ breve; estados de carga, error de red y éxito.
- [ ] **Step 4: Ejecutar** tests → PASS; capturas 1440/390 contra `v-form.png`, `v-contm.png`.
- [ ] **Step 5: Commit** `feat(frontend): contacto con validación y mocks de API`.

### Task 11: Legales, QA responsive y cierre

**Files:**
- Create: `frontend/src/pages/LegalPages/{PrivacyPage,TermsPage}.jsx`, `frontend/src/components/sections/LegalDocumentLayout/`
- Create: `frontend/src/data/legal.js`
- Modify: `frontend/src/routes/AppRoutes.jsx`, `frontend/.env.example`, `README.md`

**Interfaces:**
- Consumes: todo lo anterior.
- Produces: rutas `/privacidad` y `/terminos` con migas y documento; README con comandos y convenciones.

- [ ] **Step 1: Tests fallidos:** ambas rutas renderizan su título legal y las migas.
- [ ] **Step 2: Ejecutar** → FAIL.
- [ ] **Step 3: Implementar** páginas legales con copy de trabajo.
- [ ] **Step 4: Verificación responsive:** Playwright a 1440/768/390 en las 11 rutas; comprobar `document.documentElement.scrollWidth === clientWidth`, menú móvil, foco visible y CTAs full-width.
- [ ] **Step 5: Verificación final:** `npm test -- --run` (todo verde) y `npm run build` (sin warnings de tamaño inesperado). Commit `feat(frontend): legales y QA responsive`.
