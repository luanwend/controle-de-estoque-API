# LuanCase API

API para controle de estoque, usuários e comunicação em tempo real. O sistema permite cadastrar produtos, registrar entradas e saídas, acompanhar indicadores, exportar relatórios em Excel e notificar usuários administrativos sobre alterações no estoque.

## Funcionalidades

- Cadastro, edição, consulta e exclusão de produtos.
- Controle de entradas e saídas com atualização automática do estoque.
- Consulta paginada e filtrada de produtos e movimentações.
- Indicadores mensais de vendas e ganhos.
- Exportação de relatórios e gráficos em arquivos Excel.
- Cadastro e autenticação de usuários com ASP.NET Core Identity e JWT.
- Gerenciamento de permissões de usuário.
- Recuperação de senha por e-mail e upload de avatar.
- Notificações administrativas e push notifications via Firebase Cloud Messaging.
- Chat com mensagens de texto, arquivos e áudio.
- Atualizações em tempo real por WebSocket.

## Tecnologias

- .NET 6 e ASP.NET Core Web API
- Entity Framework Core 6
- MySQL com Pomelo Entity Framework Core
- ASP.NET Core Identity
- JSON Web Token (JWT)
- Swagger / OpenAPI
- WebSocket
- NPOI para geração de arquivos Excel
- MailKit e MimeKit para envio de e-mails
- Firebase Cloud Messaging para push notifications

## Arquitetura

A solução está dividida em quatro projetos:

| Projeto | Responsabilidade |
| --- | --- |
| `LuanCase_back` | Aplicação web, controllers, configuração da API, Swagger, arquivos estáticos e endpoint WebSocket. |
| `Application` | Casos de uso, serviços, modelos de entrada e saída e gerenciamento das conexões WebSocket. |
| `LuanCaseApi.Domain` | Entidades e enums do domínio. |
| `LuanCaseApi.Persistence` | Contexto do Entity Framework Core e migrations do banco de dados. |

O fluxo principal de dependências é:

```text
LuanCase_back -> Application -> Persistence -> Domain
       |              |              |
       +--------------+--------------+
```

## Pré-requisitos

