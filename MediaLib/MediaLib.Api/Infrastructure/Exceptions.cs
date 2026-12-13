namespace MediaLib.Api.Infrastructure;

/// <summary>Exception métier convertie en réponse HTTP par le gestionnaire global.</summary>
public class ApiException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public sealed class RegleMetierException(string message) : ApiException(message, StatusCodes.Status400BadRequest);

public sealed class NonAutoriseException(string message) : ApiException(message, StatusCodes.Status401Unauthorized);

public sealed class AccesRefuseException(string message) : ApiException(message, StatusCodes.Status403Forbidden);

public sealed class RessourceIntrouvableException(string message) : ApiException(message, StatusCodes.Status404NotFound);

public sealed class ConflitException(string message) : ApiException(message, StatusCodes.Status409Conflict);
