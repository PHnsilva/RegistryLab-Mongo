# Escopo e critérios de aceite

## Objetivo

Manter uma amostra pequena de API para demonstrar ASP.NET Core, organização por camadas e persistência documental em MongoDB. O foco é um CRUD acadêmico reproduzível localmente, sem infraestrutura de nuvem.

## Usuário e casos de uso

O usuário da amostra é uma pessoa desenvolvedora que executa a API localmente e usa Swagger ou um cliente HTTP para:

1. cadastrar um usuário;
2. listar e consultar cadastros;
3. substituir ou alterar parcialmente um cadastro;
4. remover um cadastro.

## Requisitos funcionais

- **RF-01:** oferecer `POST`, `GET` (lista e e-mail), `PUT`, `PATCH` e `DELETE` em `/api/usuarios`.
- **RF-02:** normalizar e-mail com espaços removidos e letras minúsculas; e-mail identifica o cadastro.
- **RF-03:** impedir duplicidade de e-mail e de código de pessoa com verificações da aplicação e índices únicos.
- **RF-04:** validar os campos do cadastro e devolver `400` quando a entrada não atender ao contrato.
- **RF-05:** persistir os cadastros na coleção definida por `MongoDbSettings`.
- **RF-06:** criar e atualizar o hash de senha no servidor; nunca retornar senha ou hash.
- **RF-07:** criar os índices únicos ao iniciar a API.
- **RF-08:** exibir Swagger somente em desenvolvimento.

## Requisitos não funcionais e limites

- **RNF-01:** executar localmente com .NET 10 LTS e uma instância MongoDB local, sem serviço pago.
- **RNF-02:** manter configuração sensível fora de arquivos versionados; usar as fontes de configuração do ASP.NET Core.
- **RNF-03:** compilar a solução em CI para pull requests e alterações na branch principal.
- **Limite:** não há autenticação, autorização, recuperação de conta, paginação ou hospedagem.
- **Limite:** os dados são fictícios; o projeto não deve receber dados pessoais reais.
- **Limite:** o projeto não instala nem inicializa um servidor MongoDB automaticamente.

## Critérios de aceite

- A solução restaura e compila com o SDK .NET 10.
- A aplicação local conecta ao banco e à coleção configurados e cria os índices únicos.
- A API oferece as seis operações descritas no README e responde `404` para cadastro inexistente.
- A resposta HTTP não contém os campos `senha`, `senhaHash` ou `lembreteSenha`.
- A tentativa de repetir e-mail ou código de pessoa é rejeitada.
- O workflow de CI compila a solução.
- O repositório apresenta documentação e PNG do diagrama de implantação, com fonte JSON correspondente.
