using ControleGasto.Application.Commands.Gasto.Atualizar;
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

            var gastoExistente = await _gastoRepository.BuscarPorId(request.Id);

            if (gastoExistente is null)
            {
                AdicionarErro("Gasto não encontrado.");
            }

            var gasto = new GastoBuilder()
                .ComOId(request.Id)
                .ParaOUsuario(request.IdUsuario)
                .ComIdTag(request.IdTag)
                .ComIdCategoria(request.IdCategoria)
                .NaData(request.Data)
                .ComValor(request.Valor)
                .ComDescricao(request.Descricao)
                .ComFormaPagamento(request.FormaPagamento)
                .Build();

            _gastoRepository.Atualizar(gasto);

            return await PersistirDados(_gastoRepository.UnitOfWork);
        }
    }
}
