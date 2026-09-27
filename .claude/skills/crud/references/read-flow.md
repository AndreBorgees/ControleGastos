# Fluxo de leitura

Siga o padrão:

`Controller → I{Entidade}Queries → Repository → EF Core → DTO`

## Queries

Criar uma interface:

```text
I{Entidade}Queries
```

e sua implementação seguindo as features existentes.

## Repository

Consultas devem utilizar:

```csharp
AsNoTracking()
```

quando não houver necessidade de alteração das entidades.

## DTO

O retorno deve utilizar DTOs específicos para leitura.

O mapeamento deve ser manual.

Não utilizar AutoMapper.

Exemplo conceitual:

```csharp
new CategoriaDto
{
    Id = categoria.Id,
    Nome = categoria.Nome
};
```

## Registro

Toda nova Query deve ser registrada manualmente em:

```text
API/Configuration/DependencyInjectionConfig.cs
```

O mesmo vale para novos handlers.
