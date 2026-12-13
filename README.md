# RegistryLab-Mongo

API REST acadêmica para cadastro de usuários. O projeto demonstra ASP.NET Core, organização em camadas, MongoDB e o uso do driver oficial para persistência documental.

## O que este projeto demonstra

- operações CRUD com controllers e uma camada de serviço;
- separação entre contratos HTTP, entidade de domínio e repositório;
- persistência em coleção MongoDB com índices únicos para e-mail e código de pessoa;
- hash de senha com `PasswordHasher` do ASP.NET Core;
- DTOs de resposta que não expõem senha, hash ou lembrete de senha;
- configuração local por `appsettings.json` ou variáveis de ambiente;
- Swagger disponível no ambiente de desenvolvimento.

É uma amostra acadêmica local. **Não implementa login, autenticação, autorização ou proteção contra abuso e não está pronta para produção.** Use somente dados fictícios.

## Requisitos

- Git;
- .NET 10 SDK;
- MongoDB Server local acessível em `mongodb://localhost:27017`.

O .NET 10 é a linha LTS escolhida para manter o projeto em uma versão com suporte vigente. Consulte a [política de suporte do .NET](https://learn.microsoft.com/dotnet/core/releases-and-support).

## Executar

Na raiz do repositório:

```powershell
dotnet restore RegistryLab.Mongo.sln
dotnet run --project src/RegistryLab.Mongo.Api/RegistryLab.Mongo.Api.csproj
```

O banco padrão é `registrylab_mongo`, com a coleção `usuarios`. A aplicação cria os índices únicos ao iniciar. Não há seed automático.

Swagger: <http://localhost:5064/swagger>

O arquivo [`RegistryLab.Mongo.Api.http`](src/RegistryLab.Mongo.Api/RegistryLab.Mongo.Api.http) contém exemplos sintéticos de requisição. As configurações `MongoDbSettings__ConnectionString`, `MongoDbSettings__DatabaseName` e `MongoDbSettings__CollectionName` podem sobrescrever os valores de `appsettings.json`.

## Rotas

Base: `/api/usuarios`

| Método | Rota | Resultado |
| --- | --- | --- |
| `POST` | `/api/usuarios` | Cria um usuário; e-mail ou código repetido retorna `409`. |
| `GET` | `/api/usuarios` | Lista usuários sem campos de senha. |
| `GET` | `/api/usuarios/email/{email}` | Consulta pelo e-mail normalizado. |
| `PUT` | `/api/usuarios/email/{email}` | Substitui os dados editáveis. |
| `PATCH` | `/api/usuarios/email/{email}` | Altera somente os campos enviados. |
| `DELETE` | `/api/usuarios/email/{email}` | Remove o cadastro. |

A senha só é aceita na entrada para gerar o hash. O modelo de resposta contém e-mail, nome, código de pessoa, idade e sexo.

## Estrutura

```text
src/RegistryLab.Mongo.Api/   API, camadas da aplicação, domínio e MongoDB
docs/                        escopo, arquitetura, segurança e diagrama
.github/workflows/           build no GitHub Actions
RegistryLab.Mongo.sln        solução .NET
```

Detalhes: [escopo e aceite](docs/escopo.md), [arquitetura](docs/arquitetura.md), [segurança e limites](docs/seguranca.md) e [diagrama de implantação](docs/diagrams/implantacao.png).

## Compilar

```powershell
dotnet build RegistryLab.Mongo.sln --configuration Release
```

O workflow do GitHub compila a solução em pull requests e em alterações na branch principal. As evidências em PDF da versão anterior foram retiradas porque continham dados pessoais; esta revisão não as trata como evidência atual.

## Licença

MIT. Consulte [LICENSE](LICENSE).
