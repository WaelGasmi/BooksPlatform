namespace MediaLib.Web.Client.Services;

public sealed class ApiClientException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
