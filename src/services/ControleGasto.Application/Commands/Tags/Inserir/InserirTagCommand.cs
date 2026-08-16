using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Tags.Inserir
{
    public sealed class InserirTagCommand : Command
    {
        public string Nome { get; set; } = string.Empty;

        public override bool IsValid()
        {
            ValidationResult = new InserirTagValidation().Validate(this);
            return ValidationResult.IsValid;
        }

        public class InserirTagValidation : AbstractValidator<InserirTagCommand>
        {
            public InserirTagValidation()
            {
                RuleFor(t => t.Nome)
                    .NotEmpty()
                    .WithMessage("O nome da tag é obrigatório.")
                    .MaximumLength(100)
                    .WithMessage("O nome da tag deve ter no máximo 100 caracteres.");
            }
        }
    }
}
