using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Categorias.Excluir
{
    public sealed class DeletarCategoriaCommand : Command
    {
        public Guid IdCategoria { get; set; }

        public override bool IsValid()
        {
            ValidationResult = new DeletarCategoriaValidator().Validate(this);
            return ValidationResult.IsValid;
        }

        public class DeletarCategoriaValidator : AbstractValidator<DeletarCategoriaCommand>
        {
            public DeletarCategoriaValidator()
            {
                RuleFor(c => c.IdCategoria)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("O id da categoria é obrigatório.");
            }
        }
    }
}
