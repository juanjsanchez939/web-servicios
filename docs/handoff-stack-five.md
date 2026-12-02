# Stack-Five · Handoff de diseño

**Figma:** https://www.figma.com/design/jXkYnTFpSbe7zIQSxEYDY7
Archivo: `Stack-Five · Web`

Este documento acompaña los mockups para que el equipo pueda implementarlos sin
volver a preguntar por medidas, estados o contenido.

## Páginas del archivo

| Página | Contenido |
|---|---|
| `01 · Sistema de diseño` | Logo, color, tipografía y componentes |
| `02 · Desktop` | 10 pantallas a 1440 px (contenido 1200) |
| `03 · Móvil` | 10 pantallas a 390 px (contenido 342) |
| `04 · Estados` | Menú móvil abierto, formulario y botones |

## Inventario de pantallas

| Pantalla | Desktop | Tablet (768) | Móvil (390) |
|---|---|---|---|
| Home | ✅ | ✅ | ✅ |
| Servicios | ✅ | ✅ | ✅ |
| Detalle de servicio | ✅ | ✅ | ✅ |
| Equipo | ✅ | ✅ | ✅ |
| Blog | ✅ | ✅ | ✅ |
| Artículo | ✅ | ✅ | ✅ |
| Contacto | ✅ | ✅ | ✅ |
| 404 | ✅ | ✅ | ✅ |
| Privacidad | ✅ | — | ✅ |
| Términos | ✅ | — | ✅ |

## Rejilla y responsive

- **Desktop:** página 1440, contenedor 1200, 12 columnas, gutter 24.
- **Tablet:** página 768, contenedor 688, gutter 20.
- **Móvil:** página 390, contenedor 342.

Cómo colapsan las rejillas:

- Servicios y proyectos: 3 columnas → 2 → 1.
- Equipo: 5 en fila → 3 + 2 → 1.
- Blog: 3 → 2 → 1.
- Footer: 4 columnas → 3 → apilado.
- Hero: 2 columnas (texto + tarjeta) → apilado.
- Contacto: formulario + panel → apilado.

## Tokens

- `design/tokens.json`: colores, tipografía, radios, espacios, contenedores.
- `design/tailwind.tokens.js`: equivalente para `theme.extend` de Tailwind.

Colores principales: `#040D43` (fondo oscuro), `#2B4DFF` (primario),
`#6E4BFF` / `#A855F7` (degradados), `#F5F6FA` (superficie), `#585B6F` (texto).

Tipografía: **Sora** para titulares, **Figtree** para cuerpo y UI.

## Componentes

Botones (primario, secundario, ghost, deshabilitado, foco), badge, inputs,
select, textarea, checkbox, acordeón, breadcrumbs, cards (servicio, proyecto,
post, persona), nav, menú móvil, footer, CTA, pasos, cita e iconos sociales.

Los estados reales están en `04 · Estados`. En código conviene mapearlos a
variantes de un mismo componente.

## Contenido

- Todo el copy está en español y es editable sin tocar el diseño.
- **Proyectos:** 5 huecos en estado “Próximamente”. No hay cifras inventadas.
- **Testimonio:** no se incluye hasta tener una cita real.
- **Equipo:** nombres y roles reales sincronizados en todas las pantallas
  (Angela Publiese, Rodrigo Rivera, Lucas Fuentes, Rodrigo Alamino y Juan
  Sanchez). Las imágenes son ilustraciones de rol; se pueden sustituir por
  fotos reales manteniendo el encuadre.
- **Contacto:** email y teléfono son placeholder.
- **Blog:** 6 titulares de ejemplo sobre React, .NET, DevOps, IA y producto.

## Formulario de contacto

Campos: nombre, email, empresa, servicio, mensaje y consentimiento.
Estados: default, foco, error, deshabilitado y éxito (en `04 · Estados`).

Pendiente de decidir con el equipo:

- Proveedor: API propia en .NET, Formspree o Netlify Forms.
- Validación en cliente y servidor; mensaje de error por campo.
- Consentimiento RGPD enlazado a la política de privacidad.

## Accesibilidad

- Contraste mínimo AA en texto sobre fondos oscuros y claros.
- Foco visible en todos los interactivos (ring azul de 2 px).
- Áreas táctiles de 44 px mínimo en móvil.
- El menú móvil debe atrapar el foco y cerrarse con Escape.

## Estilo

- Radios: cards 20, botones e inputs 12, bandas 20–24, pills 999.
- Botones primarios con degradado `#2B4DFF → #4C6BFF` y sombra azul suave.
- Cards claras con sombra difusa (`y 10`, blur 24–26, 5 % de opacidad).
- Imágenes a sangre en las cards (team, post, servicio) y recortadas con
  `CROP` para centrar el sujeto.
- Fondos oscuros con glow radial violeta; textos de apoyo en `text/300`.
- Tecnologías como pills neutros con icono de marca a color: React, TypeScript,
  .NET, Docker, PostgreSQL, Azure, OpenAI/IA, Figma, Vite, Next.js, Tailwind,
  Storybook, Playwright, C# y Google Workspace.

## Ilustraciones

- `design/illustrations/`: `hero-studio.png`, `frontend.png`, `backend.png`,
  `devops.png`, `ai.png`, `analysis.png`, `contact.png`, `lost.png`, `team.png`
  y los cinco roles `role-pm.png`, `role-backend.png`, `role-frontend.png`,
  `role-fullstack.png`, `role-devops.png`.
- Estilo: isométrico, navy/violeta, sin texto.
- Dónde se usan: hero de Home, banners de servicios, portadas de blog y
  artículo, proyectos, banda de Equipo, fichas de rol, panel de Contacto,
  Detalle y 404.
- Aplicadas en desktop, tablet y móvil. Son sustituibles sin tocar layout:
  solo cambia el relleno de imagen del frame.

## Pendiente de producción

1. Logo definitivo en SVG + favicon (ahora hay una propuesta).
2. Imágenes OG para blog y proyectos a partir de estas ilustraciones.
3. Contenido real de equipo, casos y datos de contacto.
4. Legal revisado por asesoría.
5. Versión FR, si se retoma.

El set de iconos base (check, arrow, code, shield, spark, mail, menu,
database) está en `01 · Sistema de diseño`.
