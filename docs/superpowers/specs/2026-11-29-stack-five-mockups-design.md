# Stack-Five · Mockups web en Figma

**Fecha:** 29/11/2026
**Estado:** borrador para aprobación
**Base:** Techlo Lite (Astro) — `techlo-lite-astro.pages.dev`

## 1. Intención y por qué

Stack-Five es un estudio técnico de cinco personas. Necesita una web de negocio
en español que sirva para vender sus servicios y que el propio equipo pueda
implementar después en código (React + TypeScript en frontend, .NET en backend).

Este documento define los mockups que se van a construir en Figma. No incluye
código ni implementación: el equipo programa a partir de los mockups.

## 2. Objetivos

- Un set completo de pantallas en español, listo para empezar a programar.
- Lenguaje visual heredado del theme: azul marino profundo, acento azul/violeta,
  titulares Sora, aire tecnológico.
- Estructura adaptada a un equipo de 5, no a una consultora genérica.
- Desktop y móvil de las pantallas clave, con componentes y tokens reutilizables.
- Handoff limpio: capas nombradas, auto-layout, estilos de color y texto.

## 3. No objetivos

- No se escribe código de producción.
- No se monta backend, formularios reales ni CMS.
- No hay versión en francés ni multi-idioma.
- No hay fotografía de stock ni banco de imágenes real.
- No se hace Code Connect ni mapeo Figma → componentes de código.

## 4. Anti-objetivos

- Que parezca una plantilla sin adaptar.
- Cifras inventadas tipo "500+ proyectos" o "20 años de experiencia".
- Grid de 8 personas o secciones de empresa grande.
- Estética corporativa genérica con fotos de apretón de manos.

## 5. Restricciones

- Idioma: español neutro (se puede ajustar a España o LatAm).
- Marca: **Stack-Five**. Placeholder de contacto: `hola@stack-five.dev`,
  `+34 600 000 000`, "Madrid · Remoto".
- Herramienta: Figma (archivo nuevo vía MCP).
- El theme es la base, pero se reestructura el contenido.

## 6. Enfoques considerados

1. **Recreación fiel del theme.** Solo traducir y cambiar logo. Rápido, pero
   arrastra secciones de empresa grande y no representa a un equipo de 5.
2. **Adaptación del theme (elegido).** Se mantiene el lenguaje visual y se
   reescribe la arquitectura de información para un estudio de producto.
3. **Rediseño con identidad nueva.** Otra paleta y tipografía. Más trabajo y
   se pierde la base que el cliente ya validó.

El cliente eligió la opción 2.

## 7. Sistema visual

### Color

| Token | Hex | Uso |
|---|---|---|
| `ink/900` | `#040D43` | Fondo oscuro principal, footer |
| `ink/800` | `#0A165E` | Superficies oscuras secundarias |
| `primary/600` | `#2B4DFF` | Botón primario, enlaces, acentos |
| `primary/500` | `#4C6BFF` | Hover, iconos |
| `violet/500` | `#6E4BFF` | Degradados y glow |
| `violet/400` | `#A855F7` | Brillo radial del hero |
| `surface/0` | `#FFFFFF` | Fondo claro |
| `surface/50` | `#F5F6FA` | Secciones alternas, cards |
| `border/200` | `#E4E7F0` | Bordes y divisores |
| `text/900` | `#0B1020` | Titulares sobre claro |
| `text/500` | `#585B6F` | Texto de cuerpo |
| `text/300` | `#9AA0B5` | Texto secundario sobre oscuro |
| `success` | `#22C55E` | Estados y checklists |

Degradado de marca: radial violeta (`#A855F7` al 18–22 % de opacidad) sobre
`#040D43`, con patrón de puntos/mapa sutil y grano ligero.

### Tipografía

- **Titulares:** Sora, 600/700. Display 64/68, H1 48/56, H2 36/44, H3 24/32.
- **Cuerpo y UI:** Figtree, 400/500. Body 16/26, body-large 18/30, small 14/22,
  caption 12/18.
- Tracking ligeramente negativo en display y H1 (−1 % a −2 %).

### Forma y espacio

- Contenedor 1200 px, grid de 12 columnas, gutter 24.
- Radios: cards 16, inputs 10, botones 10, pills 999.
- Escala de espacio: 4, 8, 12, 16, 24, 32, 48, 64, 96, 128.
- Sombras suaves y difusas; en oscuro se sustituyen por bordes `white/8`.

### Imágenes

Sin fotos. Se usan: degradados, tarjetas con snippet de código o UI, monogramas
para el equipo y miniaturas geométricas para proyectos y blog. Decisión del
constructor, revisable.

### Marca y logo

No hay logo previo. Se propone un wordmark "Stack-Five" en Sora 700, con el
guion como acento en `primary/600`, más un isotipo simple de corchetes `[5]`
para favicon y avatares. Se incluye en la página de sistema de diseño y se
aplica en nav, footer y portada.

## 8. Pantallas

### Desktop — ancho 1440, contenido 1200

