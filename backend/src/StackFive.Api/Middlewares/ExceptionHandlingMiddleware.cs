using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using StackFive.Application.Common.Exceptions;
using StackFive.Domain.Exceptions;

namespace StackFive.Api.Middlewares;

public sealed partial class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            LogValidationFailed(logger, context.Request.Path, ex.Errors.Count());
            await WriteValidationProblemAsync(context, ex);
        }
        catch (DomainException ex)
        {
            LogDomainRejected(logger, context.Request.Path, ex.Message);
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (UnauthorizedException ex)
        {
            LogUnauthorized(logger, context.Request.Path, ex.Message);
            await WriteProblemAsync(context, StatusCodes.Status401Unauthorized, ex.Message);
        }
        catch (NotFoundException ex)
        {
            LogNotFound(logger, context.Request.Path, ex.Message);
            await WriteProblemAsync(context, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (ConflictException ex)
        {
            LogConflict(logger, context.Request.Path, ex.Message);
            await WriteProblemAsync(context, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (Exception ex)
        {
            LogUnhandled(logger, ex, context.Request.Path);
            await WriteProblemAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Ocurrió un error interno. Intenta de nuevo más tarde.");
        }
    }

    private static async Task WriteValidationProblemAsync(HttpContext context, ValidationException ex)
    {
        var errors = ex.Errors
            .GroupBy(e => ToCamelCase(e.PropertyName))
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        var problem = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Revisa los datos enviados.",
            Type = "https://httpstatuses.com/400",
            Instance = context.Request.Path,
        };

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/problem+json; charset=utf-8";
        await JsonSerializer.SerializeAsync(context.Response.Body, problem, JsonOptions);
    }

    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Type = $"https://httpstatuses.com/{statusCode}",
            Instance = context.Request.Path,
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json; charset=utf-8";
        await JsonSerializer.SerializeAsync(context.Response.Body, problem, JsonOptions);
    }

    private static string ToCamelCase(string propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            return string.Empty;
        }

        return JsonNamingPolicy.CamelCase.ConvertName(propertyName);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Validación fallida en {Path}: {ErrorCount} error(es)")]
    private static partial void LogValidationFailed(ILogger logger, PathString path, int errorCount);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Regla de dominio rechazada en {Path}: {Message}")]
    private static partial void LogDomainRejected(ILogger logger, PathString path, string message);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Acceso no autorizado en {Path}: {Message}")]
    private static partial void LogUnauthorized(ILogger logger, PathString path, string message);

    [LoggerMessage(Level = LogLevel.Information, Message = "Recurso no encontrado en {Path}: {Message}")]
    private static partial void LogNotFound(ILogger logger, PathString path, string message);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Conflicto en {Path}: {Message}")]
    private static partial void LogConflict(ILogger logger, PathString path, string message);

    [LoggerMessage(Level = LogLevel.Error, Message = "Error no controlado en {Path}")]
    private static partial void LogUnhandled(ILogger logger, Exception exception, PathString path);
}
