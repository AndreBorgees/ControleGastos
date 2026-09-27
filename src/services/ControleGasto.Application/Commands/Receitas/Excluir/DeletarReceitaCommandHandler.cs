using ControleGasto.Domain.Entities.Receitas;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Receitas.Excluir
{
    public sealed class DeletarReceitaCommandHandler : CommandHandler, IRequestHandler<DeletarReceitaCommand, ValidationResult>
    {
        private readonly IReceitaRepository _receitaRepository;

        public DeletarReceitaCommandHandler(IReceitaRepository receitaRepository)
        {
            _receitaRepository = receitaRepository;
        }

        public async Task<ValidationResult> Handle(DeletarReceitaCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var receita = await _receitaRepository.BuscarPorId(request.IdReceita);

            if (receita is null)
            {
                AdicionarErro("Receita não encontrada.");
                return ValidationResult;
            }

            _receitaRepository.Deletear(receita);

            return await PersistirDados(_receitaRepository.UnitOfWork);
        }
    }
}
