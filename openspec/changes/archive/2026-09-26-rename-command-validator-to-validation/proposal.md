# Proposal

## Why

As nove classes de validação FluentValidation aninhadas nos Commands seguem três convenções de nome diferentes (`...Validation`, `...Validator`, `...CommandValidation`, `...CommandValidator`), o que contraria o padrão único documentado no `CLAUDE.md` (`InserirGastoCommand.InserirGastoValidation`). Padronizar agora é barato — o CRUD de Tag acabou de ser concluído e as features planejadas (`Commands/Receitas/`, `Commands/Dashboards/`) ainda não existem, então o custo de corrigir cresce a cada novo command adicionado sobre a inconsistência.

## What Changes

- Adotar `{Ação}{Entidade}Validation` como o nome canônico das classes de validação aninhadas nos Commands — sufixo `Validation`, sem o infixo redundante `Command`.
- Renomear as 4 classes fora do padrão (declaração, construtor e a instanciação dentro de `IsValid()` de cada Command):
  - `DeletarCategoriaCommand.DeletarCategoriaValidator` → `DeletarCategoriaValidation`
  - `InserirCategoriaCommand.InserirCategoriaCommandValidator` → `InserirCategoriaValidation`
  - `AtualizarCategoriaCommand.AtualizarCategoriaCommandValidator` → `AtualizarCategoriaValidation`
  - `AtualizarTagCommand.AtualizarTagCommandValidation` → `AtualizarTagValidation`
- Manter intactas as 5 classes que já seguem o padrão: `InserirGastoValidation`, `AtualizarGastoValidation`, `DeletarGastoValidation`, `InserirTagValidation`, `DeletarTagValidation`.
- Tornar a regra de nomenclatura explícita no `CLAUDE.md`, que hoje só a exibe como exemplo de uma linha.

Não é breaking change: as classes são `public` mas aninhadas em Commands da Application, instanciadas exclusivamente pelo `IsValid()` do próprio Command, e não há consumidores externos nem projeto de testes no repositório.

## Capabilities

### New Capabilities

Nenhuma.

### Modified Capabilities

Nenhuma. Refatoração pura de nomenclatura interna: as regras `RuleFor`, as mensagens de erro em português e o contrato HTTP (`ValidationProblemDetails` sob a chave `"Messages"`) permanecem idênticos. A change declara `skip_specs: true` no seu `.openspec.yaml`.

## Impact

Código afetado — 4 arquivos, todos em `src/services/ControleGasto.Application/Commands/`:

- `Categorias/Excluir/DeletarCategoriaCommand.cs`
- `Categorias/Inserir/InserirCategoriaCommand.cs`
- `Categorias/Atualizar/AtualizarCategoriaCommand.cs`
- `Tags/Atualizar/AtualizarTagCommand.cs`

Documentação afetada:

- `CLAUDE.md` — seção "Fluxo de escrita (command)" / "Convenções ao adicionar uma feature".

Fora de escopo:

- Nomes de arquivo e de pasta permanecem inalterados (as classes são aninhadas, não têm arquivo próprio).
- `DependencyInjectionConfig.cs` não referencia classes de validação, apenas `IRequestHandler<,>` — nenhuma alteração necessária.
- Outros typos conhecidos do repositório (`IAggrgateRoot`, `Deletear`, o namespace singular `Commands.Gasto.Atualizar`) não fazem parte desta change.

Risco: baixo. Sem mudança de comportamento em runtime; a verificação é `dotnet build ControleGasto.sln` compilando sem erros.