1. **Home**
   1. Barra superior oscura: horario, email, teléfono.
   2. Nav sticky: logo, Inicio, Servicios, Proyectos, Equipo, Blog, CTA "Hablemos".
   3. Hero: eyebrow "Estudio de producto · 5 especialistas", H1, subtítulo,
      dos CTAs, chips de stack y tarjeta de código flotante.
   4. Banda de stack: React, TypeScript, .NET, Docker, PostgreSQL, Azure, IA.
   5. Servicios: 5 cards (icono, título, descripción, enlace).
   6. Por qué Stack-Five: 3 argumentos + visual.
   7. Proceso: 4 pasos.
   8. Proyectos: 5 huecos en estado "Próximamente", sin datos ni cifras inventadas.
   9. Testimonio: se omite hasta tener una cita real; queda reservado en el archivo.
   10. Equipo: 5 fichas con rol.
   11. Blog: 3 artículos.
   12. CTA final.
   13. Footer: 4 columnas, contacto, legal y redes.

2. **Servicios** — hero corto, intro, grid de los 5 servicios, "cómo
   trabajamos" en 3 pasos, FAQ de 4 preguntas, CTA.

3. **Detalle de servicio** — migas, hero con resumen y CTA, "qué incluye"
   (checklist), entregables, stack, proceso, caso relacionado, CTA.

4. **Nosotros / Equipo** — hero, manifiesto a dos columnas, valores (3),
   equipo (5 fichas con rol y bio breve), stack, CTA.

5. **Blog** — hero, artículo destacado, filtros por categoría, grid de 6, newsletter.

6. **Artículo** — migas, título, autor y fecha, portada, cuerpo con H2/H3,
   cita, lista, CTA y relacionados.

7. **Contacto** — hero, formulario (nombre, email, empresa, servicio, mensaje,
   consentimiento), panel lateral con datos y horario, "qué pasa después" en 3
   pasos, FAQ breve.

8. **404** — número grande, mensaje y CTA a inicio.

**Proyectos** aparece en el nav como ancla a la sección de la Home
(`#proyectos`), no como pantalla propia. Si más adelante se quiere página de
portafolio, se añade como novena pantalla.

### Móvil — ancho 390

Home, Servicios, Detalle de servicio, Equipo y Contacto. Mismo orden, apilado,
nav con menú hamburguesa y CTAs a ancho completo.

## 9. Contenido (copy de trabajo)

- **H1 Home:** "Software a medida, del frontend al despliegue."
- **Subtítulo:** "Somos cinco especialistas en React, .NET, DevOps e IA. Diseñamos,
  construimos y desplegamos productos digitales que aguantan producción."
- **Servicios:** Desarrollo Frontend (React + TypeScript), Backend y APIs (.NET),
  DevOps y Cloud (Docker, CI/CD, bases de datos), Full-stack e IA (automatización,
  Google Workspace), Análisis y gestión de proyecto (BA/PM).
- **Proceso:** 01 Descubrimiento · 02 Diseño técnico · 03 Desarrollo · 04 Despliegue y soporte.
- **Proyectos:** cinco huecos con estado "Próximamente" hasta que haya casos reales.
- **Equipo:** Lucía Ferrer (BA/PM · Analista y Project Manager), Diego Salas (Backend),
  Marina Ortiz (Frontend), Javier Ríos (Full-stack e IA), Andrés Molina (DevOps).
  Nombres placeholder.
- **Blog:** 6 titulares sobre React, .NET, Docker, IA y rendimiento.

Todo el copy es de trabajo y se puede sustituir sin tocar el diseño.

**Contenido pendiente:** el material real está en construcción. Las cinco fichas
de proyecto se muestran con estado "Próximamente" y el testimonio se omite hasta
tener una cita real. Los nombres del equipo son placeholder y se marcan con el
prefijo `[EJ]` en la capa. No se inventan cifras de resultados.

## 10. Componentes y handoff

Componentes: Button (primario, secundario, ghost), Badge, Card/Service,
Card/Project, Card/Post, Card/Team, Input, Select, Textarea, Checkbox,
Accordion/FAQ, Breadcrumbs, Nav, MobileMenu, Footer, SectionHeading, Step,
Quote, CTABand, SocialIcon.

Estados incluidos: hover, focus, disabled y error en campos; link activo en nav;
acordeón abierto/cerrado; menú móvil abierto.

El archivo de Figma tendrá tres páginas:

1. `01 · Sistema de diseño` — color, tipografía, botones, cards, formularios.
2. `02 · Desktop` — las 8 pantallas a 1440.
3. `03 · Móvil` — las 5 pantallas a 390.

Requisitos: auto-layout en todo, capas nombradas, estilos de color y texto
publicados, y frames agrupados por pantalla.

## 11. A criterio del constructor

- Composición exacta de los visuales abstractos y tarjetas de código.
- Ajuste fino de tamaños, sombras y espaciados.
- Copy definitivo de párrafos secundarios y FAQ.
- Monogramas y miniaturas geométricas.

## 12. Entregable

Archivo Figma "Stack-Five · Web" con las 13 pantallas (8 desktop + 5 móvil) y
la página de sistema de diseño. Se entrega para aprobación visual antes de que
el equipo empiece a programar.
