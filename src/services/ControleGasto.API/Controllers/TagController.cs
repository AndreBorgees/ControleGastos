using ControleGasto.Application.Commands.Tags.Inserir;
using Core.Mediator;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebAPI.Core.Controller;

namespace ControleGasto.API.Controllers
{
    public class TagController : BaseController
    {
        private readonly IMediatorHandler _mediator;

        public TagController(IMediatorHandler mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("v1/tags")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AdicionarGasto([FromBody] InserirTagCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }
    }
}

