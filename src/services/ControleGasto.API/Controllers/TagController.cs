using ControleGasto.Application.Commands.Tags.Atualizar;
using ControleGasto.Application.Commands.Tags.Excluir;
using ControleGasto.Application.Commands.Tags.Inserir;
using ControleGasto.Application.DTOs;
using ControleGasto.Application.Queries.Tags;
using Core.Mediator;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebAPI.Core.Controller;

namespace ControleGasto.API.Controllers
{
    public class TagController : BaseController
    {
        private readonly IMediatorHandler _mediator;
        private readonly ITagQueries _tagQueries;

        public TagController(IMediatorHandler mediator, ITagQueries tagQueries)
        {
            _mediator = mediator;
            _tagQueries = tagQueries;
        }

        [HttpPost("v1/tags")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AdicionarTag([FromBody] InserirTagCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpPut("v1/tags")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AtualizarTag([FromBody] AtualizarTagCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpDelete("v1/tags/{idTag}")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeletarTag(Guid idTag)
        {
            var command = new DeletarTagCommand { IdTag = idTag };
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpGet("v1/tags/{idTag}")]
        [ProducesResponseType(typeof(BuscarTagDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarTagPorId(Guid idTag)
        {
            var tag = await _tagQueries.BuscarTagPorId(idTag);

            return tag is null ? NotFound() : CustomResponse(tag);
        }

        [HttpGet("v1/tags")]
        [ProducesResponseType(typeof(BuscarTagDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarTodasTags()
        {
            var tag = await _tagQueries.BuscarTodasTag();

            return tag is null ? NotFound() : CustomResponse(tag);
        }
    }
}

