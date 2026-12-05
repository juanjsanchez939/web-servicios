# Stack-Five · Mockups Figma — Plan de implementación

> **Para agentes:** SUB-SKILL REQUERIDA: usar `executing-plans` para implementar este plan tarea a tarea. Los pasos van con checkbox (`- [x]`).

**Goal:** Construir en Figma las 13 pantallas de la web de Stack-Five (8 desktop + 5 móvil) y el sistema de diseño, listas para que el equipo programe.

**Architecture:** Un archivo Figma nuevo con tres páginas (`01 · Sistema de diseño`, `02 · Desktop`, `03 · Móvil`). Primero se crean estilos y componentes; después cada pantalla se compone con auto-layout reutilizando esos componentes. Cada tarea termina con una captura de verificación.

**Tech Stack:** Figma MCP (`create_new_file`, `create_session`, `search_design_system`, `get_libraries`, `use_figma`), Sora + Figtree.

**Spec:** `docs/superpowers/specs/2026-11-29-stack-five-mockups-design.md`

## Global Constraints

- Idioma: español neutro. Marca: Stack-Five.
- Paleta: `#040D43`, `#0A165E`, `#2B4DFF`, `#4C6BFF`, `#6E4BFF`, `#A855F7`, `#FFFFFF`, `#F5F6FA`, `#E4E7F0`, `#0B1020`, `#585B6F`, `#9AA0B5`, `#22C55E`.
- Tipografía: Sora (600/700) en titulares; Figtree (400/500) en cuerpo y UI.
- Desktop 1440, contenido 1200, grid 12 col, gutter 24. Móvil 390.
- Radios: cards 16, inputs 10, botones 10, pills 999.
- Proyectos: 5 huecos con estado "Próximamente". Sin testimonios ni cifras inventadas.
- Nombres de equipo placeholder, marcados `[EJ]` en la capa.

## Review Focus

- Que ninguna pantalla use datos de cliente inventados.
- Que los componentes se reutilicen y no se dupliquen estilos sueltos.
- Que el móvil no sea solo el desktop encogido: nav hamburguesa y CTAs a ancho completo.
- Que el contraste texto/fondo cumpla AA en secciones oscuras y claras.

---

### Task 1: Archivo, páginas y estilos base

**Files:**
- Crear: archivo Figma `Stack-Five · Web`

**Consumes:** nada.
**Produces:** `fileKey`, `sessionId`, página de sistema, estilos de color y texto.

- [x] Crear archivo nuevo y sesión de Figma.
- [x] Crear las tres páginas con los nombres exactos del spec.
- [x] Publicar estilos de color (13 tokens) y estilos de texto (Display, H1, H2, H3, Body L, Body, Small, Caption).
- [x] Verificar con captura que la página 01 existe y los estilos están creados.

### Task 2: Sistema de diseño

**Files:**
- Editar: página `01 · Sistema de diseño`

**Consumes:** estilos de Task 1.
**Produces:** componentes Button, Badge, Card/Service, Card/Project, Card/Post, Card/Team, Input, Select, Textarea, Checkbox, Accordion, Breadcrumbs, Nav, MobileMenu, Footer, SectionHeading, Step, Quote, CTABand, SocialIcon.

- [x] Construir logo (wordmark + isotipo `[5]`).
- [x] Construir botones en sus 3 variantes y 4 estados.
- [x] Construir cards y campos de formulario con estados.
- [x] Construir nav, menú móvil, footer y CTABand.
- [x] Verificar con captura que todos los componentes están en la página 01.

### Task 3: Home desktop

- [x] Barra superior + nav sticky.
- [x] Hero con glow, chips de stack y tarjeta de código.
- [x] Banda de stack, servicios (5), por qué Stack-Five, proceso (4).
- [x] Proyectos (5 en "Próximamente"), equipo (5), blog (3), CTA, footer.
- [x] Verificar con captura el frame completo a 1440.

### Task 4: Servicios y Detalle de servicio

- [x] Servicios: hero corto, grid de 5, cómo trabajamos, FAQ, CTA.
- [x] Detalle: migas, hero, qué incluye, entregables, stack, proceso, caso relacionado, CTA.
- [x] Verificar con capturas ambos frames.

### Task 5: Equipo, Blog y Artículo

- [x] Equipo: hero, manifiesto, valores, 5 fichas, stack, CTA.
- [x] Blog: hero, destacado, filtros, grid de 6, newsletter.
- [x] Artículo: migas, cabecera, cuerpo con H2/H3, cita, CTA, relacionados.
- [x] Verificar con capturas los tres frames.

### Task 6: Contacto y 404

- [x] Contacto: hero, formulario completo, panel de datos, qué pasa después, FAQ.
- [x] 404: número, mensaje, CTA.
- [x] Verificar con capturas.

### Task 7: Móvil

- [x] Home, Servicios, Detalle, Equipo y Contacto a 390.
- [x] Nav hamburguesa y CTAs a ancho completo.
- [x] Verificar con capturas las cinco pantallas.

### Task 8: Revisión final

- [x] Revisar contraste, alineaciones y consistencia de tokens.
- [x] Comprobar que no hay datos inventados.
- [x] Entregar enlaces de los frames al usuario.

