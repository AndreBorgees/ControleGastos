# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

API REST de controle de gastos pessoais (.NET 10, ASP.NET Core + EF Core + SQLite). Código, nomes de tipos, métodos e mensagens de erro estão em **português** — mantenha esse padrão ao adicionar código.

## Comandos

```powershell
dotnet build ControleGasto.sln
dotnet run --project "src\services\ControleGasto.API"          # http://localhost:5108 (perfil http)
dotnet run --project "src\services\ControleGasto.API" --launch-profile https   # https://localhost:7247 + Swagger UI em /swagger
```

Migrations (EF Core). A ferramenta `dotnet-ef` **não está instalada** neste ambiente — instale antes (`dotnet tool install --global dotnet-ef`). O `DataContext` vive em `Infrastructure`, mas o host/connection string está na API, então os dois projetos precisam ser passados:

```powershell
dotnet ef migrations add <Nome> --project "src\services\ControleGasto.Infrastructure" --startup-project "src\services\ControleGasto.API"
dotnet ef database update --project "src\services\ControleGasto.Infrastructure" --startup-project "src\services\ControleGasto.API"
```

Não há projeto de testes no repositório.

## Configuração

- Connection string em `appsettings.json` aponta para um caminho absoluto local: `Data Source=C:\db\gastos\controlegastos.db`. O diretório `C:\db\gastos` precisa existir para a API subir.
- Swagger UI só é mapeado em `Development` (`OpenApiConfig`); o documento OpenAPI fica em `/openapi/v1.json`.

## Arquitetura

Solução em camadas com CQRS via MediatR. Duas pastas de topo sob `src/`:

- `building blocks/Core` — abstrações compartilhadas: `Entity`/`IAggrgateRoot` (note o typo no nome da interface — é assim no código), `IRepository<T>`/`IUnitOfWork`, `Message`/`Command`/`CommandHandler`, `IMediatorHandler`/`MediatorHandler`.
- `building blocks/WebAPI.Core` — `BaseController`, base de todos os controllers.
- `services/ControleGasto.Domain` — entidades (`Gasto`, `Categoria`, `Tag`), builders, enums e as *interfaces* de repositório (definidas junto da entidade, ex. `Entities/Gastos/IGastoRepository.cs`).
- `services/ControleGasto.Application` — commands + handlers + validations (write) e queries + DTOs (read).
- `services/ControleGasto.Infrastructure` — `DataContext`, mappings `IEntityTypeConfiguration`, implementações de repositório, migrations.
- `services/ControleGasto.API` — controllers e `Configuration/` (composition root).

Dependências: `API → Application + Infrastructure → Domain → Core`. Application **não** referencia Infrastructure.

### Fluxo de escrita (command)

1. Controller recebe o `Command` diretamente como `[FromBody]` (não há DTO de entrada) e chama `_mediator.SendCommand(command)`.
2. `MediatorHandler` delega ao MediatR; todo `Command` é `IRequest<ValidationResult>`, então **todo handler retorna `FluentValidation.Results.ValidationResult`** — nunca lance exceção para erro de negócio.
3. O handler chama `request.IsValid()` logo no início; a validação FluentValidation é uma classe aninhada dentro do próprio command, nomeada `{Ação}{Entidade}Validation` — sufixo `Validation`, sem o infixo `Command` (ex. `InserirGastoCommand.InserirGastoValidation`).
4. Erros de negócio vão por `AdicionarErro(...)` (herdado de `CommandHandler`); a persistência final é `await PersistirDados(_repo.UnitOfWork)`.
5. `CustomResponse(validationResult)` no `BaseController` converte: sem erros → `200 Ok`, com erros → `400` com `ValidationProblemDetails` sob a chave `"Messages"`.

### Fluxo de leitura (query)

Controller → `I{Entidade}Queries` → repositório (EF, sempre `AsNoTracking()`) → mapeamento manual para DTO. Não há AutoMapper; os mapeamentos são escritos à mão nas classes `*Queries`.

### Convenções ao adicionar uma feature

- Rotas são declaradas por atributo em cada action, versionadas no path: `[HttpGet("v1/gastos/{id}")]`. Não há `[Route]` na classe.
- Pastas de command seguem `Commands/{Entidade plural}/{Inserir|Atualizar|Excluir}/`, com `XCommand.cs` e `XCommandHandler.cs`.
- A validação de cada command é uma classe aninhada `public class {Ação}{Entidade}Validation : AbstractValidator<{Ação}{Entidade}Command>`, instanciada dentro de `IsValid()`. Use sempre o sufixo `Validation` (nunca `Validator`) e não repita `Command` no nome: `AtualizarTagValidation`, não `AtualizarTagCommandValidation` nem `AtualizarTagCommandValidator`.
- **Todo novo handler e query precisa ser registrado manualmente** em `API/Configuration/DependencyInjectionConfig.cs` — os `IRequestHandler<,>` são registrados um a um, apesar de o MediatR também escanear o assembly da API em `Program.cs`.
- `Program.cs` registra o MediatR apenas com `typeof(Program).Assembly`; os handlers vivem no assembly Application e só funcionam por causa do registro explícito acima.
- Entidades são construídas via builder fluente em português (`new GastoBuilder().ParaOUsuario(...).ComValor(...).Build()`), não por construtor. `Entity` gera `Id` no construtor, então em update use `.ComOId(request.Id)` para preservar o Id.
- Mapping EF por entidade em `Infrastructure/Data/Mappings/`, aplicado automaticamente por `ApplyConfigurationsFromAssembly`. Tabelas em minúsculo plural (`gastos`, `categorias`, `tags`).
- `modelBuilder.Ignore<ValidationResult>()` é necessário no `DataContext` porque `Command` expõe um `ValidationResult`.

### Pontos de atenção conhecidos

- Namespace inconsistente: `AtualizarGastoCommand` está em `ControleGasto.Application.Commands.Gasto.Atualizar` (singular) enquanto o handler está em `...Commands.Gastos.Atualizar` (plural). Ambos os `using` são necessários.
- `IGastoRepository.Deletear` tem typo no nome — é assim em todos os repositórios.
- Pastas vazias `Application/Commands/Receitas/` e `Application/Commands/Dashboards/` marcam features planejadas.
- `IdUsuario` existe nas entidades e commands, mas não há autenticação: o valor vem do corpo da requisição. `WebAPI.Core` já referencia `JwtBearer`, ainda não usado.
