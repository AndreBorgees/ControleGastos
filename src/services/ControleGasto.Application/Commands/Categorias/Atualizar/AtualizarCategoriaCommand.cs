using Core.Messages;
using FluentValidation;

namespace ControleGasto.Application.Commands.Categorias.Atualizar
{
    public sealed class AtualizarCategoriaCommand : Command
    {
        public Guid Id { get; set;  } 
        public string Nome { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;

        public override bool IsValid()
        {
            ValidationResult = new AtualizarCategoriaValidation().Validate(this);
            return ValidationResult.IsValid;
        }

        public class AtualizarCategoriaValidation : AbstractValidator<AtualizarCategoriaCommand>
        {
            public AtualizarCategoriaValidation()
            {
                RuleFor(c => c.Id)
                    .NotEmpty()
                    .WithMessage("O Id da categoria é obrigatório.");
                RuleFor(c => c.Nome)
                    .NotEmpty()
                    .WithMessage("O nome da categoria é obrigatório.");
                RuleFor(c => c.Cor)
                    .NotEmpty()
                    .WithMessage("A cor da categoria é obrigatória.");
            }
        }
    }
}
