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

            var receitaExistente = await _receitaRepository.BuscarPorId(request.Id);

            if (receitaExistente is null)
            {
                AdicionarErro("Receita não encontrada.");
                return ValidationResult;
            }

            var receita = new ReceitaBuilder()
                .ComOId(request.Id)
                .ParaOUsuario(request.IdUsuario)
                .ComIdTag(request.IdTag)
                .ComIdCategoria(request.IdCategoria)
                .NaData(request.Data)
                .ComValor(request.Valor)
                .ComDescricao(request.Descricao)
                .ComFormaRecebimento(request.FormaRecebimento)
                .Build();

            _receitaRepository.Atualizar(receita);

            return await PersistirDados(_receitaRepository.UnitOfWork);
        }
    }
}
