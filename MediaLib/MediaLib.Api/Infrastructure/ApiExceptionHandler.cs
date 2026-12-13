using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Infrastructure;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ApiException apiException)
        {
            logger.LogError(exception, "Erreur non gérée");
            return false;
        }

        logger.LogInformation("Erreur métier {StatusCode} : {Message}", apiException.StatusCode, apiException.Message);

        httpContext.Response.StatusCode = apiException.StatusCode;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = apiException.StatusCode,
            Title = apiException.StatusCode switch
            {
                400 => "Règle métier non respectée",
                401 => "Authentification requise",
                403 => "Accès refusé",
                404 => "Ressource introuvable",
                409 => "Conflit",
                _ => "Erreur"
            },
            Detail = apiException.Message,
            Instance = httpContext.Request.Path
        }, cancellationToken);

        return true;
    }
}
