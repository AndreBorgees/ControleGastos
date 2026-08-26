using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Gastos.Excluir
{
    public sealed class DeletarGastoCommand : Command
    {
        public Guid IdGasto { get; set; }

        public override bool IsValid()
        {
            ValidationResult = new DeletarGastoValidation().Validate(this);
            return ValidationResult.IsValid;
        }

        public class DeletarGastoValidation : AbstractValidator<DeletarGastoCommand>
        {
            public DeletarGastoValidation()
            {
                RuleFor(g => g.IdGasto)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("O Id do gasto é obrigatório.");
            }
        }
    }
}
