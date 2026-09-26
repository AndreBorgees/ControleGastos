using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Categorias.Excluir
{
    public sealed class DeletarCategoriaCommand : Command
    {
        public Guid IdCategoria { get; set; }

        public override bool IsValid()
        {
            ValidationResult = new DeletarCategoriaValidation().Validate(this);
            return ValidationResult.IsValid;
        }

        public class DeletarCategoriaValidation : AbstractValidator<DeletarCategoriaCommand>
        {
            public DeletarCategoriaValidation()
            {
                RuleFor(c => c.IdCategoria)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("O id da categoria é obrigatório.");
            }
        }
    }
}
