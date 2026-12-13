# Segurança e limites

- A senha recebida é processada com `PasswordHasher<Usuario>` do ASP.NET Core; o documento Mongo guarda o resultado derivado no campo `senhaHash`.
- Controllers retornam `UsuarioResponse`; senha, hash e lembrete de senha não fazem parte do contrato HTTP.
- O antigo campo de lembrete foi removido. Dicas de recuperação expõem informação e não substituem um fluxo seguro de recuperação.
- Swagger fica restrito ao ambiente `Development`.
- O exemplo não autentica nem autoriza chamadas. O hash protege o dado persistido, mas não transforma o CRUD em um sistema de identidade.
- Use senhas e dados sintéticos que não sejam usados em outras contas.
- A configuração padrão aponta para um banco novo chamado `registrylab_mongo`. Ela não migra nem apaga bancos antigos. Documentos da versão anterior podem conter campos legados; não reutilize uma coleção antiga sem revisar seus dados e remover campos de senha em texto puro.
- Esta revisão retira do branch atual o relatório manual e os exemplos antigos, que continham dados pessoais. Ela não reescreve commits anteriores do repositório público; cópias antigas podem continuar no histórico. Se uma senha usada naquele material tiver sido reutilizada em algum serviço, troque-a nesse serviço. A remoção completa do histórico Git exigiria uma alteração separada e coordenada.
