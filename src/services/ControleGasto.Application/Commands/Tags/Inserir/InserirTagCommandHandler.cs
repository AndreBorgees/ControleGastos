using ControleGasto.Domain.Entities.Tags;
using Core.Messages;
using FluentValidation.Results;
using MediatR;

namespace ControleGasto.Application.Commands.Tags.Inserir
{
    public sealed class InserirTagCommandHandler : CommandHandler, IRequestHandler<InserirTagCommand, ValidationResult>
    {
        private readonly ITagRepository _tagRepository;

        public InserirTagCommandHandler(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<ValidationResult> Handle(InserirTagCommand request, CancellationToken cancellationToken)
        {
            if(!request.IsValid()) return request.ValidationResult;

            var tag = new Tag(request.Nome);

            _tagRepository.Adicionar(tag);

            return await PersistirDados(_tagRepository.UnitOfWork);
        }
    }
}
