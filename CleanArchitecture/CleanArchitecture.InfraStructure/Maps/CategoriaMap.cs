using CleanArchitecture.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.InfraStructure.Maps
{
    public class CategoriaMap : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.ToTable("Categoria");

            builder.HasKey(x => x.IdCategoria);

            builder.Property(x => x.IdCategoria)
              .HasColumnName("Id_Categoria")                
              .IsRequired()
              .ValueGeneratedOnAdd();

            builder.Property(x => x.Descricao).HasColumnName("Descricao");

            builder.Property(x => x.DataCadastro).HasColumnName("Dat_Cadastro").IsRequired();
    
            //One to Many
            builder.HasMany(x => x.Produtos)
                .WithOne(y => y.Categoria)
                .HasForeignKey(x => x.IdCategoria);                
        }
    }
}
