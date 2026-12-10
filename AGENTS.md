# Reglas para editar este portafolio

Aplican a cualquier persona o IA (Claude, Codex, Copilot…) que modifique el sitio.
Es el portafolio de Edgar Jair Vázquez Villarreal: Blazor WebAssembly (.NET 8)
publicado en GitHub Pages.

## Quién hace qué

Edgar repartió el trabajo así, para que dos IAs no se pisen:

- **ChatGPT: todo lo personal.** Lo que se dice de Edgar: título y frases del
  inicio, bio, experiencia, formación, certificaciones, habilidades, logros,
  descripción de proyectos y casos de estudio, y los textos para compartir
  (`<title>` y metas de `index.html`).
- **Claude: la inmersión del usuario.** Cómo se vive el sitio: animaciones, la
  celda de demostración, laboratorios interactivos, diseño visual, navegación,
  versión para celular, accesibilidad, rendimiento y despliegue.

Muchos archivos mezclan las dos cosas. La regla es:

- ChatGPT cambia **textos**: las entradas de `Services/LanguageService.cs`, las
  tuplas `(Es, En)` y los arreglos de contenido de cada página.
- Claude cambia **estructura y estilo**: el marcado de las páginas,
  `Components/`, `Layout/`, `wwwroot/css/app.css`, `wwwroot/js/animations.js`
  y `.github/workflows/`.
- Si una tarea necesita tocar la parte del otro, haz el cambio mínimo y dilo en
  el mensaje del commit. No reescribas lo que le toca al otro.

## Antes de editar

- Trae lo último de GitHub (`git pull`) antes de empezar: puede haber cambios de otra IA.
- Haz cambios pequeños y separados por tema. No reescribas secciones que no te pidieron.
- Cada push a `master` se publica al momento (`.github/workflows/deploy.yml`).
  Sube cambios solo cuando Edgar los haya aprobado.
- Debe compilar sin errores ni advertencias:
  `dotnet build EdgarJairVazquezVillarreal/EdgarJairVazquezVillarreal.csproj`.
- Si cambias `wwwroot/css/app.css` o `wwwroot/js/animations.js`, cambia también
  su `?v=` en `wwwroot/index.html`. Si no, los visitantes siguen viendo la
  versión anterior.

## Tono de los textos

- Nada de eslóganes genéricos como "conecto automatización y software" o
  "transformo problemas técnicos en soluciones". Di qué hace, con hechos concretos.
- Di lo que sí se hizo. No inventes cifras, y no llenes el texto de aclaraciones
  a la defensiva ("no equivale a…", "no se afirma…"). Si un dato no se puede
  sostener, quítalo.
- Todo texto visible va en español y en inglés: en `Services/LanguageService.cs`
  o con tuplas `(Es, En)` dentro de la página.
- El apellido lleva acento en el texto visible: **Vázquez**. El nombre del repo,
  los namespaces y las URL siguen sin acento.

## Qué no se publica

- Del trabajo actual: nombre del cliente final, del proyecto, de la planta o de su
  ciudad; números de parte, BOM, códigos SAP, proveedores, layouts ni diagramas.
  Descríbelo en genérico ("líneas de ensamble automotriz", "planta en EE. UU.").
- Capturas con planos reales, logotipos de empresas o datos de producción.
- Enlaces a repos privados. Usa capturas o demos con datos de ejemplo.
- Del negocio familiar: recetas, pagos, proveedores ni datos de empleados.
- Datos personales más allá del nombre, el correo profesional, GitHub y LinkedIn.
  Ni teléfono ni un CV que lo incluya.
- Puestos, fechas o logros que Edgar no haya confirmado.

## Dónde está cada cosa

- Textos compartidos: `Services/LanguageService.cs`.
- Proyectos destacados del inicio y de Proyectos: `Services/PortfolioCatalog.cs`.
- Casos de estudio (`/docs/industrial/{slug}`): `Pages/IndustrialCaseDoc.razor`.
- Plantilla de documentación: `Components/Docs`.
- Animaciones: `wwwroot/js/animations.js`. La celda del inicio es CSS puro, en
  `app.css`, sección "INICIO — CELDA DE DEMOSTRACIÓN".
- El despliegue copia `index.html` por cada `@page` y cada caso de
  `IndustrialCaseDoc`, para que esas páginas respondan 200. Las páginas nuevas
  quedan cubiertas sin tocar el workflow.
