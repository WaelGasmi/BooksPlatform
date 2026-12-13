using System.ComponentModel.DataAnnotations;

namespace AuthService.Models;

public class RegisterModel
{
    [StringLength(100)] public string FirstName { get; set; } = string.Empty;
    [StringLength(100)] public string LastName { get; set; } = string.Empty;
    [StringLength(128)] public string Email { get; set; } = string.Empty;
    [StringLength(256)] public string Password { get; set; } = string.Empty;
}
