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

    public void AdicionarUnidade(UnidadeRequest request)
    {
        // Validar se já existe
        var existe = _context.UnidadeAux.Any(u => u.Nome == request.Nome);
        if (existe)
            throw new InvalidOperationException("Já existe uma unidade com este nome.");

        var unidade = new UnidadeAux
        {
            Nome = request.Nome,
            Abreviacao = request.Abreviacao
        };

        _context.UnidadeAux.Add(unidade);
        _context.SaveChanges();
    }

    public List<UnidadeResponse> ListarUnidades()
    {
        return _context.UnidadeAux
            .AsNoTracking()
            .Select(u => new UnidadeResponse
            {
                Id = u.Id,
                Nome = u.Nome,
                Abreviacao = u.Abreviacao
            })
            .ToList();
    }

    public void EditarUnidade(int id, UnidadeRequest request)
    {
        var unidade = _context.UnidadeAux.Find(id);
        if (unidade == null)
            throw new InvalidOperationException("Unidade não encontrada.");

        // Validar se já existe outro com mesmo nome
        var existe = _context.UnidadeAux
            .Any(u => u.Nome == request.Nome && u.Id != id);
        if (existe)
            throw new InvalidOperationException("Já existe uma unidade com este nome.");

        unidade.Nome = request.Nome;
        unidade.Abreviacao = request.Abreviacao;
        _context.SaveChanges();
    }

    public void DeletarUnidade(int id)
    {
        var unidade = _context.UnidadeAux.Find(id);
        if (unidade == null)
            throw new InvalidOperationException("Unidade não encontrada.");

        _context.UnidadeAux.Remove(unidade);
        _context.SaveChanges();
    }
}
