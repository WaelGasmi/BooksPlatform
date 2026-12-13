namespace AuthService.Models;

public class PromoteModel
{
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // Author | Admin | Reader
}
