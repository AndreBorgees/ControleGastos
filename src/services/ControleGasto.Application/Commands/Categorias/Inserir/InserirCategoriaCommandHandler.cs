using ControleGasto.Domain.Entities.Categorias;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Categorias.Inserir
{
    public sealed class InserirCategoriaCommandHandler : CommandHandler, IRequestHandler<InserirCategoriaCommand, ValidationResult>
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public InserirCategoriaCommandHandler(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<ValidationResult> Handle(InserirCategoriaCommand request, CancellationToken cancellationToken)
        {
            if(!request.IsValid()) return request.ValidationResult;
         
            var categorias = MapeamentoCategoria(request);

            _categoriaRepository.Adicionar(categorias);

            return await PersistirDados(_categoriaRepository.UnitOfWork);
        }

        private Categoria MapeamentoCategoria(InserirCategoriaCommand command)
        {
            return new Categoria(command.Nome, command.Cor);
        }
    }
}
