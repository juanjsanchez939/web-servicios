# Plan de Arquitectura y Estructura · Stack-Five Web (Monorepo)

## Objetivo

Relevar el diseño completo en Figma de **Stack-Five · Web** (`fileKey: jXkYnTFpSbe7zIQSxEYDY7`) y definir la **arquitectura y estructura de carpetas y archivos** del monorepo antes de iniciar el desarrollo:

- **Frontend (`frontend/`)**: Vite + React + React Router + **CSS Modules** + **JavaScript** (`.js` / `.jsx`).
- **Backend (`backend/`)**: **.NET 10** bajo **Clean Architecture** para formularios (Contacto y Newsletter) y gestión de contenido dinámico (Blog, Servicios, Proyectos, Equipo/Perfiles).

> [!NOTE]
> El workspace actual (`c:\stack-five\stack-five-web`) se encuentra vacío. Este documento cierra la etapa de relevamiento y estructura sin generar código todavía.

---

## 1. Contexto del Diseño en Figma

El archivo está organizado en **4 páginas**:

1. **`01 · Sistema de diseño`**: Fundamentos de marca, paleta de colores, escala tipográfica, 17 componentes base (symbols) y 8 iconos vectoriales.
2. **`02 · Desktop`**: 10 pantallas principales en Desktop (`1440px`), 8 en Tablet (`768px`), `Toast enviado` y 5 perfiles de rol en Desktop y Tablet.
3. **`03 · Móvil`**: 10 pantallas principales en Móvil (`390px`) más overlays (`Menú · overlay` y `Toast enviado`).
4. **`04 · Estados`**: Menú móvil abierto, estados de formulario (`default`, `focus`, `error`, `disabled`, `checkbox`, `éxito`) y estados de botones (`primario`, `hover`, `deshabilitado`, `secundario`, `ghost`, `focus ring`).

### 1.1 Identidad y Tokens de Diseño

- **Marca**: **Stack-Five** — estudio de ingeniería de software (equipo senior de 5 especialistas: React, .NET, DevOps, Full-stack e IA, Análisis y gestión). Wordmark `Stack-Five` (guion en `primary/600`) + isotipo `[5]`.
- **Paleta (13 tokens)**:
  - Oscuros: `ink/900` (`#040D43`), `ink/800` (`#0A165E`)
  - Primarios: `primary/600` (`#2B4DFF`), `primary/500` (`#4C6BFF`)
  - Acentos / Glow: `violet/500` (`#6E4BFF`), `violet/400` (`#A855F7`)
  - Superficies y bordes: `surface/0` (`#FFFFFF`), `surface/50` (`#F5F6FA`), `border/200` (`#E4E7F0`)
  - Texto: `text/900` (`#0B1020`), `text/500` (`#585B6F`), `text/300` (`#9AA0B5`)
  - Estado: `success/500` (`#22C55E`)
- **Tipografía**:
  - **Sora** (títulos): Display Bold `64`, H1 Bold `48`, H2 SemiBold `36`, H3 SemiBold `24`.
  - **Figtree** (cuerpo): Body L `18`, Body `16`, Caption `12`.
- **Componentes base (17 symbols)**: `Button` (`Primary`, `Secondary`, `Ghost`), `Badge`, `Input`, `Checkbox`, `Accordion`, `Breadcrumbs`, `SocialIcon`, `SectionHeading`, `Step`, `Card/Service`, `Card/Post`, `Card/Team`, `Nav`, `Footer`, `CTABand`.
- **Iconos (8 vectores)**: `check`, `arrow`, `code`, `shield`, `spark`, `mail`, `menu`, `database`.

### 1.2 Decisiones Cerradas

- **Repositorio**: **Monorepo** (`frontend/` + `backend/`).
- **Responsive completo**: Todo el sitio será responsive en Desktop (`1440px`), Tablet (`768px`) y Móvil (`390px`), extrapolando los frames faltantes en Figma (los 5 perfiles de rol en `390px`; Privacidad y Términos en `768px`) con las mismas grillas y tokens.
- **Mapa conectado de Servicios (Home)**: Se implementará fiel al diseño original primero; las micro-interacciones se sumarán en una iteración posterior.
- **Convención de rutas**: `/equipo/:rol` para los 5 perfiles (ajustable más adelante si hiciera falta), `/servicios/:slug`, `/blog/:slug`.
- **SEO básico SPA y hooks**: Hook de título/meta por ruta + scroll automático al top; el resto de hooks utilitarios se terminan de definir al iniciar el código.
- **Assets locales**: Imágenes exportadas localmente desde Figma (optimizadas) y los 8 iconos como componentes SVG reutilizables en React.

