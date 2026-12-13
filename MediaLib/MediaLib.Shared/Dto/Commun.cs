namespace MediaLib.Shared.Dto;

/// <summary>Résultat paginé générique renvoyé par l'API.</summary>
public sealed class PageResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public int TotalCount { get; set; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool ADesPrecedents => Page > 1;
    public bool ADesSuivants => Page < TotalPages;
}

/// <summary>Réponse d'erreur normalisée (ProblemDetails simplifié).</summary>
public sealed class ErreurDto
{
    public string Message { get; set; } = string.Empty;
    public int Status { get; set; }
    public IDictionary<string, string[]>? Erreurs { get; set; }
}
