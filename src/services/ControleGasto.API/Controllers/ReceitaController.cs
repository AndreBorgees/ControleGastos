using ControleGasto.Application.Commands.Receitas.Atualizar;
using ControleGasto.Application.Commands.Receitas.Excluir;
using ControleGasto.Application.Commands.Receitas.Inserir;
using ControleGasto.Application.DTOs;
using ControleGasto.Application.Queries.Receitas;
using Core.Mediator;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebAPI.Core.Controller;

namespace ControleGasto.API.Controllers
{
    public class ReceitaController : BaseController
    {
        private readonly IMediatorHandler _mediator;
        private readonly IReceitaQueries _receitaQueries;

        public ReceitaController(IMediatorHandler mediator, IReceitaQueries receitaQueries)
        {
            _mediator = mediator;
            _receitaQueries = receitaQueries;
        }

        [HttpGet("v1/receitas/{idReceita}")]
        [ProducesResponseType(typeof(ReceitaDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarReceitaPorId([FromRoute] Guid idReceita)
        {
            var receita = await _receitaQueries.BuscarReceitaPorIdAsync(idReceita);

            return receita is null ? NotFound() : CustomResponse(receita);
        }

        [HttpGet("v1/receitas")]
        [ProducesResponseType(typeof(IEnumerable<ReceitaDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarTodasReceitas()
        {
            var receitas = await _receitaQueries.BuscarTodasReceitasAsync();

            return receitas is null ? NotFound() : CustomResponse(receitas);
        }

        [HttpPost("v1/receitas")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AdicionarReceita([FromBody] InserirReceitaCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpPut("v1/receitas")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AtualizarReceita([FromBody] AtualizarReceitaCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpDelete("v1/receitas/{idReceita}")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeletarReceita([FromRoute] Guid idReceita)
        {
            var command = new DeletarReceitaCommand { IdReceita = idReceita };

            return CustomResponse(await _mediator.SendCommand(command));
        }
    }
}
