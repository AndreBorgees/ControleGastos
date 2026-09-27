using ControleGasto.Domain.Enums;
using Core.Messages;
using FluentValidation;
using FluentValidation.Results;

namespace ControleGasto.Application.Commands.Gastos.Atualizar
{
    public class AtualizarGastoCommand : Command
    {
        public Guid Id { get; set; }
        public Guid IdCategoria { get; set; }
        public Guid IdTag { get; set; }
        public Guid IdUsuario { get; set; }
        public DateOnly Data { get; set; }
        public decimal Valor { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public FormaPagamento FormaPagamento { get; set; }

        public override bool IsValid()
        {
            ValidationResult = new AtualizarGastoValidation().Validate(this);
            return ValidationResult.IsValid;
        }

        public class AtualizarGastoValidation : AbstractValidator<AtualizarGastoCommand>
        {
            public AtualizarGastoValidation()
            {
                RuleFor(g => g.Id)
                    .NotEqual(Guid.Empty)
                    .WithMessage("O Id é obrigatório.");
                RuleFor(g => g.IdCategoria)
                     .NotEqual(Guid.Empty)
                     .WithMessage("O Id da categoria é obrigatório.");
                RuleFor(g => g.Valor)
                    .GreaterThan(0)
                    .WithMessage("O valor do gasto deve ser maior que zero.");
                RuleFor(g => g.Descricao)
                    .NotEmpty()
                    .WithMessage("A descrição do gasto é obrigatória.")
                    .MaximumLength(250)
                    .WithMessage("A descrição do gasto deve ter no máximo 250 caracteres.");
                RuleFor(g => g.Data)
                    .NotEqual(default(DateOnly))
                    .WithMessage("A data do gasto é obrigatória.");
                RuleFor(g => g.FormaPagamento)
                    .IsInEnum()
                    .WithMessage("A forma de pagamento é inválida.");
            }
        }
    }
}