### 1.3 Mapa de Rutas y Arquitectura General

```mermaid
flowchart LR
  subgraph Frontend["frontend/ · React + Vite + CSS Modules"]
    Pages["Pages & Sections"] --> Services["src/services/ (apiClient)"]
  end

  subgraph Backend["backend/ · .NET 10 · Clean Architecture"]
    API["StackFive.Api (Controllers / Minimal APIs)"] --> App["StackFive.Application (Use Cases / DTOs)"]
    Infra["StackFive.Infrastructure (EF Core / Email / Persistence)"] --> App
    App --> Domain["StackFive.Domain (Entities / Value Objects / Rules)"]
  end

  Services -->|"HTTP / JSON (Proxy Vite en local)"| API
```

| Ruta Frontend | Vista en Figma | Secciones principales | Origen de datos previsto |
| :--- | :--- | :--- | :--- |
| `/` | Home | TopBar, Nav, Hero, Banda stack, Mapa conectado, Por qué, Proceso, Proyectos, Equipo, Blog, CTA, Footer | Mock inicial → API `.NET 10` |
| `/servicios` | Servicios | Hero, Grid servicios, Cómo trabajamos, FAQ, CTA | Mock inicial → API `.NET 10` |
| `/servicios/:slug` | Detalle | Migas, Hero, Banda detalle, Qué incluye, Entregables, Stack, Caso relacionado | Mock inicial → API `.NET 10` |
| `/equipo` | Equipo | Hero, Banda equipo, Manifiesto, Equipo grid, Stack, CTA | Mock inicial → API `.NET 10` |
| `/equipo/:rol` | Perfil · [Rol] (×5) | Hero del rol, Habilidades, Herramientas, Aportes, Contacto del perfil | Plantilla única → API `.NET 10` |
| `/blog` | Blog | Hero, Destacado, Grid blog, Newsletter | Mock inicial → API `.NET 10` (`POST /api/newsletter`) |
| `/blog/:slug` | Artículo | Migas, Cabecera, Portada, Cuerpo, Relacionados | Mock inicial → API `.NET 10` |
| `/contacto` | Contacto | Hero, Formulario + Info, Después, Toast enviado | `POST /api/contact` en `.NET 10` |
| `/privacidad` | Privacidad | Migas, Hero legal, Contenido legal | Estático / API |
| `/terminos` | Términos | Migas, Hero legal, Contenido legal | Estático / API |
| `*` | 404 | Bloque 404 + CTA | Estático |

---

## 2. Estructura de Carpetas y Archivos del Monorepo

