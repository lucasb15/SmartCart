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

    public void AdicionarCategoria(CategoriaRequest request)
    {
        var existe = _context.CategoriaAux.Any(u => u.Nome == request.Nome);
        if (existe)
            throw new InvalidOperationException("Já existe uma unidade com este nome.");

        var categoria = new CategoriaAux
        {
            Nome = request.Nome
        };

        _context.CategoriaAux.Add(categoria);
        _context.SaveChanges();
    }

    public List<CategoriaResponse> ListarCategoria()
    {
        return _context.UnidadeAux
            .AsNoTracking()
            .Select(u => new CategoriaResponse
            {
                Id = u.Id,
                Nome = u.Nome
            })
            .ToList();
    }

    public void EditarCategoria(int id, CategoriaRequest request)
    {
        var categoria = _context.CategoriaAux.Find(id);
        if (categoria == null)
            throw new InvalidOperationException("Categoria não encontrada.");

        // Validar se já existe outro com mesmo nome
        var existe = _context.CategoriaAux
            .Any(u => u.Nome == request.Nome && u.Id != id);
        if (existe)
            throw new InvalidOperationException("Já existe uma categoria com este nome.");

        categoria.Nome = request.Nome;
        _context.SaveChanges();
    }

    public void DeletarCategoria(int id)
    {
        var categoria = _context.CategoriaAux.Find(id);
        if (categoria == null)
            throw new InvalidOperationException("Categoria não encontrada.");

        _context.CategoriaAux.Remove(categoria);
        _context.SaveChanges();
    }
}