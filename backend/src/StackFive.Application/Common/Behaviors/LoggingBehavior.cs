using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace StackFive.Application.Common.Behaviors;

public sealed partial class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        LogStarting(logger, requestName);

        var response = await next();

        stopwatch.Stop();
        LogCompleted(logger, requestName, stopwatch.ElapsedMilliseconds);

        return response;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Ejecutando solicitud CQRS {RequestName}")]
    private static partial void LogStarting(ILogger logger, string requestName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Solicitud CQRS {RequestName} completada en {ElapsedMs} ms")]
    private static partial void LogCompleted(ILogger logger, string requestName, long elapsedMs);
}