```text
stack-five-web/
├── .gitignore
├── README.md
│
├── frontend/                                   # SPA React + Vite + CSS Modules + JavaScript
│   ├── index.html
│   ├── package.json
│   ├── vite.config.js                          # Alias (@/) + proxy /api -> backend .NET 10
│   ├── .env.example                            # VITE_API_URL, VITE_USE_MOCKS
│   │
│   ├── public/
│   │   ├── favicon.svg                         # Isotipo [5]
│   │   └── images/                             # Ilustraciones y portadas exportadas de Figma
│   │
│   └── src/
│       ├── main.jsx                            # Entrada de React
│       ├── App.jsx                             # BrowserRouter, ToastProvider, ScrollToTop
│       │
│       ├── styles/                             # 01 · Fundamentos del sistema de diseño
│       │   ├── tokens.css                      # Variables CSS: paleta (13 tokens), tipografía, espaciados, radios, z-index
│       │   ├── fonts.css                       # Sora y Figtree
│       │   └── globals.css                     # Reset, focus-visible, clases utilitarias mínimas
│       │
│       ├── assets/
│       │   └── icons/                          # Los 8 iconos de Figma + Wordmark/Isotipo como componentes SVG
│       │       ├── BrandLogo.jsx
│       │       └── index.js                    # CheckIcon, ArrowIcon, CodeIcon, ShieldIcon, SparkIcon, MailIcon, MenuIcon, DatabaseIcon
│       │
│       ├── components/
│       │   ├── ui/                             # 1:1 con los symbols primitivos de Figma (cada uno con .jsx + .module.css)
│       │   │   ├── Button/                     # Button.jsx + Button.module.css (Primary, Secondary, Ghost + estados)
│       │   │   ├── Badge/
│       │   │   ├── Input/                      # Default, focus, error, disabled (+ Textarea)
│       │   │   ├── Checkbox/
│       │   │   ├── Accordion/                  # FAQ de Servicios
│       │   │   ├── Breadcrumbs/
│       │   │   ├── SectionHeading/
│       │   │   ├── Step/
│       │   │   ├── SocialIcon/
│       │   │   ├── Toast/                      # Toast enviado (Desktop 520px / Móvil 342px) + variante error de red
│       │   │   └── index.js
│       │   │
│       │   ├── cards/                          # 1:1 con las cards de Figma (.jsx + .module.css)
│       │   │   ├── ServiceCard/
│       │   │   ├── PostCard/
│       │   │   ├── TeamCard/
│       │   │   └── ProjectCard/
│       │   │
│       │   ├── layout/                         # Shell global (.jsx + .module.css)
│       │   │   ├── MainLayout/                 # TopBar + Navbar + <Outlet /> + Footer
│       │   │   ├── TopBar/
│       │   │   ├── Navbar/
│       │   │   ├── MobileMenuDrawer/           # Menú móvil abierto (04 · Estados / 03 · Móvil)
│       │   │   ├── Footer/
│       │   │   └── Container/                  # Contenedor max-width 1200px con paddings responsive
│       │   │
│       │   └── sections/                       # Secciones reutilizadas en múltiples páginas
│       │       ├── CTABand/
│       │       ├── StackBand/
│       │       ├── ProcessSection/
│       │       └── LegalDocumentLayout/
│       │
│       ├── pages/                              # Vistas y sus secciones específicas colocalizadas
│       │   ├── HomePage/
│       │   │   ├── HomePage.jsx
│       │   │   └── sections/
│       │   │       ├── HeroSection/
│       │   │       ├── ConnectedServicesMap/   # Servicios · Mapa conectado (5 nodos + núcleo)
│       │   │       ├── WhyUsSection/
│       │   │       ├── ProjectsSection/
│       │   │       ├── TeamPreviewSection/
│       │   │       └── BlogPreviewSection/
│       │   ├── ServicesPage/
│       │   │   ├── ServicesPage.jsx
│       │   │   └── sections/                   # ServicesHero, ServicesGrid, ServicesFAQ
│       │   ├── ServiceDetailPage/
│       │   ├── TeamPage/
│       │   │   ├── TeamPage.jsx
│       │   │   └── sections/                   # TeamHero, ManifestoSection, TeamGridSection
│       │   ├── RoleProfilePage/                # Plantilla única para los 5 perfiles (/equipo/:rol)
│       │   ├── BlogPage/
│       │   │   ├── BlogPage.jsx
│       │   │   └── sections/                   # FeaturedPostSection, BlogGridSection, NewsletterSection
│       │   ├── ArticlePage/
│       │   ├── ContactPage/
│       │   │   ├── ContactPage.jsx
│       │   │   └── components/                 # ContactForm, ContactInfoPanel
│       │   ├── LegalPages/                     # PrivacyPage, TermsPage
│       │   └── NotFoundPage/
│       │
│       ├── services/                           # Capa de integración con .NET 10 (con fallback a mocks en desarrollo)
│       │   ├── apiClient.js                    # Wrapper fetch con VITE_API_URL, headers y manejo de errores HTTP
│       │   ├── contactService.js               # POST /api/contact
│       │   ├── newsletterService.js            # POST /api/newsletter
│       │   └── contentService.js               # GET servicios, perfiles, proyectos y artículos
│       │
│       ├── data/                               # Datos locales / mocks tipificados para desarrollo desacoplado
│       │   ├── navigation.js
│       │   ├── services.js
│       │   ├── team.js                         # Incluye los 5 perfiles completos
│       │   ├── projects.js
│       │   ├── posts.js
│       │   └── legal.js
│       │
│       ├── hooks/                              # Hooks reutilizables (a refinar en implementación)
│       │   ├── useDocumentTitle.js             # Título y meta description por ruta
│       │   ├── useToast.js
│       │   └── useLockBodyScroll.js
│       │
│       ├── utils/                              # Validadores de formulario, formateo de fechas, helpers
│       │   └── validators.js
│       │
│       └── routes/
│           └── AppRoutes.jsx                   # Definición centralizada de rutas + lazy loading
│
└── backend/                                    # Backend .NET 10 · Clean Architecture
    ├── StackFive.sln
    ├── Directory.Build.props                   # Configuración compartida (.NET 10, nullable, analyzers)
    │
    ├── src/
    │   ├── StackFive.Domain/                   # Capa 1: Núcleo sin dependencias externas
    │   │   ├── Entities/                       # ContactMessage, NewsletterSubscriber, BlogPost, Service, TeamMember, Project
    │   │   ├── ValueObjects/                   # Email, Slug
    │   │   ├── Enums/                          # RoleType, ContactStatus
    │   │   └── Exceptions/                     # DomainException
    │   │
    │   ├── StackFive.Application/              # Capa 2: Casos de uso, DTOs e interfaces (solo depende de Domain)
    │   │   ├── Common/
    │   │   │   ├── Interfaces/                 # IContactRepository, IBlogRepository, IEmailService, IUnitOfWork
    │   │   │   └── Models/                     # Result, PaginatedList
    │   │   ├── Features/
    │   │   │   ├── Contact/                    # SubmitContactCommand, DTOs, Validators
    │   │   │   ├── Newsletter/                 # SubscribeNewsletterCommand, Validators
    │   │   │   ├── Blog/                       # GetPostsQuery, GetPostBySlugQuery, DTOs
    │   │   │   ├── Services/                   # GetServicesQuery, GetServiceBySlugQuery
    │   │   │   ├── Team/                       # GetTeamQuery, GetRoleProfileQuery
    │   │   │   └── Projects/                   # GetProjectsQuery
    │   │   └── DependencyInjection.cs
    │   │
    │   ├── StackFive.Infrastructure/           # Capa 3: Implementaciones técnicas (depende de Application)
    │   │   ├── Persistence/
    │   │   │   ├── AppDbContext.cs
    │   │   │   ├── Configurations/             # EntityTypeConfiguration por entidad
    │   │   │   ├── Migrations/
    │   │   │   └── Repositories/               # Implementaciones concretas de repositorios
    │   │   ├── Email/                          # Implementación SMTP / Resend / SendGrid de IEmailService
    │   │   └── DependencyInjection.cs
    │   │
    │   └── StackFive.Api/                      # Capa 4: Punto de entrada HTTP (depende de Application + Infrastructure)
    │       ├── Program.cs                      # DI, CORS, OpenAPI/Swagger, middlewares globales
    │       ├── Endpoints/                      # ContactEndpoints, NewsletterEndpoints, BlogEndpoints, ServicesEndpoints, TeamEndpoints
    │       ├── Middlewares/                    # ExceptionHandlingMiddleware (ProblemDetails RFC 7807)
    │       └── appsettings.json
    │
    └── tests/
        ├── StackFive.Domain.Tests/
        ├── StackFive.Application.Tests/
        └── StackFive.Api.Tests/
```

