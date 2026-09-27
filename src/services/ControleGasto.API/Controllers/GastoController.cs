using ControleGasto.Application.Commands.Gastos.Atualizar;
using ControleGasto.Application.Commands.Gastos.Excluir;
using ControleGasto.Application.Commands.Gastos.Inserir;
using ControleGasto.Application.DTOs;
using ControleGasto.Application.Queries.Gastos;
using Core.Mediator;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebAPI.Core.Controller;

namespace ControleGasto.API.Controllers
{
    public class GastoController : BaseController
    {
        private readonly IMediatorHandler _mediator;
        private readonly IGastoQueries _gastoQueries;

        public GastoController(IMediatorHandler mediator, IGastoQueries gastoQueries)
        {
            _mediator = mediator;
            _gastoQueries = gastoQueries;
        }

        [HttpGet("v1/gastos/{idGasto}")]
        [ProducesResponseType(typeof(GastoDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarCategoriaPorId([FromRoute] Guid idGasto)
        {
            var gasto = await _gastoQueries.BuscarGastosPorIdAsync(idGasto);

            return gasto is null ? NotFound() : CustomResponse(gasto);
        }

        [HttpGet("v1/gastos")]
        [ProducesResponseType(typeof(GastoDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarTodosGastos()
        {
            var gasto = await _gastoQueries.BuscarTodosGastosAsync();

            return gasto is null ? NotFound() : CustomResponse(gasto);
        }

        [HttpPost("v1/gastos")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AdicionarGasto([FromBody] InserirGastoCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpPut("v1/gastos")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AtualizarGasto([FromBody] AtualizarGastoCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpDelete("v1/gastos/{idGasto}")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeletarGastos([FromRoute] Guid idGasto)
        {
            var command = new DeletarGastoCommand { IdGasto = idGasto };

            return CustomResponse(await _mediator.SendCommand(command));
        }
    }
}
