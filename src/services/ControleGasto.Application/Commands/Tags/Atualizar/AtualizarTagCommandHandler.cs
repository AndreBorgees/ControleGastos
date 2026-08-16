using ControleGasto.Domain.Entities.Tags;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Tags.Atualizar
{
    public sealed class AtualizarTagCommandHandler : CommandHandler, IRequestHandler<AtualizarTagCommand, ValidationResult>
    {
        private readonly ITagRepository _tagRepository;

        public AtualizarTagCommandHandler(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<ValidationResult> Handle(AtualizarTagCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var tag = await _tagRepository.BuscarPorId(request.Id);

            if (tag is null)
            {
                AdicionarErro("Tag não encontrada.");
                return ValidationResult;
            }

            tag.AtualizarNome(request.Nome);

            _tagRepository.Atualizar(tag);

            //regras de status http para retorno?
            return await PersistirDados(_tagRepository.UnitOfWork);
        }
    }
}
