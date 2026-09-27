using ControleGasto.Domain.Entities.Categorias;
using ControleGasto.Domain.Entities.Tags;

namespace ControleGasto.Application.DTOs
{
    public sealed class ReceitaDto
    {
        public Guid Id { get; set; }
        public Guid IdCategoria { get; set; }
        public Guid IdTag { get; set; }
        public Guid IdUsuario { get; set; }

        public decimal Valor { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateOnly Data { get; set; }

        public int FormaRecebimento { get; set; }

        public Categoria Categoria { get; set; } = null!;
        public Tag Tag { get; set; } = null!;
    }
}
