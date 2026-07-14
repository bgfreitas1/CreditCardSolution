using CleanArchitecture.Domain.Models;
using CleanArchitecture.Domain.Repositories.Interfaces;
using CleanArchitecture.InfraStructure.Data;
using CleanArchitecture.InfraStructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.InfraStructure.Repositories
{
    public class CategoriaRepository(CleanArchitectureContext context) : BaseRepository<Categoria>(context), ICategoriaRepository
    {
        private readonly CleanArchitectureContext _context;

        public async Task<Categoria> ObterPorDescricao(string descricao)
        {
            return await _context.Categorias.FirstOrDefaultAsync(c => c.Descricao == descricao);
        }
    }
}
