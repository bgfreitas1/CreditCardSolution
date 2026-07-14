namespace CleanArchitecture.Domain.Models
{
    public class Produto
    {
        #region Properties      

        public long IdProduto { get; set; }

        public long IdCategoria { get; set; }

        public string Nome { get; set; }

        public string Descricao { get; set; }

        public decimal Preco { get; set; }

        public DateTime DataCadastro { get; set; }

        #endregion

        #region Navigation Properties

        public Categoria Categoria { get; set; }

        #endregion

        public void Atualizar(string Nome, string Descricao, decimal Preco)   
        {
            this.Nome = Nome;
            this.Descricao = Descricao;
            this.Preco = Preco;
        }
    }
}
