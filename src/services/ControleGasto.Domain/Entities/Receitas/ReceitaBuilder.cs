using ControleGasto.Domain.Enums;

namespace ControleGasto.Domain.Entities.Receitas
{
    public sealed class ReceitaBuilder
    {
        private Guid _id;
        private Guid _idCategoria;
        private Guid _idTag;
        private Guid _idUsuario;

        private decimal _valor;
        private string _descricao = string.Empty;
        private DateOnly _data;

        private FormaRecebimento _formaRecebimento;

        public ReceitaBuilder ComOId(Guid id)
        {
            _id = id;
            return this;
        }

        public ReceitaBuilder ParaOUsuario(Guid idUsuario)
        {
            _idUsuario = idUsuario;
            return this;
        }

        public ReceitaBuilder ComIdCategoria(Guid idCategoria)
        {
            _idCategoria = idCategoria;
            return this;
        }

        public ReceitaBuilder ComIdTag(Guid idTag)
        {
            _idTag = idTag;
            return this;
        }

        public ReceitaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        public ReceitaBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        public ReceitaBuilder NaData(DateOnly data)
        {
            _data = data;
            return this;
        }

        public ReceitaBuilder ComFormaRecebimento(FormaRecebimento formaRecebimento)
        {
            _formaRecebimento = formaRecebimento;
            return this;
        }

        public Receita Build()
        {
            return new Receita
            {
                Id = _id,
                IdUsuario = _idUsuario,
                IdCategoria = _idCategoria,
                IdTag = _idTag,
                Valor = _valor,
                Descricao = _descricao,
                Data = _data,
                FormaRecebimento = _formaRecebimento
            };
        }
    }
}
