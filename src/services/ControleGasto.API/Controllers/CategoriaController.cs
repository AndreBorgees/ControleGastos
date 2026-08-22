using ControleGasto.Application.Commands.Categorias.Atualizar;
using ControleGasto.Application.Commands.Categorias.Excluir;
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

        [HttpGet("v1/categorias")]
        [ProducesResponseType(typeof(CategoriaDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarTodasCategorias()
        {
            var categorias = await _categoriaQueries.BuscarTodasCategorias();

            return categorias == null ? NotFound() : CustomResponse(categorias);
        }

        [HttpGet("v1/categorias/{idCategoria}")]
        [ProducesResponseType(typeof(CategoriaDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarCategoriaPorId([FromRoute] Guid idCategoria)
        {
            var catgoria = await _categoriaQueries.BuscarCategoriasPorId(idCategoria);

            return catgoria == null ? NotFound() : CustomResponse(catgoria);
        }

        [HttpPost("v1/categorias")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AdicionarGasto([FromBody] InserirCategoriaCommand command)
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpPut("v1/categorias")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> AtualizarCategoria([FromBody] AtualizarCategoriaCommand command) 
        {
            return CustomResponse(await _mediator.SendCommand(command));
        }

        [HttpDelete("v1/categorias/{idCategoria}")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeletarCategoria([FromRoute] Guid idCategoria)
        {
            var command = new DeletarCategoriaCommand { IdCategoria = idCategoria };
            return CustomResponse(await _mediator.SendCommand(command));
        }
    }
}