### Principios de esta estructura

- **CSS Modules + Tokens globales**: `tokens.css` expone las variables exactas de Figma (`--color-ink-900`, `--color-primary-600`, `--font-heading`, etc.) y cada componente/sección encapsula su layout en `*.module.css`, evitando colisiones de clases.
- **Desacoplamiento Frontend ↔ Backend**: Las vistas solo llaman a `src/services/`. Así podés construir y validar el 100% de la UI contra `src/data/` y luego activar `VITE_USE_MOCKS=false` para consumir la API `.NET 10` sin modificar componentes.
- **Clean Architecture estricta en `.NET 10`**: Las dependencias siempre apuntan hacia adentro (`Api` e `Infrastructure` → `Application` → `Domain`), facilitando pruebas unitarias de casos de uso y el cambio de motor de base de datos o proveedor de email sin tocar reglas de negocio.

---

## 3. JavaScript vs. TypeScript en este Proyecto (Justificación y Diferencias)

Aunque el frontend arranca en **JavaScript**, vale tener claras las diferencias concretas respecto a **TypeScript** en un proyecto como **Stack-Five Web** conectado a un backend en **.NET 10**:

| Criterio | JavaScript (elección actual) | TypeScript |
| :--- | :--- | :--- |
| **Velocidad inicial** | Arranque inmediato, sin configuración de `tsconfig`, ni fricción escribiendo interfaces o tipos genéricos. | Requiere una pequeña inversión inicial de configuración y definición de tipos/contratos. |
| **Contratos con `.NET 10`** | Los DTOs que devuelve `.NET` se asumen por convención; si cambia el nombre de una propiedad en el backend, el error aparece recién en tiempo de ejecución (navegador). | Permite espejar los DTOs de C# (`ServiceDto`, `RoleProfileDto`, `BlogPostDto`) o incluso generarlos automáticamente desde OpenAPI/Swagger, detectando rupturas al compilar. |
| **Sistema de diseño (17 componentes)** | Las variantes (`variant="primary" \| "secondary" \| "ghost"`, `state="error"`) dependen de memoria o documentación; un typo pasa silenciosamente. | Autocompletado estricto en el IDE para props y variantes de `Button`, `Input`, `Card`, `SectionHeading`, evitando bugs visuales silenciosos. |
| **Refactorización a escala** | Cambiar la forma de un objeto en `src/data/team.js` (los 5 perfiles) obliga a buscar manualmente todos los usos en las vistas. | El compilador marca instantáneamente cada archivo afectado antes de levantar el servidor. |
| **Curva y equipo** | Más accesible si el foco inmediato es maquetar rápido y validar la UI contra Figma. | Coherente con la propuesta de valor que muestra el propio diseño de Stack-Five (*"Frontend en React y TypeScript"* en la card 01 del Mapa conectado) y muy natural para desarrolladores que vienen de C#/.NET (tipado estático similar). |

