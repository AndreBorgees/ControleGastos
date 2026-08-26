using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Tags.Excluir
{
    public sealed class DeletarTagCommand : Command
    {
        public Guid IdTag { get; set; }

        public override bool IsValid()
        {
            ValidationResult = new DeletarTagValidation().Validate(this);
            return ValidationResult.IsValid;
        }

        public class DeletarTagValidation : AbstractValidator<DeletarTagCommand>
        {
            public DeletarTagValidation()
            {
                RuleFor(t => t.IdTag)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("O Id da tag é obrigatório.");
            }
        }
    }
}
