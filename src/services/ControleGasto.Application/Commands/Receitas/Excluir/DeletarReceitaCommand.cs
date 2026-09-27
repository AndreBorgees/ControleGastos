using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Receitas.Excluir
{
    public sealed class DeletarReceitaCommand : Command
    {
        public Guid IdReceita { get; set; }

        public override bool IsValid()
        {
            ValidationResult = new DeletarReceitaValidation().Validate(this);
            return ValidationResult.IsValid;
        }

        public class DeletarReceitaValidation : AbstractValidator<DeletarReceitaCommand>
        {
            public DeletarReceitaValidation()
            {
                RuleFor(r => r.IdReceita)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("O Id da receita é obrigatório.");
            }
        }
    }
}
