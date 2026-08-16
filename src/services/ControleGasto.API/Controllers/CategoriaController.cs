using ControleGasto.Application.Commands.Categorias.Inserir;
using Core.Mediator;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebAPI.Core.Controller;

namespace ControleGasto.API.Controllers
{
    public class CategoriaController : BaseController
    {
        private readonly IMediatorHandler _mediator;

        public CategoriaController(IMediatorHandler mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("v1/categorias")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AdicionarGasto([FromBody] InserirCategoriaCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }
    }
}
