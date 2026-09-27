# Fluxo de escrita

Siga o padrão existente:

`Controller → Command → Mediator → CommandHandler → Repository → UnitOfWork`

## Commands

Estrutura:

`Commands/{EntidadePlural}/{Inserir|Atualizar|Excluir}/`

Cada operação deve possuir:

- `{Ação}{Entidade}Command.cs`
- `{Ação}{Entidade}CommandHandler.cs`

Exemplo:

```text
Commands/
└── Categorias/
    └── Inserir/
        ├── InserirCategoriaCommand.cs
        └── InserirCategoriaCommandHandler.cs
```

## Validation

A validação fica dentro do próprio Command.

Padrão:

`{Ação}{Entidade}Validation`

Exemplo:

`InserirCategoriaValidation`

Não utilizar:

`InserirCategoriaValidator`

Não utilizar:

`InserirCategoriaCommandValidation`

Exemplo:

```csharp
public class InserirCategoriaValidation
    : AbstractValidator<InserirCategoriaCommand>
{
}
```

O `IsValid()` deve instanciar essa Validation.

## Handler

O handler deve:

1. Executar `request.IsValid()`.
2. Retornar os erros caso a validação falhe.
3. Aplicar regras de negócio.
4. Criar ou alterar a entidade.
5. Utilizar o repositório.
6. Finalizar com `PersistirDados(_repository.UnitOfWork)`.

Erros de negócio devem utilizar:

```csharp
AdicionarErro(...)
```

Não lançar exceções para validações de negócio.

## Entidades

Utilizar Builder.

Exemplo conceitual:

```csharp
new CategoriaBuilder()
    .ComNome(...)
    .Build();
```

Em atualização, preservar o Id usando o método equivalente a:

```csharp
.ComOId(request.Id)
```

## Repository

A interface fica no Domain junto da entidade.

Exemplo:

```text
Domain/
└── Entities/
    └── Categorias/
        └── ICategoriaRepository.cs
```

A implementação fica na Infrastructure.

## EF Core

Mappings ficam em:

```text
Infrastructure/Data/Mappings/
```

Utilizar `IEntityTypeConfiguration<T>`.

Tabelas seguem o padrão:

```text
gastos
categorias
tags
```

Minúsculo e plural.

Relacionamentos, PKs e FKs devem ser definidos conforme a entidade e a regra de negócio.

Não inventar `cascade delete` automaticamente. Somente utilizar quando a regra de negócio exigir.
