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
npm run test:run     # suite del frontend
npm run build        # build de producción en frontend/dist
npm run lint         # oxlint
```

### Variables de entorno

| Archivo | Se commitea | Uso |
|---|---|---|
| `frontend/.env.development` | Sí | `VITE_USE_MOCKS=true` para desarrollo |
| `frontend/.env.test` | Sí | mocks activos en tests |
| `frontend/.env.example` | Sí | referencia de variables |
| `frontend/.env.development.local` | No (gitignored) | ajustes locales para `npm run dev` |

- `VITE_API_URL=/api` usa el proxy de Vite hacia `http://localhost:5000`.
- Los **mocks solo se activan** con `VITE_USE_MOCKS=true` **y** en desarrollo.
  Un build de producción nunca simula envíos: sin backend, el formulario muestra un error legible.

### Conectar contacto y newsletter en local

Para usar los endpoints reales desde el frontend, instala el SDK de .NET indicado en
`backend/global.json`, Docker con Compose y `dotnet-ef` 10.x. Desde la raíz del repositorio,
levanta PostgreSQL y Mailpit, aplica las migraciones e inicia la API.

```bash
cd backend
docker compose up --wait
dotnet ef database update --project src/StackFive.Infrastructure --startup-project src/StackFive.Api
dotnet run --project src/StackFive.Api
```

En `frontend/.env.development.local`, establece estos valores. Git ignora este archivo.

```dotenv
VITE_API_URL=/api
VITE_USE_MOCKS=false
```

Desde otra terminal, en la raíz del repositorio, inicia Vite. Si ya está en ejecución,
reinícialo para que lea el archivo.

```bash
cd frontend
npm ci
npm run dev
```

Con ambos servidores en ejecución, comprueba el health check primero en la API y luego
a través del proxy de Vite. Las dos solicitudes deben devolver HTTP `200` con
`status` y `checks.postgresql` en `Healthy`.

```bash
curl -i http://localhost:5000/api/health
curl -i http://localhost:5173/api/health
```

En Windows PowerShell, usa `curl.exe` para estas dos comprobaciones.

La interfaz de Mailpit está en `http://localhost:8025` para revisar notificaciones de
contacto. Mantén las contraseñas, las claves de firma y las credenciales SMTP en la
configuración privada del backend. Las variables `VITE_*` son visibles en el navegador.

#### Verificar los formularios

Con Vite, la API, PostgreSQL y Mailpit en ejecución en local, abre una terminal en `frontend` y ejecuta:

```bash
npm run test:forms:integration
```

La prueba usa el proxy de Vite en el puerto `5173` y Mailpit en el `8025`. Envía solicitudes
HTTP reales, verifica los errores `400` de ambos formularios y comprueba la notificación de
contacto y la reutilización del identificador de la suscripción. Cada ejecución registra una
consulta y una suscripción de prueba con correos `@example.test` en la base local.

Para probarlo desde el navegador, abre la pestaña **Red** de las herramientas de desarrollo y
usa dos direcciones ficticias `@example.test` que no hayas usado antes en esa base.

1. En `http://localhost:5173/contacto`, completa el formulario con datos de prueba y un mensaje
   de al menos 20 caracteres. Acepta el consentimiento y envía. Comprueba el `201` de
   `POST /api/contact`, el aviso de éxito y la notificación en Mailpit.
2. En `http://localhost:5173/blog`, suscribe la otra dirección ficticia y comprueba el `201`
   de `POST /api/newsletter`. Repite con el mismo correo y comprueba el `200`, el mismo
   identificador en ambas respuestas y la confirmación en la pantalla.

#### Verificar el blog dinámico

Usa el mismo arranque local con `VITE_USE_MOCKS=false`. Al arrancar en `Development` después
de aplicar las migraciones, la API carga los artículos iniciales que faltan. Desde `frontend`,
ejecuta `npm run test:blog:integration` para verificar el listado, los filtros, la paginación,
el destacado, el detalle y el `404` a través del proxy de Vite.

En el navegador, comprueba los tres artículos más recientes en `/`, el destacado y los filtros
en `/blog`, y el cuerpo con los artículos relacionados al abrir una nota. La paginación aparece
cuando hay más de una página de resultados.

