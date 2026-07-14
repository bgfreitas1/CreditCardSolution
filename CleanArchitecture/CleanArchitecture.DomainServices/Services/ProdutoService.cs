using CleanArchitecture.Domain.Models;
using CleanArchitecture.Domain.Repositories.Interfaces;
using CleanArchitecture.Domain.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.DomainServices.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public async Task Adicionar(Produto produto)
        {
            await _repository.Adicionar(produto);
        }

        public async Task Atualizar(Produto produto)
        {
            var produtoExistente = await _repository.ObterPorId(produto.IdProduto);

            if (produtoExistente == null)
                throw new Exception("Produto não encontrado.");

            produtoExistente.Atualizar(produto.Nome, produto.Descricao, produto.Preco);
            await _repository.Atualizar(produtoExistente);
        }

        public async Task Excluir(long id)
        {
            var produtoExistente = await _repository.ObterPorId(id);

            if (produtoExistente == null)
                throw new Exception("Produto não encontrado.");

            await _repository.Excluir(id);
        }

        public async Task<Produto> ObterPorId(long id)
        {
            return await _repository.ObterPorId(id);
        }

        public async Task<IEnumerable<Produto>> ObterTodos()
        {
            return await _repository.ObterTodos();
        }        
    }
}
