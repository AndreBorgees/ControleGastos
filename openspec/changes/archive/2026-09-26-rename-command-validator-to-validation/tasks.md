# Tasks

Cada renomeação toca três pontos no mesmo arquivo: a instanciação dentro de `IsValid()`, a declaração da classe aninhada e o construtor dela. Não há projeto de testes no repositório, então a verificação de cada tarefa é a compilação mais uma busca que confirma a ausência do nome antigo.

## 1. Commands de Categoria

- [x] 1.1 Em `src/services/ControleGasto.Application/Commands/Categorias/Excluir/DeletarCategoriaCommand.cs`, renomear `DeletarCategoriaValidator` → `DeletarCategoriaValidation` nos três pontos (linhas 12, 16 e 18); verificar com `dotnet build ControleGasto.sln` sem erros e `rg "DeletarCategoriaValidator" src` sem resultados.
- [x] 1.2 Em `src/services/ControleGasto.Application/Commands/Categorias/Inserir/InserirCategoriaCommand.cs`, renomear `InserirCategoriaCommandValidator` → `InserirCategoriaValidation` nos três pontos (linhas 13, 17 e 19); verificar com `dotnet build ControleGasto.sln` sem erros e `rg "InserirCategoriaCommandValidator" src` sem resultados.
- [x] 1.3 Em `src/services/ControleGasto.Application/Commands/Categorias/Atualizar/AtualizarCategoriaCommand.cs`, renomear `AtualizarCategoriaCommandValidator` → `AtualizarCategoriaValidation` nos três pontos (linhas 14, 18 e 20); verificar com `dotnet build ControleGasto.sln` sem erros e `rg "AtualizarCategoriaCommandValidator" src` sem resultados.
- [x] 1.4 Confirmar que as regras `RuleFor`, as mensagens de erro em português e o regex hexadecimal de `Cor` ficaram byte a byte idênticos — revisar `git diff` dos três arquivos e verificar que só linhas de nome de classe mudaram.

## 2. Command de Tag

- [x] 2.1 Em `src/services/ControleGasto.Application/Commands/Tags/Atualizar/AtualizarTagCommand.cs`, renomear `AtualizarTagCommandValidation` → `AtualizarTagValidation` nos três pontos (linhas 13, 17 e 19); verificar com `dotnet build ControleGasto.sln` sem erros e `rg "AtualizarTagCommandValidation" src` sem resultados.
- [x] 2.2 Confirmar via `git diff` que as `RuleFor` de `Id` e `Nome` (incluindo o `MaximumLength(100)`) ficaram inalteradas.

## 3. Documentação da convenção

- [x] 3.1 No `CLAUDE.md`, tornar a regra explícita na seção "Fluxo de escrita (command)" (item 3) e/ou em "Convenções ao adicionar uma feature": a classe de validação aninhada chama-se `{Ação}{Entidade}Validation`, sem o infixo `Command`. Verificar relendo o arquivo e confirmando que o exemplo `InserirGastoCommand.InserirGastoValidation` continua coerente com o texto novo.

## 4. Verificação final

- [x] 4.1 Rodar `rg "Validator\b" "src/services/ControleGasto.Application"` e confirmar que os únicos resultados restantes são `AbstractValidator<T>` do FluentValidation — nenhuma classe do projeto termina em `Validator`.
- [x] 4.2 Rodar `rg "class \w+Validation" "src/services/ControleGasto.Application"` e confirmar exatamente 9 resultados, todos no formato `{Inserir|Atualizar|Deletar}{Gasto|Categoria|Tag}Validation`.
- [x] 4.3 Rodar `dotnet build ControleGasto.sln` uma última vez e confirmar build limpo, sem novos warnings.
- [x] 4.4 Subir a API (`dotnet run --project "src\services\ControleGasto.API"`, com `C:\db\gastos` existente) e enviar um `POST v1/categorias` com corpo inválido (nome vazio), confirmando que a resposta continua `400` com as mensagens sob a chave `"Messages"` do `ValidationProblemDetails`.
