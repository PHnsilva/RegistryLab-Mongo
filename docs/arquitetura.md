# Arquitetura

## Visão geral

```text
Cliente local (Swagger/HTTP) -> Controller -> Serviço -> Repositório -> MongoDB
```

O diagrama [implantacao.png](diagrams/implantacao.png) mostra a API e o MongoDB no ambiente local. A fonte editável é [implantacao.json](diagrams/implantacao.json).

## Organização do código

- `Controllers/UsuariosController.cs`: rotas HTTP e conversão de resultados em respostas.
- `Application/Services/UsuarioService.cs`: regras de cadastro, hash de senha e coordenação das operações.
- `Application/Contracts/Requests/`: contratos de entrada para criar, substituir e atualizar parcialmente.
- `Application/Contracts/Responses/`: resultado interno de serviço e `UsuarioResponse`, sem campos secretos.
- `Domain/Entities/Usuario.cs`: dados do cadastro e hash armazenados pelo MongoDB.
- `Domain/Contracts/IUsuarioRepository.cs`: contrato de persistência usado pelo serviço.
- `Infrastructure/Repositories/MongoUsuarioRepository.cs`: consultas e gravações na coleção.
- `Infrastructure/Persistence/`: configurações e criação dos índices únicos.

## Persistência e fluxo

O e-mail é normalizado antes da leitura e gravação. A aplicação verifica duplicidade de e-mail e código de pessoa; o MongoDB também impõe índices únicos para esses valores. O `MongoClient`, o banco e a coleção são registrados uma vez na injeção de dependência e compartilhados pelos componentes de persistência.

O serviço transforma a senha em hash antes de gravar a entidade. Controllers recebem DTOs e devolvem `UsuarioResponse`; a entidade Mongo não é serializada diretamente como resposta HTTP.

## Decisões

- O driver MongoDB mantém o armazenamento documental como assunto central do exercício.
- A organização existente por camadas foi preservada; o projeto continua em um único assembly para evitar estrutura sem necessidade.
- A conexão padrão aponta para MongoDB local. O nome padrão do banco foi isolado como `registrylab_mongo`.
- A aplicação cria índices na inicialização; uma base antiga que já tenha valores duplicados precisa ser corrigida antes de iniciar com esses índices.
- Swagger fica limitado a desenvolvimento. A amostra não implementa identidade nem autenticação.
