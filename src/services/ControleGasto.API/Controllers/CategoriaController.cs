using ControleGasto.Application.Commands.Categorias.Atualizar;
using ControleGasto.Application.Commands.Categorias.Inserir;
using ControleGasto.Application.DTOs;
using ControleGasto.Application.Queries.Categorias;
using Core.Mediator;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebAPI.Core.Controller;

namespace ControleGasto.API.Controllers
{
    public class CategoriaController : BaseController
    {
        private readonly IMediatorHandler _mediator;
        private readonly ICategoriaQueries _categoriaQueries;

        public CategoriaController(IMediatorHandler mediator, ICategoriaQueries categoriaQueries)
        {
            _mediator = mediator;
            _categoriaQueries = categoriaQueries;
        }

        [HttpPost("v1/categorias")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AdicionarGasto([FromBody] InserirCategoriaCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpGet("v1/categorias")]
        [ProducesResponseType(typeof(CategoriaDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarTodasCategorias()
        {
            var categorias = await _categoriaQueries.BuscarTodasCategorias();

            return categorias == null ? NotFound() : CustomResponse(categorias);
        }

        [HttpPut("v1/categorias")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AtualizarCategoria([FromBody] AtualizarCategoriaCommand command) 
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }
    }
}
