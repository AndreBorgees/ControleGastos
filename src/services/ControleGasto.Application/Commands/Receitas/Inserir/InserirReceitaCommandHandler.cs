using ControleGasto.Domain.Entities.Receitas;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Receitas.Inserir
{
    public sealed class InserirReceitaCommandHandler : CommandHandler, IRequestHandler<InserirReceitaCommand, ValidationResult>
    {
        private readonly IReceitaRepository _receitaRepository;

        public InserirReceitaCommandHandler(IReceitaRepository receitaRepository)
        {
            _receitaRepository = receitaRepository;
        }

        public async Task<ValidationResult> Handle(InserirReceitaCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var receita = new ReceitaBuilder()
                .ParaOUsuario(request.IdUsuario)
                .ComIdTag(request.IdTag)
                .ComIdCategoria(request.IdCategoria)
                .NaData(request.Data)
                .ComValor(request.Valor)
                .ComDescricao(request.Descricao)
                .ComFormaRecebimento(request.FormaRecebimento)
                .Build();

            _receitaRepository.Adicionar(receita);

            return await PersistirDados(_receitaRepository.UnitOfWork);
        }
    }
}
