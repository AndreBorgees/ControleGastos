using ControleGasto.Domain.Entities.Gastos;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Gastos.Inserir
{
    public sealed class InserirGastoCommandHandler : CommandHandler, IRequestHandler<InserirGastoCommand, ValidationResult>
    {
        private readonly IGastoRepository _gastoRepository;

        public InserirGastoCommandHandler(IGastoRepository gastoRepository)
        {
            _gastoRepository = gastoRepository;
        }

        public async Task<ValidationResult> Handle(InserirGastoCommand request, CancellationToken cancellationToken)
        {
            if(!request.IsValid()) return request.ValidationResult;

            var gasto = new GastoBuilder()
                .ParaOUsuario(request.IdUsuario)
                .ComIdTag(request.IdTag)
                .ComIdCategoria(request.IdCategoria)
                .NaData(request.Data)
                .ComValor(request.Valor)
                .ComDescricao(request.Descricao)
                .ComFormaPagamento(request.FormaPagamento)
                .Build();

            _gastoRepository.Adicionar(gasto);

            return await PersistirDados(_gastoRepository.UnitOfWork);
        }
    }
}
