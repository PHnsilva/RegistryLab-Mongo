namespace RegistryLab.Mongo.Api.Application.Contracts.Responses;

public sealed record UsuarioResponse(
    string Email,
    string Nome,
    string CodigoPessoa,
    int Idade,
    string Sexo);
