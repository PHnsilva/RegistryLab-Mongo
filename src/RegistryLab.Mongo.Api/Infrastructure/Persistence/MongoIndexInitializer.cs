using MongoDB.Driver;
using RegistryLab.Mongo.Api.Domain.Entities;

namespace RegistryLab.Mongo.Api.Infrastructure.Persistence;

public class MongoIndexInitializer
{
    private readonly IMongoCollection<Usuario> _collection;

    public MongoIndexInitializer(IMongoCollection<Usuario> collection)
    {
        _collection = collection;
    }

    public async Task CreateIndexesAsync()
    {
        var emailIndex = new CreateIndexModel<Usuario>(
            Builders<Usuario>.IndexKeys.Ascending(x => x.Email),
            new CreateIndexOptions { Unique = true });

        var codigoPessoaIndex = new CreateIndexModel<Usuario>(
            Builders<Usuario>.IndexKeys.Ascending(x => x.CodigoPessoa),
            new CreateIndexOptions { Unique = true });

        await _collection.Indexes.CreateManyAsync(new[] { emailIndex, codigoPessoaIndex });
    }
}
