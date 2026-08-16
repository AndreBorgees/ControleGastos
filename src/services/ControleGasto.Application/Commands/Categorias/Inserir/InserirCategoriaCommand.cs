using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Categorias.Inserir
{
    public sealed class InserirCategoriaCommand : Command
    {
        public string Nome { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;

        public override bool IsValid()
        {
            ValidationResult = new InserirCategoriaCommandValidator().Validate(this);
            return ValidationResult.IsValid;
        }

        public class InserirCategoriaCommandValidator : AbstractValidator<InserirCategoriaCommand>
        {
            public InserirCategoriaCommandValidator()
            {
                RuleFor(c => c.Nome)
                    .NotEmpty().WithMessage("O nome da categoria é obrigatório.")
                    .MaximumLength(100).WithMessage("O nome da categoria deve ter no máximo 100 caracteres.");
                RuleFor(c => c.Cor)
                    .NotEmpty().WithMessage("A cor da categoria é obrigatória.")
                    .Matches("^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$").WithMessage("A cor da categoria deve estar em formato hexadecimal.");
            }
        }
    }
}
