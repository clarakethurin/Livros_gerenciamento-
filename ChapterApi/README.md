# Chapter API

API REST para gerenciamento de livros do aplicativo **Chapter** (ASP.NET Core, C#, SQL Server, EF Core, JWT, Swagger).

## Arquitetura em camadas

| Camada | Pasta | Responsabilidade |
|---|---|---|
| Apresentação | `Controllers/` | Rotas HTTP, códigos de status |
| Negócio | `Services/` | Regras, exceções de negócio, JWT, hash de senha |
| Acesso a dados | `Repositories/`, `Data/` | EF Core / SQL Server |
| Domínio | `Models/`, `Dtos/` | Entidades e contratos de entrada/saída |
| Transversal | `Middleware/`, `Exceptions/` | Tratamento global de erros |

## Pré-requisitos
- .NET SDK 10 (ou ajuste `TargetFramework` no `.csproj`), SQL Server, SSMS/Azure Data Studio, Insomnia/Postman.

## Como executar

```bash
# 1) Pacotes
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Swashbuckle.AspNetCore --version 9.0.6

# 2) Banco: execute database/db_chapter_exemplo.sql (ou o db.sql da atividade) no SQL Server
#    e ajuste ConnectionStrings:ChapterDb em appsettings.json se necessário.

# 3) Segredos (NÃO ficam no repositório)
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "troque-por-uma-chave-aleatoria-com-32+-caracteres"
dotnet user-secrets set "Seed:AdminSenha" "UmaSenhaForte123"
# opcional: dotnet user-secrets set "Seed:AdminEmail" "admin@chapter.com"

# 4) Rodar
dotnet run
```
Abra `/swagger` na URL exibida no terminal.

## Endpoints

| Método | Rota | Acesso | Sucesso | Erros |
|---|---|---|---|---|
| POST | `/api/auth/registrar` | Público | 201 | 400, 409 |
| POST | `/api/auth/login` | Público | 200 (token) | 400, 401 |
| GET | `/api/livros` | Público | 200 | – |
| GET | `/api/livros/{id}` | Público | 200 | 404 |
| POST | `/api/livros` | Autenticado | 201 | 400, 401 |
| PUT | `/api/livros/{id}` | Autenticado | 204 | 400, 401, 404 |
| DELETE | `/api/livros/{id}` | **Admin** | 204 | 401, 403, 404 |

Erros retornam `ProblemDetails` (JSON). Erros inesperados retornam 500 sem expor detalhes internos.

## Autenticação
1. `POST /api/auth/login` com `{ "email": "...", "senha": "..." }`.
2. No Swagger, clique em **Authorize** e cole o token.
3. Usuários criados em `/registrar` têm perfil **Leitor** (não podem excluir). O **Admin** é criado pelo seed.

## Segurança
- Senhas com PBKDF2-SHA256 + salt (nunca em texto puro).
- Chave JWT fora do repositório (user-secrets / variável de ambiente `Jwt__Key`).
- Mensagem de login genérica (não revela se o e-mail existe).
