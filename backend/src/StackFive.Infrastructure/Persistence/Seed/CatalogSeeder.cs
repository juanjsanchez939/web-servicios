using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StackFive.Domain.Entities;

namespace StackFive.Infrastructure.Persistence.Seed;

public sealed partial class CatalogSeeder(
    AppDbContext dbContext,
    ILogger<CatalogSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var servicesAdded = await SeedServicesAsync(cancellationToken);
        var faqsAdded = await SeedFaqsAsync(cancellationToken);
        var teamAdded = await SeedTeamAsync(cancellationToken);
        var projectsAdded = await SeedProjectsAsync(cancellationToken);

        if (servicesAdded + faqsAdded + teamAdded + projectsAdded > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            LogSeededCatalogs(logger, servicesAdded, faqsAdded, teamAdded, projectsAdded);
        }
    }

    private async Task<int> SeedServicesAsync(CancellationToken cancellationToken)
    {
        var existing = (await dbContext.Services
                .AsNoTracking()
                .Select(s => s.Slug)
                .ToListAsync(cancellationToken))
            .Select(s => s.Value)
            .ToHashSet(StringComparer.Ordinal);

        var missing = BuildInitialServices()
            .Where(s => !existing.Contains(s.Slug.Value))
            .ToList();

        if (missing.Count > 0)
        {
            await dbContext.Services.AddRangeAsync(missing, cancellationToken);
        }

        return missing.Count;
    }

    private async Task<int> SeedFaqsAsync(CancellationToken cancellationToken)
    {
        var existing = (await dbContext.ServiceFaqs
                .AsNoTracking()
                .Select(f => f.Code)
                .ToListAsync(cancellationToken))
            .Select(c => c.Value)
            .ToHashSet(StringComparer.Ordinal);

        var missing = BuildInitialFaqs()
            .Where(f => !existing.Contains(f.Code.Value))
            .ToList();

        if (missing.Count > 0)
        {
            await dbContext.ServiceFaqs.AddRangeAsync(missing, cancellationToken);
        }

        return missing.Count;
    }

    private async Task<int> SeedTeamAsync(CancellationToken cancellationToken)
    {
        var existing = (await dbContext.TeamMembers
                .AsNoTracking()
                .Select(m => m.Slug)
                .ToListAsync(cancellationToken))
            .Select(s => s.Value)
            .ToHashSet(StringComparer.Ordinal);

        var missing = BuildInitialTeam()
            .Where(m => !existing.Contains(m.Slug.Value))
            .ToList();

        if (missing.Count > 0)
        {
            await dbContext.TeamMembers.AddRangeAsync(missing, cancellationToken);
        }

        return missing.Count;
    }

    private async Task<int> SeedProjectsAsync(CancellationToken cancellationToken)
    {
        var existing = (await dbContext.Projects
                .AsNoTracking()
                .Select(p => p.Slug)
                .ToListAsync(cancellationToken))
            .Select(s => s.Value)
            .ToHashSet(StringComparer.Ordinal);

        var missing = BuildInitialProjects()
            .Where(p => !existing.Contains(p.Slug.Value))
            .ToList();

        if (missing.Count > 0)
        {
            await dbContext.Projects.AddRangeAsync(missing, cancellationToken);
        }

        return missing.Count;
    }

    private static ServiceOffering[] BuildInitialServices() =>
    [
        ServiceOffering.Create(
            slug: "frontend",
            title: "Desarrollo Frontend",
            shortTitle: "Frontend",
            excerpt: "React y TypeScript. Interfaces rápidas y accesibles.",
            icon: "code",
            imageUrl: "/images/frontend.png",
            idealFor: "Productos con interfaz compleja",
            duration: "4–8 semanas",
            summary: "Interfaces rápidas, accesibles y mantenibles con React y TypeScript. El frontend como sistema, no como suma de pantallas.",
            features:
            [
                "Componentes reutilizables con React y TypeScript",
                "Estado y datos sin sobrecargar la interfaz",
                "Accesibilidad AA, foco visible y navegación por teclado",
                "Rendimiento medido antes de optimizar",
                "Design system y tokens compartidos con el resto del producto",
                "Pruebas de componentes y de flujos críticos",
            ],
            deliverables:
            [
                "Aplicación React desplegable",
                "Design system implementado y documentado",
                "Informe de rendimiento y accesibilidad",
            ],
            stack: ["React", "TypeScript", "Vite", "CSS Modules", "Playwright"],
            displayOrder: 1),

        ServiceOffering.Create(
            slug: "backend",
            title: "Backend y APIs",
            shortTitle: "Backend",
            excerpt: "Servicios en .NET con datos y seguridad bien resueltos.",
            icon: "database",
            imageUrl: "/images/backend.png",
            idealFor: "Productos con reglas de negocio y datos sensibles",
            duration: "4–8 semanas",
            summary: "Servicios en .NET con datos y seguridad resueltos. Contratos claros y decisiones documentadas antes de exponer un endpoint.",
            features:
            [
                "APIs HTTP con contratos documentados",
                "Modelo de datos y migraciones controladas",
                "Autenticación, autorización y validación en servidor",
                "Integración con bases de datos relacionales",
                "Colas, tareas en segundo plano y correo transaccional",
                "Pruebas de casos de uso y de integración",
            ],
            deliverables:
            [
                "API .NET desplegable con OpenAPI",
                "Modelo de datos y migraciones",
                "Documentación de endpoints y errores",
            ],
            stack: [".NET", "C#", "PostgreSQL", "EF Core", "Azure"],
            displayOrder: 2),

        ServiceOffering.Create(
            slug: "devops",
            title: "DevOps y Cloud",
            shortTitle: "DevOps",
            excerpt: "Docker, CI/CD y bases de datos.",
            icon: "shield",
            imageUrl: "/images/devops.png",
            idealFor: "Equipos que necesitan entregar sin fricción",
            duration: "3–6 semanas",
            summary: "Docker, CI/CD y bases de datos. Automatizamos la entrega y dejamos la infraestructura observable y reproducible.",
            features:
            [
                "Contenedores Docker para desarrollo y producción",
                "Pipelines de integración y despliegue continuo",
                "Infraestructura como código y entornos reproducibles",
                "Bases de datos administradas con copias verificadas",
                "Métricas, logs y alertas útiles",
                "Guías de operación y respuesta a incidentes",
            ],
            deliverables:
            [
                "Pipeline CI/CD funcionando",
                "Infraestructura declarada en código",
                "Runbook de operación y respaldo",
            ],
            stack: ["Docker", "Azure", "GitHub Actions", "PostgreSQL", "Linux"],
            displayOrder: 3),

        ServiceOffering.Create(
            slug: "ia-fullstack",
            title: "Full-stack e IA",
            shortTitle: "Full-stack e IA",
            excerpt: "Automatizaciones e integración con Google Workspace.",
            icon: "spark",
            imageUrl: "/images/ai.png",
            idealFor: "Procesos manuales que se pueden automatizar",
            duration: "3–6 semanas",
            summary: "Automatizaciones, asistentes e integración con Google Workspace. IA con trazabilidad, no de adorno.",
            features:
            [
                "Automatizaciones entre formularios, correo y hojas de cálculo",
                "Integración con Google Workspace y APIs internas",
                "Asistentes con contexto acotado y revisión humana",
                "Extracción y clasificación de documentos",
                "Trazabilidad de cada acción automática",
                "Costos y límites medidos antes de escalar",
            ],
            deliverables:
            [
                "Automatización desplegada y monitoreada",
                "Documentación de flujos y credenciales",
                "Guía de uso para el equipo",
            ],
            stack: ["TypeScript", ".NET", "Google Workspace", "OpenAI", "n8n"],
            displayOrder: 4),

        ServiceOffering.Create(
            slug: "analisis",
            title: "Análisis y gestión",
            shortTitle: "Análisis",
            excerpt: "Alcance, roadmap y seguimiento con un BA/PM en el equipo.",
            icon: "analysis",
            imageUrl: "/images/analysis.png",
            idealFor: "Productos que necesitan orden antes de escalar",
            duration: "2–4 semanas",
            summary: "Alcance, roadmap y seguimiento con un BA/PM en el equipo. Del negocio a un plan ejecutable.",
            features:
            [
                "Relevamiento de procesos y requisitos",
                "Alcance por incrementos y criterios de aceptación",
                "Priorización con impacto y esfuerzo",
                "Seguimiento de riesgos y dependencias",
                "Documentación viva para el equipo",
                "Un único punto de contacto con el cliente",
            ],
            deliverables:
            [
                "Mapa de alcance y roadmap",
                "Historias con criterios de aceptación",
                "Tablero de seguimiento",
            ],
            stack: ["Google Workspace", "Figma", "Notion", "Miro"],
            displayOrder: 5),
    ];

    private static ServiceFaq[] BuildInitialFaqs() =>
    [
        ServiceFaq.Create(
            "empezados",
            "¿Trabajas con proyectos ya empezados?",
            "Sí. Revisamos el estado, documentamos lo que hay y proponemos un plan para continuar sin romper lo que funciona.",
            displayOrder: 1),
        ServiceFaq.Create(
            "precio",
            "¿Cómo fijas el precio?",
            "Por alcance y fases: una discovery corta y un presupuesto cerrado por entrega.",
            displayOrder: 2),
        ServiceFaq.Create(
            "interlocutor",
            "¿Quién es mi interlocutor?",
            "El BA/PM del equipo. Está en las reuniones y en el día a día del proyecto.",
            displayOrder: 3),
        ServiceFaq.Create(
            "lanzamiento",
            "¿Qué pasa después del lanzamiento?",
            "Incluimos un periodo de soporte y podemos quedar para mantenimiento y evolución.",
            displayOrder: 4),
    ];

    private static TeamMember[] BuildInitialTeam() =>
    [
        TeamMember.Create(
            slug: "angela-publiese",
            name: "Angela Publiese",
            role: "BA/PM · Analista y Project Manager",
            shortRole: "BA/PM",
            imageUrl: "/images/role-pm.png",
            bio: "Convierte el negocio en alcance ejecutable y coordina el proyecto.",
            skills: ["Relevamiento", "Alcance y roadmap", "Priorización", "Documentación"],
            tools: ["Google Workspace", "Notion", "Figma", "Miro"],
            contributions:
            [
                "Un único punto de contacto para el cliente",
                "Criterios de aceptación claros antes de programar",
                "Seguimiento de riesgos y dependencias",
            ],
            displayOrder: 1),

        TeamMember.Create(
            slug: "rodrigo-rivera",
            name: "Rodrigo Rivera",
            role: "Backend Engineer · .NET",
            shortRole: "Backend",
            imageUrl: "/images/role-backend.png",
            bio: "Diseña servicios y modelos de datos que aguantan producción sin sorpresas.",
            skills: ["APIs HTTP", "Modelo de datos", "Seguridad", "Pruebas de integración"],
            tools: [".NET", "C#", "PostgreSQL", "EF Core", "Azure"],
            contributions:
            [
                "Contratos de API documentados",
                "Migraciones controladas",
                "Validación y autorización en servidor",
            ],
            displayOrder: 2),

        TeamMember.Create(
            slug: "lucas-fuentes",
            name: "Lucas Fuentes",
            role: "Frontend Engineer · React/TS",
            shortRole: "Frontend",
            imageUrl: "/images/role-frontend.png",
            bio: "Construye interfaces rápidas y accesibles con componentes reutilizables.",
            skills: ["React", "TypeScript", "Accesibilidad", "Rendimiento"],
            tools: ["React", "Vite", "CSS Modules", "Storybook", "Playwright"],
            contributions:
            [
                "Design system implementado",
                "Navegación por teclado y foco visible",
                "Medición de rendimiento antes de optimizar",
            ],
            displayOrder: 3),

        TeamMember.Create(
            slug: "rodrigo-alamino",
            name: "Rodrigo Alamino",
            role: "Full-stack & IA",
            shortRole: "Full-stack e IA",
            imageUrl: "/images/role-fullstack.png",
            bio: "Conecta frontend, backend y automatizaciones para eliminar trabajo manual.",
            skills: ["Integraciones", "Automatización", "IA aplicada", "Full-stack"],
            tools: ["TypeScript", ".NET", "Google Workspace", "OpenAI", "n8n"],
            contributions:
            [
                "Automatizaciones con revisión humana",
                "Integraciones con herramientas del cliente",
                "Costos y límites medidos antes de escalar",
            ],
            displayOrder: 4),

        TeamMember.Create(
            slug: "juan-sanchez",
            name: "Juan Sanchez",
            role: "DevOps & Cloud",
            shortRole: "DevOps",
            imageUrl: "/images/role-devops.png",
            bio: "Deja la infraestructura reproducible, observable y con respaldos comprobados.",
            skills: ["Contenedores", "CI/CD", "Cloud", "Observabilidad"],
            tools: ["Docker", "Azure", "GitHub Actions", "PostgreSQL", "Linux"],
            contributions:
            [
                "Pipelines de entrega automatizados",
                "Infraestructura declarada en código",
                "Runbook de operación y respaldo",
            ],
            displayOrder: 5),
    ];

    private static Project[] BuildInitialProjects() =>
    [
        Project.Create("portal-de-clientes", "Portal de clientes", displayOrder: 1),
        Project.Create("panel-de-operaciones", "Panel de operaciones", displayOrder: 2),
        Project.Create("app-movil-de-campo", "App móvil de campo", displayOrder: 3),
        Project.Create("integracion-de-pagos", "Integración de pagos", displayOrder: 4),
        Project.Create("automatizacion-de-reportes", "Automatización de reportes", displayOrder: 5),
    ];

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "CatalogSeeder insertó {Services} servicios, {Faqs} FAQs, {Team} perfiles y {Projects} proyectos")]
    private static partial void LogSeededCatalogs(
        ILogger logger,
        int services,
        int faqs,
        int team,
        int projects);
}
