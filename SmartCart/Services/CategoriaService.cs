using Microsoft.EntityFrameworkCore;
using SmartCart.Data;
using SmartCart.DTOs.Categoria;
using SmartCart.Entities.Auxiliares;

namespace SmartCart.Services;

public class CategoriaService
{
    private readonly SmartCartContext _context;

    public CategoriaService(SmartCartContext context)
    {
        _context = context;
    }

    public async Task AdicionarCategoria(CategoriaRequest request)
    {
        var existe = await _context.CategoriaAux.AnyAsync(u => u.Nome == request.Nome);
        if (existe)
            throw new InvalidOperationException("Já existe uma categoria com este nome.");

        var categoria = new CategoriaAux
        {
            Nome = request.Nome,
            Descricao = request.Descricao
        };

        _context.CategoriaAux.Add(categoria);
        await _context.SaveChangesAsync();
    }

    public async Task<List<CategoriaResponse>> ListarCategoria()
    {
        return await _context.CategoriaAux
            .AsNoTracking()
            .Select(u => new CategoriaResponse
            {
                Id = u.Id,
                Nome = u.Nome,
                Descricao = u.Descricao
            })
            .ToListAsync();
    }

    public async Task EditarCategoria(int id, CategoriaRequest request)
    {
        var categoria = await _context.CategoriaAux.FindAsync(id);
        if (categoria == null)
            throw new InvalidOperationException("Categoria não encontrada.");

        // Validar se já existe outro com mesmo nome
        var existe = await _context.CategoriaAux
            .AnyAsync(u => u.Nome == request.Nome && u.Id != id);
        if (existe)
            throw new InvalidOperationException("Já existe uma categoria com este nome.");

        categoria.Nome = request.Nome;
        categoria.Descricao = request.Descricao;
        await _context.SaveChangesAsync();
    }

    public async Task DeletarCategoria(int id)
    {
        var categoria = await _context.CategoriaAux.FindAsync(id);
        if (categoria == null)
            throw new InvalidOperationException("Categoria não encontrada.");

        _context.CategoriaAux.Remove(categoria);
        await _context.SaveChangesAsync();
    }
}