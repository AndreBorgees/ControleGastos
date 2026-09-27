using ControleGasto.Domain.Enums;
using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Receitas.Atualizar
{
    public sealed class AtualizarReceitaCommand : Command
    {
        public Guid Id { get; set; }
        public Guid IdCategoria { get; set; }
        public Guid IdTag { get; set; }
        public Guid IdUsuario { get; set; }
        public DateOnly Data { get; set; }
        public decimal Valor { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public FormaRecebimento FormaRecebimento { get; set; }

        public override bool IsValid()
        {
            ValidationResult = new AtualizarReceitaValidation().Validate(this);
            return ValidationResult.IsValid;
        }

        public class AtualizarReceitaValidation : AbstractValidator<AtualizarReceitaCommand>
        {
            public AtualizarReceitaValidation()
            {
                RuleFor(r => r.Id)
                    .NotEqual(Guid.Empty)
                    .WithMessage("O Id é obrigatório.");
                RuleFor(r => r.IdCategoria)
                    .NotEqual(Guid.Empty)
                    .WithMessage("O Id da categoria é obrigatório.");
                RuleFor(r => r.Valor)
                    .GreaterThan(0)
                    .WithMessage("O valor da receita deve ser maior que zero.");
                RuleFor(r => r.Descricao)
                    .NotEmpty()
                    .WithMessage("A descrição da receita é obrigatória.")
                    .MaximumLength(250)
                    .WithMessage("A descrição da receita deve ter no máximo 250 caracteres.");
                RuleFor(r => r.Data)
                    .NotEqual(default(DateOnly))
                    .WithMessage("A data da receita é obrigatória.");
                RuleFor(r => r.FormaRecebimento)
                    .IsInEnum()
                    .WithMessage("A forma de recebimento é inválida.");
            }
        }
    }
}
