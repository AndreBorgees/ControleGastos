using ControleGasto.Application.Commands.Gastos.Inserir;
using Core.Mediator;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebAPI.Core.Controller;

namespace ControleGasto.API.Controllers
{
    public class GastoController : BaseController
    {
        private readonly IMediatorHandler _mediator;

        public GastoController(IMediatorHandler mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("v1/gastos")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AdicionarGasto([FromBody] InserirGastoCommand command)
        {
            return  CustomResponse(await _mediator.SendCommand(command));
        }
    }
}
