using SmartCart.Data;
using SmartCart.DTOs.Unidade;
using SmartCart.Entities.Auxiliares;
using Microsoft.EntityFrameworkCore;

namespace SmartCart.Services;

public class UnidadeService
{
    private readonly SmartCartContext _context;

    public UnidadeService(SmartCartContext context)
    {
        _context = context;
    }

    public async Task AdicionarUnidade(UnidadeRequest request)
    {
        // Validar se já existe
        var existe = await _context.UnidadeAux.AnyAsync(u => u.Nome == request.Nome);
        if (existe)
            throw new InvalidOperationException("Já existe uma unidade com este nome.");

        var unidade = new UnidadeAux
        {
            Nome = request.Nome,
            Abreviacao = request.Abreviacao
        };

        _context.UnidadeAux.Add(unidade);
        await _context.SaveChangesAsync();
    }

    public async Task<List<UnidadeResponse>> ListarUnidades()
    {
        return await _context.UnidadeAux
            .AsNoTracking()
            .Select(u => new UnidadeResponse
            {
                Id = u.Id,
                Nome = u.Nome,
                Abreviacao = u.Abreviacao.ToUpper()
            })
            .ToListAsync();
    }

    public async Task EditarUnidade(int id, UnidadeRequest request)
    {
        var unidade = await _context.UnidadeAux.FindAsync(id);
        if (unidade == null)
            throw new InvalidOperationException("Unidade não encontrada.");

        // Validar se já existe outro com mesmo nome
        var existe = await _context.UnidadeAux
            .AnyAsync(u => u.Nome == request.Nome && u.Id != id);
        if (existe)
            throw new InvalidOperationException("Já existe uma unidade com este nome.");

        unidade.Nome = request.Nome;
        unidade.Abreviacao = request.Abreviacao;
        await _context.SaveChangesAsync();
    }

    public async Task DeletarUnidade(int id)
    {
        var unidade = await _context.UnidadeAux.FindAsync(id);
        if (unidade == null)
            throw new InvalidOperationException("Unidade não encontrada.");

        _context.UnidadeAux.Remove(unidade);
        await _context.SaveChangesAsync();
    }
}