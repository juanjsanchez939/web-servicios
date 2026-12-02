# Stack-Five · Web

Sitio de Stack-Five: estudio de producto de cinco especialistas en React, .NET, DevOps e IA.

Monorepo:

| Carpeta | Estado | Stack |
|---|---|---|
| `frontend/` | Implementado | React 19 + Vite + CSS Modules (JavaScript) |
| `backend/` | Pendiente (fase 6) | .NET 10 · Clean Architecture |

Diseño de referencia en `design/` (`tokens.json`, `illustrations/` y los mockups en `reference/`).

## Frontend

```bash
cd frontend
npm install
npm run dev        # http://localhost:5173
npm run build      # build de producción en dist/
npm run test       # Vitest en modo watch
npm run test:run   # suite completa una vez
npm run lint       # oxlint
```

### Rutas

`/` · `/servicios` · `/servicios/:slug` · `/equipo` · `/equipo/:rol` · `/blog` ·
`/blog/:slug` · `/contacto` · `/privacidad` · `/terminos` · `*` → 404

### Datos y API

- Los contenidos viven en `src/data/` (servicios, equipo, proyectos, posts, legales).
- Las vistas consumen `src/services/` (`apiClient`, `contactService`, `newsletterService`).
- `frontend/.env.example`: `VITE_API_URL=/api` y `VITE_USE_MOCKS=true`.
- Con `VITE_USE_MOCKS=true` el formulario y el newsletter resuelven con mocks.
  Con `false` hacen `POST /api/contact` y `POST /api/newsletter` contra el backend .NET
  (proxy de Vite a `http://localhost:5000`).

### Sistema de diseño

- Tokens en `src/styles/tokens.css` (colores, tipografía, radios, espacios).
- Primitivos en `src/components/ui/`: Button, Badge, Input, Textarea, Select, Checkbox,
  Accordion, Breadcrumbs, SectionHeading, Step, SocialIcon y Toast.
- Cards en `src/components/cards/` y secciones compartidas en `src/components/sections/`.
- Fuentes self-hosted con `@fontsource` (Sora y Figtree).

### Accesibilidad

Foco visible, contraste AA, targets de 44 px en móvil, menú móvil con foco atrapado y
cierre con Escape, formularios con `aria-invalid` y mensajes asociados.

## Flujo de ramas

- `main`: integración final.
- `front-end`: desarrollo del frontend (rama actual de trabajo).
- `back-end` y `mobile`: reservadas para las próximas fases.

El plan de arquitectura está en `implementation_plan.md` y el plan de ejecución del
frontend en `docs/superpowers/plans/2026-12-02-stack-five-frontend.md`.
