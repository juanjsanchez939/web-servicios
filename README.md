# Stack-Five · Web

Sitio de **Stack-Five**, estudio de producto de cinco especialistas.
Monorepo: `frontend/` implementado; `backend/` reservado para la fase 6.

> **Regla del proyecto:** se trabaja **solo en `frontend/`** hasta que se aborde el backend.
> Rama de trabajo: **`front-end`** (no `main`).

---

## 1. Empezar en otra computadora

Requisitos:

- Node.js 20 o superior (probado con Node 26) y npm.
- Git.
- Opcional para la fase backend: .NET 10 SDK.

```bash
git clone https://github.com/juanjsanchez939/web-servicios.git
cd web-servicios
git checkout front-end
cd frontend
npm install
npm run dev          # http://localhost:5173
```

Comprobación rápida:

```bash
npm run test:run     # suite completa (56 tests)
npm run build        # build de producción en frontend/dist
npm run lint         # oxlint
```

### Variables de entorno

| Archivo | Se commitea | Uso |
|---|---|---|
| `frontend/.env.development` | Sí | `VITE_USE_MOCKS=true` para desarrollo |
| `frontend/.env.test` | Sí | mocks activos en tests |
| `frontend/.env.example` | Sí | referencia de variables |
| `frontend/.env` | No (gitignored) | overrides locales |

- `VITE_API_URL=/api` usa el proxy de Vite hacia `http://localhost:5000`.
- Los **mocks solo se activan** con `VITE_USE_MOCKS=true` **y** en desarrollo.
  Un build de producción nunca simula envíos: sin backend, el formulario muestra un error legible.

---

## 2. Stack técnico

