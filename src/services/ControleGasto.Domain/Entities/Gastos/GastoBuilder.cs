using ControleGasto.Domain.Enums;

namespace ControleGasto.Domain.Entities.Gastos
{
    public sealed class GastoBuilder
    {
        private Guid _id;
        private Guid _idCategoria;
        private Guid _idTag;
        private Guid _idUsuario;

        private decimal _valor;
        private string _descricao = string.Empty;
        private DateOnly _data;

        private FormaPagamento _formaPagamento;

        public GastoBuilder ComOId(Guid id)
        {
            _id = id;
            return this;
        }

        public GastoBuilder ParaOUsuario(Guid idUsuario)
        {
            _idUsuario = idUsuario;
            return this;
        }

        public GastoBuilder ComIdCategoria(Guid idCategoria)
        {
            _idCategoria = idCategoria;
            return this;
        }

        public GastoBuilder ComIdTag(Guid idTag)
        {
            _idTag = idTag;
            return this;
        }

        public GastoBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        public GastoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        public GastoBuilder NaData(DateOnly data)
        {
            _data = data;
            return this;
        }

        public GastoBuilder ComFormaPagamento(FormaPagamento formaPagamento)
        {
            _formaPagamento = formaPagamento;
            return this;
        }

        public Gasto Build()
        {
            return new Gasto
            {
                Id = _id,
                IdUsuario = _idUsuario,
                IdCategoria = _idCategoria,
                IdTag = _idTag,
                Valor = _valor,
                Descricao = _descricao,
                Data = _data,
                FormaPagamento = _formaPagamento
            };
        }
    }
}
