using ControleGasto.Domain.Entities.Tags;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Tags.Excluir
{
    public sealed class DeletarTagCommandHandler : CommandHandler, IRequestHandler<DeletarTagCommand, ValidationResult>
    {
        private readonly ITagRepository _tagRepository;

        public DeletarTagCommandHandler(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<ValidationResult> Handle(DeletarTagCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var tag = await _tagRepository.BuscarPorId(request.IdTag);

            if (tag is null)
            {
                AdicionarErro("Tag não encontrada.");
                return ValidationResult;
            }

            _tagRepository.Deletear(tag);

            return await PersistirDados(_tagRepository.UnitOfWork);
        }
    }
}
