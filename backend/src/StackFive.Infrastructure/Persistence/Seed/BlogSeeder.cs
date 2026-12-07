using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Infrastructure.Persistence.Seed;

public sealed partial class BlogSeeder(
    AppDbContext dbContext,
    ILogger<BlogSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var existingSlugs = (await dbContext.BlogPosts
                .AsNoTracking()
                .Select(p => p.Slug)
                .ToListAsync(cancellationToken))
            .Select(s => s.Value)
            .ToHashSet(StringComparer.Ordinal);

        var initialPosts = BuildInitialPosts()
            .Where(p => !existingSlugs.Contains(p.Slug.Value))
            .ToList();

        if (initialPosts.Count == 0)
        {
            return;
        }

        await dbContext.BlogPosts.AddRangeAsync(initialPosts, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        LogSeededPosts(logger, initialPosts.Count);
    }

    private static BlogPost[] BuildInitialPosts() =>
    [
        BlogPost.Create(
            slug: "react-que-va-a-crecer",
            title: "Cómo estructuramos una app React que va a crecer",
            excerpt: "Qué decisiones tomamos antes de escribir el primer componente para que el proyecto no se vuelva difícil de tocar.",
            category: "React",
            publishedAt: new DateOnly(2026, 11, 12),
            readTimeMinutes: 6,
            authorSlug: "lucas-fuentes",
            imageUrl: "/images/frontend.png",
            isFeatured: true,
            body:
            [
                PostBlock.Paragraph("Una aplicación React no se vuelve difícil por la cantidad de componentes, sino por las decisiones que quedaron implícitas. Antes de escribir código definimos dónde vive el estado, cómo se obtienen los datos y qué partes son intercambiables."),
                PostBlock.H2("Separar datos, vista y navegación"),
                PostBlock.Paragraph("Las vistas no llaman directamente a la API. Pasan por una capa de servicios con contratos estables. Así podemos construir la interfaz con mocks y cambiar la fuente de datos sin reescribir pantallas."),
                PostBlock.H3("Componentes con una sola responsabilidad"),
                PostBlock.Paragraph("Un componente que mezcla obtención de datos, formato y presentación es difícil de probar. Preferimos componentes de presentación pequeños y contenedores explícitos."),
                PostBlock.Code("export function ServiceCard({ service }) {\n  return <Card title={service.title} href={service.href} />\n}"),
                PostBlock.List(
                    "Servicios aislados para cada recurso",
                    "Hooks para estado compartido, no para todo",
                    "Rutas declaradas en un único lugar"),
                PostBlock.Quote("Si no sabes dónde vive un dato, el problema no es React: es la estructura."),
                PostBlock.H2("Medir antes de optimizar"),
                PostBlock.Paragraph("Agregamos presupuesto de rendimiento desde el inicio. Sin una medición previa, cualquier optimización es una apuesta."),
            ]),

        BlogPost.Create(
            slug: "apis-dotnet-antes-de-exponer",
            title: "APIs en .NET: lo que revisamos antes de exponer un endpoint",
            excerpt: "Contratos, errores y autorización. Una lista corta que evita la mayoría de los incidentes evitables.",
            category: ".NET",
            publishedAt: new DateOnly(2026, 10, 28),
            readTimeMinutes: 7,
            authorSlug: "rodrigo-rivera",
            imageUrl: "/images/backend.png",
            body:
            [
                PostBlock.Paragraph("Un endpoint nuevo es una promesa pública. Antes de exponerlo revisamos qué recibe, qué devuelve y qué pasa cuando algo falla."),
                PostBlock.H2("Contrato primero"),
                PostBlock.Paragraph("Definimos el contrato y los errores posibles antes de implementar. Si el cliente tiene que adivinar qué significa un 400, el contrato está incompleto."),
                PostBlock.List(
                    "Validación de entrada en servidor",
                    "Errores con formato estable",
                    "Autorización por recurso, no solo por sesión"),
                PostBlock.H3("Datos consistentes"),
                PostBlock.Paragraph("Las migraciones se revisan como código y se prueban contra una copia realista. Un cambio de esquema sin plan de vuelta atrás es una deuda cara."),
                PostBlock.Quote("La seguridad no es una capa final: es una decisión de diseño."),
            ]),

        BlogPost.Create(
            slug: "docker-limites-en-produccion",
            title: "Docker en producción: límites de recursos y qué mirar primero",
            excerpt: "Los contenedores sin límites compiten por la misma máquina. Así lo resolvimos sin complicar la operación.",
            category: "DevOps",
            publishedAt: new DateOnly(2026, 10, 9),
            readTimeMinutes: 5,
            authorSlug: "juan-sanchez",
            imageUrl: "/images/devops.png",
            body:
            [
                PostBlock.Paragraph("Un contenedor sin límites puede consumir toda la memoria del host y arrastrar al resto de los servicios. El problema aparece en el peor momento."),
                PostBlock.H2("Límites explícitos"),
                PostBlock.Paragraph("Definimos requests y limits por servicio, y ajustamos con métricas reales. Sin observabilidad, los límites son adivinanzas."),
                PostBlock.List(
                    "Límites de memoria por contenedor",
                    "Alertas de reinicios",
                    "Copias de seguridad verificadas"),
                PostBlock.H3("Un pipeline que se pueda leer"),
                PostBlock.Paragraph("El pipeline tiene pasos con nombres claros y falla rápido. Si algo se rompe, cualquiera del equipo entiende dónde mirar."),
            ]),

        BlogPost.Create(
            slug: "automatizaciones-ia-que-ahorran",
            title: "Automatizaciones con IA que sí ahorran tiempo",
            excerpt: "Tres criterios para decidir qué automatizar y qué conviene dejar en manos de una persona.",
            category: "IA",
            publishedAt: new DateOnly(2026, 9, 21),
            readTimeMinutes: 6,
            authorSlug: "rodrigo-canadas",
            imageUrl: "/images/ai.png",
            body:
            [
                PostBlock.Paragraph("La IA sirve cuando la tarea es repetitiva, el contexto se puede acotar y el resultado se puede revisar. Fuera de ahí, suele agregar ruido."),
                PostBlock.H2("Empezar por el flujo, no por el modelo"),
                PostBlock.Paragraph("Antes de elegir una herramienta, dibujamos el proceso completo. Muchas veces la mayor mejora está en ordenar la entrada de datos."),
                PostBlock.List(
                    "Tareas con criterio de éxito verificable",
                    "Revisión humana en decisiones sensibles",
                    "Registro de cada acción automática"),
                PostBlock.Quote("Automatizar un proceso desordenado solo produce errores más rápido."),
            ]),

        BlogPost.Create(
            slug: "rendimiento-medir-antes-de-optimizar",
            title: "Rendimiento frontend: medir antes de optimizar",
            excerpt: "Qué métricas miramos y por qué el tamaño del bundle no cuenta toda la historia.",
            category: "Rendimiento",
            publishedAt: new DateOnly(2026, 9, 2),
            readTimeMinutes: 5,
            authorSlug: "lucas-fuentes",
            imageUrl: "/images/hero-studio.png",
            body:
            [
                PostBlock.Paragraph("Una página puede pesar poco y sentirse lenta. La diferencia está en cuándo se descarga, se interpreta y se pinta cada recurso."),
                PostBlock.H2("Métricas que importan"),
                PostBlock.Paragraph("Miramos LCP, INP y CLS en dispositivos y redes reales. Un laboratorio rápido no reemplaza la experiencia del usuario."),
                PostBlock.List(
                    "Imágenes con tamaño correcto",
                    "Fuentes con display swap",
                    "JavaScript diferido por ruta"),
                PostBlock.H3("Optimizar con evidencia"),
                PostBlock.Paragraph("Cada cambio se mide antes y después. Si la mejora no aparece en los datos, no era el cuello de botella."),
            ]),

        BlogPost.Create(
            slug: "del-backlog-al-roadmap",
            title: "Del backlog al roadmap: cómo priorizamos con el cliente",
            excerpt: "Un backlog ordenado por impacto y esfuerzo evita discusiones circulares y fechas inventadas.",
            category: "Producto",
            publishedAt: new DateOnly(2026, 8, 14),
            readTimeMinutes: 6,
            authorSlug: "angela-pugliese",
            imageUrl: "/images/analysis.png",
            body:
            [
                PostBlock.Paragraph("Priorizar no es elegir todo lo urgente. Es acordar qué problema resolvemos primero y qué queda explícitamente afuera."),
                PostBlock.H2("Impacto, esfuerzo y riesgo"),
                PostBlock.Paragraph("Cada ítem tiene una hipótesis de impacto y una estimación de esfuerzo. Los riesgos técnicos se adelantan antes de comprometer fechas."),
                PostBlock.List(
                    "Un objetivo por incremento",
                    "Criterios de aceptación antes de programar",
                    "Revisión de alcance al cerrar cada etapa"),
                PostBlock.Quote("Un roadmap sin criterios de aceptación es una lista de deseos."),
            ]),
    ];

    [LoggerMessage(Level = LogLevel.Information, Message = "BlogSeeder insertó {Count} artículo(s) inicial(es)")]
    private static partial void LogSeededPosts(ILogger logger, int count);
}
