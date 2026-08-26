using ControleGasto.Domain.Entities.Gastos;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Gastos.Excluir
{
    public sealed class DeletarGastoCommandHandler : CommandHandler, IRequestHandler<DeletarGastoCommand, ValidationResult>
    {
        private readonly IGastoRepository _gastoRepository;

        public DeletarGastoCommandHandler(IGastoRepository gastoRepository)
        {
            _gastoRepository = gastoRepository;
        }

        public async Task<ValidationResult> Handle(DeletarGastoCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var gasto = await _gastoRepository.BuscarPorId(request.IdGasto);

            if (gasto is null)
            {
                AdicionarErro("Gasto não encontrado.");
                return ValidationResult;
            }

            _gastoRepository.Deletear(gasto);

            return await PersistirDados(_gastoRepository.UnitOfWork);
        }
    }
}
