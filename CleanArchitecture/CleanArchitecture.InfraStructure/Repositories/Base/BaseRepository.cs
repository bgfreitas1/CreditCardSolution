using CleanArchitecture.Domain.Repositories.Interfaces;
using CleanArchitecture.InfraStructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.InfraStructure.Repositories.Base
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly CleanArchitectureContext _context;
        private readonly DbSet<T> _dbSet;

        public BaseRepository(CleanArchitectureContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task Adicionar(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();            
        }

        public async Task Atualizar(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Excluir(long id)
        {
            var exist = await ObterPorId(id);

            if (exist != null)
            {
                _dbSet.Remove(exist);
                await _context.SaveChangesAsync();
            }            
        }

        public async Task<T> ObterPorId(long id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> ObterTodos()
        {
            return await _dbSet.ToListAsync();
        }       
    }
}
