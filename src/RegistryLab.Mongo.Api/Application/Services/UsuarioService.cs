using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using RegistryLab.Mongo.Api.Application.Contracts.Requests;
using RegistryLab.Mongo.Api.Application.Contracts.Responses;
using RegistryLab.Mongo.Api.Domain.Contracts;
using RegistryLab.Mongo.Api.Domain.Entities;

namespace RegistryLab.Mongo.Api.Application.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioService(
        IUsuarioRepository repository,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<IReadOnlyCollection<UsuarioResponse>> ListarAsync()
        => (await _repository.GetAllAsync()).Select(ToResponse).ToArray();

    public async Task<UsuarioResponse?> ObterPorEmailAsync(string email)
    {
        var usuario = await _repository.GetByEmailAsync(email);
        return usuario is null ? null : ToResponse(usuario);
    }

    public async Task<ServiceResult<UsuarioResponse>> CriarAsync(CreateUsuarioRequest request)
    {
        if (await _repository.ExistsByEmailAsync(request.Email))
            return ServiceResult<UsuarioResponse>.Fail("Já existe um usuário cadastrado com este e-mail.");

        if (await _repository.ExistsByCodigoPessoaAsync(request.CodigoPessoa))
            return ServiceResult<UsuarioResponse>.Fail("Já existe um usuário cadastrado com este código de pessoa.");

        var usuario = new Usuario(
            request.Nome,
            request.Email,
            request.CodigoPessoa,
            request.Idade,
            request.Sexo);
        usuario.DefinirSenhaHash(_passwordHasher.HashPassword(usuario, request.Senha));

        try
        {
            await _repository.AddAsync(usuario);
            return ServiceResult<UsuarioResponse>.Ok(ToResponse(usuario));
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return ServiceResult<UsuarioResponse>.Fail("Já existe um usuário com e-mail ou código de pessoa cadastrado.");
        }
    }

    public async Task<ServiceResult> AtualizarAsync(string email, UpdateUsuarioRequest request)
    {
        var usuario = await _repository.GetByEmailAsync(email);
        if (usuario is null)
            return ServiceResult.Fail("Usuário não encontrado.");

        if (await _repository.ExistsByCodigoPessoaAsync(request.CodigoPessoa, email))
            return ServiceResult.Fail("Já existe um usuário cadastrado com este código de pessoa.");

        var senhaHash = _passwordHasher.HashPassword(usuario, request.Senha);
        usuario.Atualizar(
            request.Nome,
            senhaHash,
            request.CodigoPessoa,
            request.Idade,
            request.Sexo);

        try
        {
            await _repository.UpdateAsync(usuario);
            return ServiceResult.Ok();
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return ServiceResult.Fail("Já existe um usuário com e-mail ou código de pessoa cadastrado.");
        }
    }

    public async Task<ServiceResult<UsuarioResponse>> AtualizarParcialAsync(string email, PatchUsuarioRequest request)
    {
        var usuario = await _repository.GetByEmailAsync(email);
        if (usuario is null)
            return ServiceResult<UsuarioResponse>.Fail("Usuário não encontrado.");

        var novoCodigo = request.CodigoPessoa ?? usuario.CodigoPessoa;
        if (await _repository.ExistsByCodigoPessoaAsync(novoCodigo, email))
            return ServiceResult<UsuarioResponse>.Fail("Já existe um usuário cadastrado com este código de pessoa.");

        var senhaHash = request.Senha is null
            ? null
            : _passwordHasher.HashPassword(usuario, request.Senha);

        usuario.AtualizarParcial(
            request.Nome,
            senhaHash,
            request.CodigoPessoa,
            request.Idade,
            request.Sexo);

        try
        {
            await _repository.UpdateAsync(usuario);
            return ServiceResult<UsuarioResponse>.Ok(ToResponse(usuario));
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return ServiceResult<UsuarioResponse>.Fail("Já existe um usuário com e-mail ou código de pessoa cadastrado.");
        }
    }

    public Task<bool> RemoverAsync(string email)
        => _repository.DeleteAsync(email);

    private static UsuarioResponse ToResponse(Usuario usuario) => new(
        usuario.Email,
        usuario.Nome,
        usuario.CodigoPessoa,
        usuario.Idade,
        usuario.Sexo);
}
