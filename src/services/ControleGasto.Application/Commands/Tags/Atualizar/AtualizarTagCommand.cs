using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Tags.Atualizar
{
    public sealed class AtualizarTagCommand : Command
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        public override bool IsValid()
        {
            ValidationResult = new AtualizarTagCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }

        public class AtualizarTagCommandValidation : AbstractValidator<AtualizarTagCommand>
        {
            public AtualizarTagCommandValidation()
            {
                RuleFor(g => g.Id)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("O Id da tag é obrigatório.");
                RuleFor(c => c.Nome)
                    .NotEmpty().WithMessage("O nome da tag é obrigatório.")
                    .MaximumLength(100).WithMessage("O nome da tag deve ter no máximo 100 caracteres.");
            }
        }
    }
}
