using Microsoft.EntityFrameworkCore;
using SmartCart.Data;
using SmartCart.DTOs.Produto;
using SmartCart.Entities;

namespace SmartCart.Services;

public class ProdutoService
{
    private readonly SmartCartContext _context;

    public ProdutoService(SmartCartContext context)
    {
        _context = context;
    }

    public async Task AdicionarProduto(ProdutoRequest request)
    {
        // Validar integridade referencial
        await ValidarIntegridadeReferencial(request.CategoriaId, request.UnidadeId);

        // Validar se Produto já existe
        var existeProduto = await _context.Produto.AnyAsync(p => p.Nome == request.Nome);
        if (existeProduto)
        {
            throw new InvalidOperationException("Produto já existe.");
        }

        var produto = new Produto
        {
            Nome = request.Nome,
            CategoriaId = request.CategoriaId,
            UnidadeId = request.UnidadeId
        };

        _context.Produto.Add(produto);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ProdutoResponse>> ListarProdutos(int? categoriaId = null)
    {
        var query = _context.Produto
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.UnidadePadrao)
            .AsQueryable();

        if (categoriaId.HasValue)
        {
            query = query.Where(p => p.CategoriaId == categoriaId.Value);
        }

        return await query
            .Select(p => new ProdutoResponse
            {
                Id = p.Id,
                Nome = p.Nome,
                Categoria = new CategoriaResumo
                {
                    Id = p.Categoria.Id,
                    Nome = p.Categoria.Nome
                },
                Unidade = new UnidadeResumo
                {
                    Id = p.UnidadePadrao.Id,
                    Nome = p.UnidadePadrao.Nome,
                    Abreviacao = p.UnidadePadrao.Abreviacao
                },
                Preco = p.Preco
            })
            .ToListAsync();
    }

    public async Task EditarProduto(int id, ProdutoRequest request)
    {
        var produto = await _context.Produto.FindAsync(id);
        if (produto == null)
        {
            throw new InvalidOperationException("Produto não encontrado.");
        }

        // Validar integridade referencial
        await ValidarIntegridadeReferencial(request.CategoriaId, request.UnidadeId);

        // Validar se outro produto já tem o mesmo nome
        var existeProduto = await _context.Produto
            .AnyAsync(p => p.Nome == request.Nome && p.Id != id);
        if (existeProduto)
        {
            throw new InvalidOperationException("Já existe outro produto com este nome.");
        }

        produto.Nome = request.Nome;
        produto.CategoriaId = request.CategoriaId;
        produto.UnidadeId = request.UnidadeId;

        await _context.SaveChangesAsync();
    }

    public async Task DeletarProduto(int id)
    {
        var produto = await _context.Produto.FindAsync(id);
        if (produto == null)
        {
            throw new InvalidOperationException("Produto não encontrado.");
        }

        _context.Produto.Remove(produto);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Valida se Categoria e Unidade existem no banco de dados.
    /// </summary>
    /// <param name="categoriaId">ID da categoria a validar</param>
    /// <param name="unidadeId">ID da unidade a validar</param>
    /// <exception cref="InvalidOperationException">Quando categoria ou unidade não existem</exception>
    private async Task ValidarIntegridadeReferencial(int categoriaId, int unidadeId)
    {
        var categoriaExists = await _context.CategoriaAux.AnyAsync(c => c.Id == categoriaId);
        if (!categoriaExists)
        {
            throw new InvalidOperationException($"Categoria com ID {categoriaId} não existe.");
        }

        var unidadeExists = await _context.UnidadeAux.AnyAsync(u => u.Id == unidadeId);
        if (!unidadeExists)
        {
            throw new InvalidOperationException($"Unidade com ID {unidadeId} não existe.");
        }
    }
}