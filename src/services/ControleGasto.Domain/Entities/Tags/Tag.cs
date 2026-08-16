using Core.DomainObjects;

namespace ControleGasto.Domain.Entities.Tags
{
    public class Tag : Entity, IAggrgateRoot
    {
        public string Nome { get; private set; } = string.Empty;

        public Tag(string nome)
        {
            DefinirNome(nome);
        }

        public void AtualizarNome(string nome)
        {
            DefinirNome(nome);
        }

        private void DefinirNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new Exception("Nome é obrigatório.");
            //ver de lançar excessao a nivel de domínio

            Nome = nome.Trim();
        }
    }
}
