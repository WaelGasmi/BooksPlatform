using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.Dto;

public sealed class ModifierProfilDto
{
    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(120)]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(120)]
    public string Nom { get; set; } = string.Empty;
}

public sealed class ChangerRoleDto
{
    [Required]
    public string Role { get; set; } = string.Empty;
}

public sealed class ChangerActivationDto
{
    public bool EstActif { get; set; }
}