> [!TIP]
> **Punto medio práctico si arrancamos en JavaScript**:
> 1. Usar **JSDoc** (`@param`, `@returns`, `@typedef`) en `src/services/` y en los componentes base de `components/ui/` para obtener autocompletado y detección básica de errores en el IDE sin migrar a `.ts`.
> 2. Gracias a Vite, si en el futuro decidís migrar a TypeScript, la transición puede ser **incremental** (convivir `.jsx` y `.tsx` archivo por archivo sin reescribir el proyecto).

---

## 4. Hoja de Ruta Sugerida por Fases (Para cuando pasemos a código)

1. **Fase 1 · Scaffolding del Monorepo**: Inicializar `frontend/` (Vite + React + React Router + proxy `/api`) y solución base `backend/` (`.NET 10` con los 4 proyectos de Clean Architecture + `tests/`).
2. **Fase 2 · Sistema de Diseño Frontend**: Configurar `tokens.css`, fuentes (`Sora` y `Figtree`), los 8 iconos SVG y construir los primitivos en `components/ui/` cubriendo todos los estados de `04 · Estados`.
3. **Fase 3 · Layout Global y Ruteo**: `MainLayout`, `TopBar`, `Navbar`, `MobileMenuDrawer`, `Footer`, `Toast`, `AppRoutes` y `404`.
4. **Fase 4 · Pantallas Core**: Home (incluyendo `ConnectedServicesMap` fiel al diseño), Servicios, Detalle de servicio, Equipo y plantilla dinámica `/equipo/:rol` para los 5 perfiles.
5. **Fase 5 · Blog, Contacto y Legales**: `/blog`, `/blog/:slug`, `/contacto` (validaciones + estados de red + Toast) y `/privacidad` + `/terminos`.
6. **Fase 6 · Backend `.NET 10` e Integración**: Implementar casos de uso, repositorios, endpoints (`/api/contact`, `/api/newsletter`, contenido) y conectar `frontend/src/services/` contra la API real.
7. **Fase 7 · QA Responsive y Micro-interacciones**: Verificar fidelidad visual en `1440px`, `768px` y `390px`, y luego sumar micro-interacciones (ej. hover en conectores del Mapa conectado).

---

## 5. Estrategia de Verificación Futura

- **Frontend**: `npm run build` sin errores, pruebas visuales en `1440px`, `768px` y `390px` contra Figma, y validación de estados interactivos (menú móvil, acordeón FAQ, validaciones de formulario, estados de red y Toast).
- **Backend (`.NET 10`)**: `dotnet build` y `dotnet test` (tests unitarios en Domain/Application y tests de integración en Api), validación de CORS y contratos HTTP con OpenAPI/Swagger.
