using CleanArchitecture.Domain.Models;
using CleanArchitecture.Domain.Repositories.Interfaces;
using CleanArchitecture.Domain.Services;

namespace CleanArchitecture.DomainServices.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task Adicionar(Categoria categoria)
        {
            await _repository.Adicionar(categoria);
        }

        public async Task Atualizar(Categoria categoria)
        {
            var categoriaExistente = await _repository.ObterPorId(categoria.IdCategoria);

            if (categoriaExistente == null)
                throw new Exception("Categoria não encontrada.");
            
            categoriaExistente.Atualizar(categoria.Descricao);
            await _repository.Atualizar(categoriaExistente);
        }

        public async Task Excluir(long id)
        {
            var categoriaExistente = await _repository.ObterPorId(id);

            if (categoriaExistente == null)
                throw new Exception("Categoria não encontrada.");

            await _repository.Excluir(id);
        }

        public async Task<Categoria> ObterPorId(long id)
        {
            return await _repository.ObterPorId(id);
        }

        public async Task<IEnumerable<Categoria>> ObterTodos()
        {
            return await _repository.ObterTodos();
        }
    }
}
