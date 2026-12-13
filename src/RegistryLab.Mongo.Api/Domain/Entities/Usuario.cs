using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace RegistryLab.Mongo.Api.Domain.Entities;

[BsonIgnoreExtraElements]
public class Usuario
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; private set; }

    [BsonElement("nome")]
    [Required]
    [MaxLength(120)]
    public string Nome { get; private set; } = string.Empty;

    [BsonElement("email")]
    [Required]
    [EmailAddress]
    [MaxLength(120)]
    public string Email { get; private set; } = string.Empty;

    [BsonElement("senhaHash")]
    [Required]
    [MaxLength(255)]
    public string SenhaHash { get; private set; } = string.Empty;

    [BsonElement("codigoPessoa")]
    [Required]
    [MaxLength(20)]
    public string CodigoPessoa { get; private set; } = string.Empty;

    [BsonElement("idade")]
    [Range(0, 150)]
    public int Idade { get; private set; }

    [BsonElement("sexo")]
    [Required]
    [MaxLength(30)]
    public string Sexo { get; private set; } = string.Empty;

    public Usuario() { }

    public Usuario(
        string nome,
        string email,
        string codigoPessoa,
        int idade,
        string sexo)
    {
        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
        CodigoPessoa = codigoPessoa.Trim();
        Idade = idade;
        Sexo = sexo.Trim();
    }

    public void DefinirSenhaHash(string senhaHash)
        => SenhaHash = senhaHash;

    public void Atualizar(
        string nome,
        string senhaHash,
        string codigoPessoa,
        int idade,
        string sexo)
    {
        Nome = nome.Trim();
        SenhaHash = senhaHash;
        CodigoPessoa = codigoPessoa.Trim();
        Idade = idade;
        Sexo = sexo.Trim();
    }

    public void AtualizarParcial(
        string? nome,
        string? senhaHash,
        string? codigoPessoa,
        int? idade,
        string? sexo)
    {
        Nome = string.IsNullOrWhiteSpace(nome) ? Nome : nome.Trim();
        SenhaHash = string.IsNullOrWhiteSpace(senhaHash) ? SenhaHash : senhaHash;
        CodigoPessoa = string.IsNullOrWhiteSpace(codigoPessoa) ? CodigoPessoa : codigoPessoa.Trim();
        Idade = idade ?? Idade;
        Sexo = string.IsNullOrWhiteSpace(sexo) ? Sexo : sexo.Trim();
    }
}