| Capa | Tecnología |
|---|---|
| UI | React 19 |
| Build | Vite 8 |
| Ruteo | react-router-dom 7 |
| Estilos | CSS Modules + variables CSS (sin Tailwind, sin librerías de UI) |
| Lenguaje | JavaScript + JSDoc (no TypeScript, ver `implementation_plan.md` §3) |
| Tipografía | Sora (títulos) y Figtree (cuerpo), self-hosted con `@fontsource` |
| Iconos | SVG propios + [Simple Icons](https://simpleicons.org) (CC0) para marcas |
| Tests | Vitest + Testing Library + jsdom |
| Lint | oxlint |

Dependencias destacadas: `react-router-dom`, `@fontsource/sora`, `@fontsource/figtree`, `simple-icons`.
Dev: `vitest`, `jsdom`, `@testing-library/react`, `@testing-library/user-event`, `@testing-library/jest-dom`.

---

## 3. Rutas

| Ruta | Pantalla |
|---|---|
| `/` | Home |
| `/servicios` | Servicios |
| `/servicios/:slug` | Detalle de servicio |
| `/equipo` | Equipo |
| `/equipo/:rol` | Perfil de rol |
| `/blog` | Blog |
| `/blog/:slug` | Artículo |
| `/contacto` | Contacto |
| `/privacidad` | Privacidad |
| `/terminos` | Términos |
| `*` | 404 |

Slugs de servicios: `frontend`, `backend`, `devops`, `ia-fullstack`, `analisis`.
Slugs de equipo: `angela-publiese`, `rodrigo-rivera`, `lucas-fuentes`, `rodrigo-alamino`, `juan-sanchez`.

---

## 4. Estructura

```text
frontend/
├─ public/
│  ├─ favicon.svg              # monograma S
│  └─ images/                  # ilustraciones (14 PNG, pendiente optimizar)
├─ src/
│  ├─ main.jsx                 # fuentes + tokens + globals + BrowserRouter
│  ├─ App.jsx                  # renderiza AppRoutes
│  ├─ styles/
│  │  ├─ tokens.css            # color, tipografía, radios, espacios, sombras
│  │  ├─ fonts.css             # @fontsource (Sora 600/700/800, Figtree 400/500/600)
│  │  └─ globals.css           # reset, foco, tipografía, .noise, reduced-motion
│  ├─ assets/icons/            # iconos SVG + BrandLogo (wordmark SVG)
│  ├─ components/
│  │  ├─ ui/                   # Button, Badge, Input, Select, Checkbox,
│  │  │                        # Accordion, Breadcrumbs, SectionHeading, Step,
│  │  │                        # SocialIcon, Toast, Reveal, TechIcon, TechPill
│  │  ├─ cards/                # Service, Post, Team, Project
│  │  ├─ layout/               # TopBar, Navbar, MobileMenuDrawer, Footer,
│  │  │                        # MainLayout, Container
│  │  └─ sections/             # StackBand, ProcessSection, CTABand,
│  │                           # LegalDocumentLayout
│  ├─ pages/                   # una carpeta por pantalla + sections/ propias
│  ├─ routes/                  # AppRoutes (lazy), ScrollToTop (con reintento de ancla)
│  ├─ data/                    # servicios, equipo, proyectos, posts, stack,
│  │                           # navegación, legales (contenido editable)
│  ├─ services/                # apiClient, contactService, newsletterService
│  ├─ hooks/                   # useDocumentTitle, useLockBodyScroll, useToast
│  └─ utils/                   # validators (email, contacto)
└─ vite.config.js              # alias @, proxy /api, Vitest
```

---

## 5. Sistema de diseño

Fuente de verdad: `design/tokens.json` y `frontend/src/styles/tokens.css`.

### Color

Base: `#040D43` (ink/900), `#0A165E` (ink/800), `#2B4DFF` (primary/600),
`#4C6BFF` (primary/500), `#6E4BFF` (violet/500), `#A855F7` (violet/400),
`#F5F6FA` (surface/50), `#E4E7F0` (border/200), textos `#0B1020` / `#585B6F` / `#9AA0B5`.

Acentos añadidos:

- `--color-primary-on-dark: #8FA2FF` — texto/acento accesible sobre navy (AA).
- `--color-cyan-400: #22D3EE` — **acento eléctrico**. Solo glows, aurora, hairlines,
  detalles y selección. Nunca texto de cuerpo.
- `--color-cyan-600: #0E7490` — reserva para texto sobre claro si hiciera falta.

### Tipografía

Sora 600/700/800 para titulares; Figtree 400/500/600 para cuerpo y UI.
Escala: Display 64/68, H1 48/56, H2 36/44, H3 24/32, Body L 18/30, Body 16/26,
Small 14/22, Caption 12/18, Label 13/18.

### Forma

Radios: card 16, input 10, button 10, pill 999, band 24.
Contenedor 1200, grid 12, gutter 24. Tablet 688, móvil 342.

### Logo

`src/assets/icons/BrandLogo.jsx` es un **wordmark SVG “Stack-Five”** (sin isotipo `[5]`),
inclinado −6°, con gradiente azul→violeta y eco. Variantes `light`/`dark` y tamaños
`sm`/`md`/`lg`. Se usa en nav y footer.

- Propuesta de logo en Figma: `https://www.figma.com/design/HGuo5fqQ8dyPW3ynHxbcTg`
- Diseño original del sitio: `https://www.figma.com/design/jXkYnTFpSbe7zIQSxEYDY7`

### Stack tecnológico (Home, Equipo y Detalle)

`src/data/stack.js` define `TECH_STACK` y `iconForName()`:

MERN (React, Node.js, Express, MongoDB) · .NET · TypeScript · Docker · VPS · Postman ·
SSH · PostgreSQL · MySQL · Claude · GPT · Gemini.

Los iconos de marca salen de `simple-icons`; VPS, SSH y GPT usan iconos propios.

### Movimiento

- `Reveal` (IntersectionObserver, sin librerías): `up`, `fade`, `left`, `right`, `scale`,
  con `delay` para escalonar. Si no hay IO o el usuario prefiere menos movimiento,
  muestra el contenido de inmediato.
- Hero: entrada orquestada por CSS (eyebrow → título → subtítulo → CTAs → visual).
- Hover: lift de cards, zoom de imagen, flecha de “Ver servicio”, glow cyan del botón.
- Todo respeta `prefers-reduced-motion: reduce` (global y por componente).

---

## 6. Accesibilidad

- Foco visible (outline 2 px), targets ≥44 px en móvil.
- Formularios con `aria-invalid`, `aria-describedby`, errores inline y Toast.
- Menú móvil: foco atrapado, cierre con Escape, retorno de foco al botón y scroll lock.
- Contraste AA: token `--color-primary-on-dark` para acentos sobre oscuro; test
  `src/styles/contrast.test.js`.
- Skip link, jerarquía de headings, `aria-label` en iconos sociales.

---

## 7. Datos, API y formularios

- Contenido en `src/data/` (editable sin tocar componentes).
- Capa de integración en `src/services/`:
  - `apiClient.js`: fetch con errores HTTP y de red en español.
  - `contactService.js`: `submitContact(payload)` → `POST /api/contact`.
  - `newsletterService.js`: `subscribeNewsletter(email)` → `POST /api/newsletter`.
- Validación de contacto en `src/utils/validators.js`:
  nombre, email, servicio, mensaje ≥20 y consentimiento.
- Con mocks (dev/tests) resuelve tras ~600 ms sin request.

Pendiente backend (.NET 10, fase 6): endpoints `/api/contact`, `/api/newsletter` y
contenido dinámico. El frontend ya está desacoplado.

---

## 8. Tests y verificación

```bash
cd frontend
npm run test:run    # 19 archivos / 56 tests
npm run build
npm run lint
```

Cobertura principal: primitivos UI, cards, rutas y 404, servicios/detalle, equipo/perfil,
blog/artículo, contacto (validación + éxito), legales, contraste, anclas y menú móvil.

QA visual hecha con Playwright a **1440 / 768 / 390** sin overflow horizontal.

---

## 9. Estado actual y pendientes

Hecho:

- 11 rutas completas + 404, layout, nav sticky y menú móvil.
- Sistema de diseño, tokens, logo SVG, iconos de stack, motion y acento cyan.
- Formulario de contacto y newsletter con mocks y estados de error.
- Copy en español neutro (tú), grids 3+2 centradas y contenido sin datos inventados.

Pendiente:

1. Aplicar `Reveal` a las pantallas internas que aún no lo tienen
   (Equipo, Blog, Artículo, Contacto, Detalle, Legales) y revisar pantalla por pantalla.
2. Backend .NET 10 e integración real (`VITE_USE_MOCKS=false`).
3. Optimizar los PNG de `public/images/` (WebP/AVIF + `srcset`).
4. Revisar copy comercial (duraciones de servicio y casos) con el equipo.
5. Revisión legal de Privacidad y Términos.
6. Deferred minors del review: toast de error con icono/role, filtro del destacado,
   targets <44 px en filtros, links sociales reales, FAQ breve en Contacto.

---

## 10. Ramas y despliegue

- `front-end`: desarrollo activo (pusheado).
- `main`: integración; tiene el merge del primer bloque de frontend.
- `back-end` y `mobile`: reservadas.

Para publicar el frontend en un hosting estático hace falta configurar fallback SPA
(rewrite de todas las rutas a `index.html`), porque el ruteo es del lado del cliente.

Documentación de referencia:

- `implementation_plan.md` — arquitectura, rutas y estructura del monorepo.
- `docs/handoff-stack-five.md` — handoff visual, estados, equipo e ilustraciones.
- `docs/superpowers/specs/2026-11-29-stack-five-mockups-design.md` — spec de diseño.
- `docs/superpowers/plans/2026-12-02-stack-five-frontend.md` — plan ejecutado.
