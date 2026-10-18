using ControleGasto.Domain.Entities.Gastos;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Gastos.Atualizar
{
    public sealed class AtualizarGastoCommandHandler : CommandHandler, IRequestHandler<AtualizarGastoCommand, ValidationResult>
    {
        private readonly IGastoRepository _gastoRepository;

        public AtualizarGastoCommandHandler(IGastoRepository gastoRepository)
        {
            _gastoRepository = gastoRepository;   
        }

        public async Task<ValidationResult> Handle(AtualizarGastoCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var gasto = await _gastoRepository.BuscarPorId(request.Id);

            if (gasto is null)
            {
                AdicionarErro("Gasto não encontrado.");
                return ValidationResult;
            }

            gasto.Atualizar(
                request.IdCategoria,
                request.IdTag,
                request.Valor,
                request.Descricao,
                request.Data,
                request.FormaPagamento);

            _gastoRepository.Atualizar(gasto);

            return await PersistirDados(_gastoRepository.UnitOfWork);
        }
    }
}
