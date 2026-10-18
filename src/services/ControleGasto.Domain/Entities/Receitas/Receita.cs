using ControleGasto.Domain.Entities.Categorias;
using ControleGasto.Domain.Entities.Tags;
using ControleGasto.Domain.Enums;
using Core.DomainObjects;

namespace ControleGasto.Domain.Entities.Receitas
{
    public class Receita : Entity, IAggrgateRoot
    {
        public Guid IdCategoria { get; set; }
        public Guid IdTag { get; set; }
        public Guid IdUsuario { get; set; }

        public decimal Valor { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateOnly Data { get; set; }

        public FormaRecebimento FormaRecebimento { get; set; }

        public Categoria Categoria { get; set; } = null!;
        public Tag Tag { get; set; } = null!;

        public void Atualizar(Guid idCategoria, Guid idTag, decimal valor, string descricao, DateOnly data, FormaRecebimento formaRecebimento)
        {
            IdCategoria = idCategoria;
            IdTag = idTag;
            Valor = valor;
            Descricao = descricao;
            Data = data;
            FormaRecebimento = formaRecebimento;
        }
    }
}
