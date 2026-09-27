---
name: crud
description: Cria ou altera CRUDs seguindo a arquitetura e as convenções do projeto ControleGasto.
user-invocable: true
---

# CRUD

Crie ou altere um CRUD com base em:

$ARGUMENTS

Antes de implementar:

1. Leia e siga integralmente o `CLAUDE.md`.
2. Analise entidades e features semelhantes já existentes no projeto.
3. Não invente novos padrões quando já existir uma implementação equivalente.
4. Preserve a arquitetura atual baseada em DDD, CQRS, MediatR, EF Core e SQLite.

## Estrutura esperada

Quando aplicável, o CRUD deve considerar:

- Entidade de domínio.
- Builder da entidade.
- Interface de repositório no Domain.
- Implementação do repositório na Infrastructure.
- Mapping do EF Core.
- Commands de inserção, atualização e exclusão.
- Handlers dos Commands.
- Validations.
- Queries.
- DTOs.
- Controller.
- Registro manual de handlers e queries em `DependencyInjectionConfig.cs`.
- Migration, quando houver alteração no modelo de dados.

## Regras

- Código, classes, métodos e mensagens em português.
- Entidades devem ser construídas através de Builder.
- Não utilizar construtor diretamente quando o padrão existente utilizar Builder.
- Todo Command deve validar através de `IsValid()`.
- Validações devem usar o sufixo `Validation`.
- Erros de negócio devem utilizar `AdicionarErro(...)`.
- Handlers devem retornar `ValidationResult`.
- Persistência deve utilizar `PersistirDados(...)`.
- Queries devem utilizar `AsNoTracking()`.
- DTOs devem ser mapeados manualmente.
- Não utilizar AutoMapper.
- Rotas devem seguir o padrão versionado existente.
- Novos handlers e queries devem ser registrados manualmente.
- Tabelas devem seguir o padrão de nomes já existente no projeto.

Para detalhes do fluxo de escrita, consulte:

`references/write-flow.md`

Para detalhes do fluxo de leitura, consulte:

`references/read-flow.md`

## Antes de finalizar

- Execute `dotnet build ControleGasto.sln`.
- Verifique erros de compilação.
- Não crie testes, pois atualmente não existe projeto de testes no repositório.
- Informe os arquivos criados ou alterados.
- Informe se uma migration é necessária.