- [.NET SDK 6](https://dotnet.microsoft.com/download/dotnet/6.0)
- MySQL acessível pela aplicação
- `dotnet-ef` 6.x para aplicar ou criar migrations

Caso o `dotnet-ef` ainda não esteja instalado:

```powershell
dotnet tool install --global dotnet-ef --version 6.*
```

## Configuração

A aplicação espera uma conexão chamada `localMySqlConnection` e a seção `TokenAuthentication`. Para desenvolvimento, prefira variáveis de ambiente ou o Secret Manager do .NET em vez de gravar credenciais no repositório.

### PowerShell

```powershell
$env:ConnectionStrings__localMySqlConnection = "Server=localhost;Port=3306;Database=LuanCase;Uid=SEU_USUARIO;Pwd=SUA_SENHA;SslMode=Preferred;"
$env:TokenAuthentication__SecretKey = "SUA_CHAVE_JWT_LONGA_E_ALEATORIA"
$env:TokenAuthentication__Issuer = "https://localhost:7069/"
$env:TokenAuthentication__Audience = "SEU_CLIENTE"
```

### Bash

```bash
export ConnectionStrings__localMySqlConnection="Server=localhost;Port=3306;Database=LuanCase;Uid=SEU_USUARIO;Pwd=SUA_SENHA;SslMode=Preferred;"
export TokenAuthentication__SecretKey="SUA_CHAVE_JWT_LONGA_E_ALEATORIA"
export TokenAuthentication__Issuer="https://localhost:7069/"
export TokenAuthentication__Audience="SEU_CLIENTE"
```

As variáveis precisam permanecer definidas no terminal utilizado para executar os comandos seguintes.

## Banco de dados

Com o MySQL em execução e a string de conexão configurada, aplique as migrations existentes a partir da raiz do repositório:

```powershell
dotnet ef database update --project .\LuanCaseApi.Persistence\LuanCaseApi.Persistence.csproj --startup-project .\LuanCase_back\LuanCaseApi.csproj
```

Não há carga inicial de dados (seed) configurada. Usuários e dados de domínio devem ser criados pela API.

## Executando o projeto

Na raiz do repositório:

```powershell
dotnet restore .\LuanCase_back.sln
dotnet build .\LuanCase_back.sln
dotnet run --project .\LuanCase_back\LuanCaseApi.csproj --launch-profile https
```

O perfil HTTPS está configurado nos seguintes endereços:

- API: `https://localhost:7069`
- Swagger: `https://localhost:7069/swagger`
- HTTP: `http://localhost:5172` (pode ser redirecionado para HTTPS)

Ao executar pelo IIS Express, a porta HTTPS configurada é `44313`.

## Endpoints

Os controllers usam o próprio nome como rota base. A documentação interativa e os contratos completos ficam disponíveis no Swagger.

### Usuários — `/User`

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/User/get` | Lista usuários, podendo excluir um ID do resultado. |
| `POST` | `/User/post` | Cadastra um usuário. |
| `POST` | `/User/login` | Autentica o usuário e retorna um JWT. |
| `PUT` | `/User/edit-password` | Altera a senha usando a senha atual. |
| `GET` | `/User/send-email` | Envia o e-mail de recuperação de senha. |
| `PUT` | `/User/edit-email-password` | Define a nova senha do fluxo de recuperação. |
| `POST` | `/User/update-avatar` | Envia um avatar via `multipart/form-data`. |
| `GET` | `/User/getbyid` | Consulta um usuário pelo ID. |
| `GET` | `/User/get-user-by-name` | Pesquisa usuários pelo nome. |
| `PUT` | `/User/edit-permission` | Atualiza a permissão de um usuário. |

### Produtos — `/Product`

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/Product/get` | Lista todos os produtos. |
| `POST` | `/Product/post` | Cadastra um produto. |
| `PUT` | `/Product/edit` | Atualiza um produto. |
| `DELETE` | `/Product/delete` | Exclui um produto. |
| `GET` | `/Product/getbyid` | Consulta um produto pelo ID. |
| `GET` | `/Product/getbyname` | Consulta um produto pelo nome. |
| `GET` | `/Product/getproducts` | Lista produtos com paginação e pesquisa. |

### Movimentações — `/Movement`

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/Movement/get` | Lista todas as movimentações. |
| `POST` | `/Movement/post` | Registra uma entrada ou saída. |
| `DELETE` | `/Movement/delete` | Exclui uma movimentação. |
| `GET` | `/Movement/getbyid` | Consulta uma movimentação pelo ID. |
| `GET` | `/Movement/getmovements` | Lista movimentações com paginação e filtros. |
| `PUT` | `/Movement/edit` | Atualiza uma movimentação. |
| `GET` | `/Movement/search` | Pesquisa movimentações pelo produto. |
| `GET` | `/Movement/getbymovement` | Filtra pelo tipo de movimentação. |
| `GET` | `/Movement/get-graphs-by-date` | Obtém dados mensais para gráficos. |
| `GET` | `/Movement/get-graphs-earnings` | Obtém os ganhos do mês. |
| `GET` | `/Movement/get-excel-file` | Gera um relatório Excel. |
| `GET` | `/Movement/get-bar-chart-excel` | Gera a planilha de dados do gráfico. |

### Chat — `/Chat`

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/Chat/get-messages` | Lista as mensagens entre dois usuários. |
| `GET` | `/Chat/get-chats` | Lista as conversas de um usuário. |
| `POST` | `/Chat/create-message` | Cria uma mensagem de texto, arquivo ou áudio. |
| `PUT` | `/Chat/set-visualized` | Marca mensagens como visualizadas. |

### Notificações — `/Notification`

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/Notification/get` | Lista notificações paginadas de um usuário. |
| `GET` | `/Notification/get-by-id` | Lista notificações ainda não visualizadas. |
| `PUT` | `/Notification/set-visualized` | Marca uma notificação como visualizada. |
| `PUT` | `/Notification/set-all-visualized` | Marca todas as notificações do usuário como visualizadas. |

### Push notifications — `/PushNotification`

| Método | Rota | Descrição |
| --- | --- | --- |
| `POST` | `/PushNotification/create-push-notification` | Associa um token de dispositivo a um usuário. |

## WebSocket

O endpoint WebSocket é `/ws` e identifica cada conexão pelo parâmetro `userId`:

```text
wss://localhost:7069/ws?userId=ID_DO_USUARIO
```

Para entrar em um grupo de conversa, informe também `chatId`:

```text
wss://localhost:7069/ws?userId=ID_DO_USUARIO&chatId=ID_DO_CHAT
```

Mensagens diretas recebidas pelo socket devem seguir este formato:

```json
{
  "receiveId": "ID_DA_CONEXAO_DESTINO",
  "message": "Conteúdo da mensagem"
}
```

O WebSocket também é utilizado internamente para avisar grupos sobre novas mensagens e notificações administrativas.

## Autenticação e respostas

O endpoint `/User/login` emite um token JWT com validade de sete dias. Embora a autenticação JWT esteja registrada na aplicação, os atributos `[Authorize]` dos controllers estão comentados no código atual. Portanto, as rotas não devem ser consideradas protegidas até que a autorização seja habilitada e validada.

Os services retornam um modelo interno com status, mensagem e conteúdo. Os controllers convertem esse modelo para respostas HTTP como `200`, `400`, `401`, `403`, `404`, `409`, `422` ou `500`.

## Segurança e limitações conhecidas

> **Atenção:** há credenciais e chaves sensíveis versionadas ou declaradas diretamente no código atual. Elas não são reproduzidas neste documento.

Antes de utilizar a aplicação fora de um ambiente isolado:

- Revogue e rotacione as credenciais de banco, a chave JWT, as credenciais SMTP e a chave do Firebase existentes.
- Remova os segredos do histórico do repositório quando necessário.
- Externalize todos os valores sensíveis para variáveis de ambiente, Secret Manager ou um cofre de segredos.
- Parametrize as URLs do frontend e dos arquivos enviados, atualmente vinculadas a endereços locais.
- Parametrize SMTP e Firebase; essas integrações ainda usam valores declarados no código.
- Habilite e teste a autorização dos endpoints.
- Restrinja a política CORS, que atualmente aceita qualquer origem, método e cabeçalho.
- Evite retornar exceções internas diretamente ao cliente em produção.

Outras limitações atuais:

- Não há projeto de testes automatizados na solução.
- Não há configuração de container ou processo de deploy documentado.
- Arquivos de chat e avatares são armazenados no sistema de arquivos local em `wwwroot`.
- Algumas URLs geradas para avatar, arquivos, áudio, frontend e e-mail de recuperação estão fixas para o ambiente local.
- O envio de e-mail e de push notification depende de serviços externos e não funciona apenas com a configuração de banco e JWT.

