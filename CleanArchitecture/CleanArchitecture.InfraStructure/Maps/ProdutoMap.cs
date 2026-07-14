using CleanArchitecture.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.InfraStructure.Maps
{
    public class ProdutoMap : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.ToTable("Produto");

            builder.HasKey(x => x.IdProduto);

            builder.Property(x => x.IdProduto)
              .HasColumnName("Id_Produto")
              .IsRequired()
              .ValueGeneratedOnAdd();

            builder.Property(x => x.Preco);

            builder.Property(x => x.IdCategoria);

            builder.Property(x => x.Descricao);

            builder.Property(x => x.Nome);

            builder.Property(x => x.DataCadastro);

            //many to one
            builder.HasOne(x => x.Categoria)
                .WithMany(y => y.Produtos)
                .HasForeignKey(x => x.IdCategoria);
        }
    }
}
