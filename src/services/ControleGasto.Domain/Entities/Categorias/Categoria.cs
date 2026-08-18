using Core.DomainObjects;

namespace ControleGasto.Domain.Entities.Categorias
{
    public class Categoria : Entity, IAggrgateRoot
    {
        public string Nome { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;

        public Categoria(string nome, string cor)
        {
            Nome = nome;
            Cor = cor;
        }

        public void Atualizar(string nome, string cor)
        {
            Nome = nome;
            Cor = cor;
        }
    }
}
