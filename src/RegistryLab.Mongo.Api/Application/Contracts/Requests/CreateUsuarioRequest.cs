using System.ComponentModel.DataAnnotations;

namespace RegistryLab.Mongo.Api.Application.Contracts.Requests;

public class CreateUsuarioRequest
{
    [Required]
    [StringLength(120, MinimumLength = 1)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 8)]
    public string Senha { get; set; } = string.Empty;

    [Required]
    [StringLength(20, MinimumLength = 1)]
    public string CodigoPessoa { get; set; } = string.Empty;

    [Range(0, 150)]
    public int Idade { get; set; }

    [Required]
    [StringLength(30, MinimumLength = 1)]
    public string Sexo { get; set; } = string.Empty;
}
