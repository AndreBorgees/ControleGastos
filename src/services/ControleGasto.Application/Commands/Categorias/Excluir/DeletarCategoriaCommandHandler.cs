using ControleGasto.Domain.Entities.Categorias;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Categorias.Excluir
{
    public sealed class DeletarCategoriaCommandHandler : CommandHandler, IRequestHandler<DeletarCategoriaCommand, ValidationResult>
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public DeletarCategoriaCommandHandler(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<ValidationResult> Handle(DeletarCategoriaCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var categoria = await _categoriaRepository.BuscarPorId(request.IdCategoria);
            if(categoria is null)
            {
                AdicionarErro("Categoria não encontrada.");
                return ValidationResult;           
            }

            _categoriaRepository.Deletear(categoria);

            return await PersistirDados(_categoriaRepository.UnitOfWork);
        }
    }
}