Para producción, `VITE_API_URL` debe apuntar a la API publicada y PostgreSQL debe contener los
artículos publicados. La carga inicial automática se ejecuta en `Development`.

#### Verificar los catálogos

Usa el mismo arranque local con las migraciones aplicadas, la API en `Development` y
`VITE_USE_MOCKS=false`. Con Vite en ejecución, abre una terminal en `frontend` y ejecuta
`npm run test:catalogs:integration`. La prueba consulta servicios, preguntas frecuentes,
equipo y proyectos a través del proxy de Vite. También comprueba los detalles, los enlaces
anteriores de equipo y las respuestas `404`. Usa los datos iniciales y solo realiza lecturas.

En el navegador, revisa los catálogos en portada, el detalle y las FAQ en `/servicios`,
un perfil en `/equipo`, el autor al abrir una nota y las opciones de servicio en `/contacto`.

---

## 2. Stack técnico

| Capa | Tecnología |
|---|---|
| UI | React 19 |
| Build | Vite 8 |
| Ruteo | react-router-dom 7 |
| Estilos | CSS Modules + variables CSS (sin Tailwind, sin librerías de UI) |
| Lenguaje | JavaScript + JSDoc (no TypeScript, ver `implementation_plan.md` §3) |
| Tipografía | Space Grotesk (títulos y cuerpo) y JetBrains Mono (datos/código), self-hosted con `@fontsource` |
| Iconos | SVG propios + [Simple Icons](https://simpleicons.org) (CC0) para marcas |
| Tests | Vitest + Testing Library + jsdom |
| Lint | oxlint |

Dependencias destacadas: `react-router-dom`, `@fontsource/space-grotesk`, `@fontsource/jetbrains-mono`, `simple-icons`.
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
Slugs de equipo: `angela-pugliese`, `rodrigo-rivera`, `lucas-fuentes`, `rodrigo-canadas`, `juan-sanchez`.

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
│  │  ├─ fonts.css             # @fontsource (Space Grotesk 400/500/700, JetBrains Mono 400/500)
│  │  └─ globals.css           # reset, foco, tipografía, .noise, reduced-motion
│  ├─ assets/icons/            # iconos SVG + BrandLogo (wordmark con punto de estado)
│  ├─ components/
│  │  ├─ ui/                   # Button, Badge, Input, Select, Checkbox,
│  │  │                        # Accordion, Breadcrumbs, SectionHeading, Step,
│  │  │                        # SocialIcon, Toast, Reveal, TechIcon, TechPill
│  │  ├─ cards/                # Service, Post, Team, Project
│  │  ├─ layout/               # Navbar, MobileMenuDrawer, Footer,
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

Base oscura: `#03070F` (ink/950), `#050A1F` (ink/900), `#07112E` (ink/800),
`#1E2C57` (line-dark), textos `#F4F6FF` / `#A9B4D8` / `#6F7DA6`.

Acentos: `#4D7CFE` (primary), `#2B4DFF` (primary-strong, texto sobre claro),
`#22D3EE` (cyan, señal de estado), `#8B5CF6` (violet), `#3BE49B` (success),
`#FFC24B` (warning), `#FF5D6C` (danger).

Superficies claras: `#E8ECF4` (paper), `#F5F7FB` (paper-raised),
`#D2D8E6` (line-light), textos `#0A0F1E` / `#4A5068`.

Regla: el cyan no se usa como texto de cuerpo; el azul de texto sobre claro es
`--primary-strong` para cumplir AA.

### Tipografía

Space Grotesk 400/500/700 para titulares y cuerpo; JetBrains Mono 400/500 para
labels, datos, código y metadatos. Escala: Display 72/76, H1 56/60, H2 40/46,
H3 26/34, Body L 18/30, Body 16/26, Small 14/22, Caption 12/18, Mono 12/18.

### Forma

Radios: card 12, input 8, button 8, pill 999. Contenedor 1200, grid 12, gutter 24.
Tablet 688, móvil 342.

### Logo

`src/assets/icons/BrandLogo.jsx` es un **wordmark de texto “Stack-Five”** con punto
de estado cyan (sin inclinación ni eco). Variantes `light`/`dark` y tamaños
`sm`/`md`/`lg`. Se usa en nav y footer.

- Rediseño 2026 en Figma: `https://www.figma.com/design/04bcpHTFEZXTLmrksBbkkf`
- Propuesta de logo en Figma: `https://www.figma.com/design/HGuo5fqQ8dyPW3ynHxbcTg`
- Diseño original del sitio: `https://www.figma.com/design/jXkYnTFpSbe7zIQSxEYDY7`

### Stack tecnológico (Home, Equipo y Detalle)

`src/data/stack.js` define `TECH_STACK` y `iconForName()`:

MERN (React, Node.js, Express, MongoDB) · .NET · TypeScript · Docker · VPS · Postman ·
SSH · PostgreSQL · MySQL · Claude · GPT · Gemini.

Los iconos de marca salen de `simple-icons`; VPS, SSH y GPT usan iconos propios.

### Movimiento

- Hero: una entrada orquestada por CSS (eyebrow → título → subtítulo → CTAs → consola).
- Consola: las líneas de deploy aparecen escalonadas con `animation-delay`; todas viven
  en el DOM desde el primer render.
- `Reveal` (IntersectionObserver, sin librerías) solo en encabezados de sección.
- Hover: borde/color y glow contenido; sin lifts de cards.
- Todo respeta `prefers-reduced-motion: reduce` (global y por componente).

---

## 6. Accesibilidad

- Foco visible (outline 2 px), targets ≥44 px en móvil.
- Formularios con `aria-invalid`, `aria-describedby`, errores inline y Toast.
- Menú móvil: foco atrapado, cierre con Escape, retorno de foco al botón y scroll lock.
- Contraste AA: tokens `--text-dark-2`, `--cyan`, `--primary-strong`; test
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
npm run test:run    # 20 archivos / 61 tests
npm run build
npm run lint
```

Cobertura principal: primitivos UI, cards, rutas y 404, servicios/detalle, equipo/perfil,
blog/artículo, contacto (validación + éxito), legales, contraste, anclas y menú móvil.

QA visual hecha con Playwright a **1440 / 768 / 390** sin overflow horizontal.

---

## 9. Estado actual y pendientes

Hecho:

- 11 rutas completas + 404, layout dark, nav sticky y menú móvil.
- Rediseño 2026 “Blueprint terminal”: Space Grotesk + JetBrains Mono, tokens nuevos,
  hero con consola de deploy, servicios como módulos, mapa de servicios animado.
- Sistema de diseño, logo de texto, iconos de stack, motion contenido y acento cyan.
- Formulario de contacto y newsletter con mocks y estados de error.
- Copy en español neutro (tú) y contenido sin datos inventados.

Pendiente:

1. Backend .NET 10 e integración real (`VITE_USE_MOCKS=false`).
2. Optimizar los PNG de `public/images/` (WebP/AVIF + `srcset`).
3. Revisar copy comercial (duraciones de servicio y casos) con el equipo.
4. Revisión legal de Privacidad y Términos.
5. Deferred minors del review: toast de error con icono/role, filtro del destacado,
   targets <44 px en filtros, links sociales reales, FAQ breve en Contacto.

---

## 10. Ramas y despliegue

- `front-end`: desarrollo activo (pusheado).
- `main`: integración; tiene el merge del primer bloque de frontend.
- `back-end` y `mobile`: reservadas.

Para publicar el frontend en Vercel:

1. Importar el repositorio en Vercel.
2. Configurar **Root Directory = `frontend`**.
3. Framework preset: **Vite**.
4. Build command: `npm run build`; Output Directory: `dist`.

`frontend/vercel.json` ya incluye el rewrite de SPA para que las rutas internas
funcionen al refrescar o entrar directo. Para otros hostings estáticos hace falta
el mismo fallback (todas las rutas a `index.html`).

Documentación de referencia:

- `implementation_plan.md` — arquitectura, rutas y estructura del monorepo.
- `docs/handoff-stack-five.md` — handoff visual, estados, equipo e ilustraciones.
- `docs/superpowers/specs/2026-11-29-stack-five-mockups-design.md` — spec de diseño.
- `docs/superpowers/specs/2026-12-02-stack-five-redesign-tecnologico-design.md` — spec del rediseño 2026.
- `docs/superpowers/plans/2026-12-02-stack-five-redesign-tecnologico.md` — plan ejecutado del rediseño.
- `docs/superpowers/plans/2026-12-02-stack-five-frontend.md` — plan del primer bloque de frontend.
