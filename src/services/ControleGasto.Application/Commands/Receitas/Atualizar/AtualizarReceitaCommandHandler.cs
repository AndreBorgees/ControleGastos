using ControleGasto.Domain.Entities.Receitas;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Receitas.Atualizar
{
    public sealed class AtualizarReceitaCommandHandler : CommandHandler, IRequestHandler<AtualizarReceitaCommand, ValidationResult>
    {
        private readonly IReceitaRepository _receitaRepository;

        public AtualizarReceitaCommandHandler(IReceitaRepository receitaRepository)
        {
            _receitaRepository = receitaRepository;
        }

        public async Task<ValidationResult> Handle(AtualizarReceitaCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var receita = await _receitaRepository.BuscarPorId(request.Id);

            if (receita is null)
            {
                AdicionarErro("Receita não encontrada.");
                return ValidationResult;
            }

            receita.Atualizar(
                request.IdCategoria,
                request.IdTag,
                request.Valor,
                request.Descricao,
                request.Data,
                request.FormaRecebimento);

            _receitaRepository.Atualizar(receita);

            return await PersistirDados(_receitaRepository.UnitOfWork);
        }
    }
}
