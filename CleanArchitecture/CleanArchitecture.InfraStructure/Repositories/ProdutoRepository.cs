using CleanArchitecture.Domain.Models;
using CleanArchitecture.Domain.Repositories.Interfaces;
using CleanArchitecture.InfraStructure.Data;
using CleanArchitecture.InfraStructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.InfraStructure.Repositories
{
    public class ProdutoRepository(CleanArchitectureContext context) : BaseRepository<Produto>(context), IProdutoRepository
    {
    }
}
