using ControleGasto.Domain.Entities.Categorias;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Categorias.Atualizar
{
    public sealed class AtualizarCategoriaCommandHandler : CommandHandler, IRequestHandler<AtualizarCategoriaCommand, ValidationResult>
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public AtualizarCategoriaCommandHandler(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<ValidationResult> Handle(AtualizarCategoriaCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var categoria = await _categoriaRepository.BuscarPorId(request.Id);
            if (categoria is null)
            {
                AdicionarErro("Categoria não encontrada.");
                return ValidationResult;
            }

            categoria.Atualizar(request.Nome, request.Cor);

            _categoriaRepository.Atualizar(categoria);

            return await PersistirDados(_categoriaRepository.UnitOfWork);
        }
    }
}
