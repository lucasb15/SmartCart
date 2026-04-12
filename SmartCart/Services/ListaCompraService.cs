using Microsoft.EntityFrameworkCore;
using SmartCart.Data;
using SmartCart.DTOs.ListaCompra;
using SmartCart.DTOs.ListaCompraItem;
using SmartCart.Entities;

namespace SmartCart.Services;

public class ListaCompraService
{
    private readonly SmartCartContext _context;

    public ListaCompraService(SmartCartContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Cria uma nova lista de compras. A descrição é obrigatória. Os itens são opcionais, mas se fornecidos, devem conter um ProdutoId válido, quantidade e preço unitário previsto. O preço total previsto da lista será calculado com base nos itens fornecidos. Se algum ProdutoId não for encontrado no banco, a operação será abortada e uma exceção será lançada.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task AdicionarLista(ListaCompraRequest request)
    {
        if(string.IsNullOrEmpty(request.Descricao))
            throw new ArgumentException("A descrição da lista de compras é obrigatória.");

        var listaCompra = new ListaCompra
        {
            Descricao = request.Descricao,
            Itens = new List<ListaCompraItem>(),
            PrecoTotalPrevisto = 0,
            PrecoTotalFinal = 0
        };

        if(request.Itens != null)
        {
            var produtoIds = request.Itens.Select(i => i.ProdutoId).Distinct().ToList();

            var produtosNoBanco = await _context.Produto
                .Where(p => produtoIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            decimal valorTotalPrevisto = 0;

            foreach(var item in request.Itens)
            {
                if(!produtosNoBanco.TryGetValue(item.ProdutoId, out var produto))
                    throw new InvalidOperationException($"Produto com ID {item.ProdutoId} não encontrado.");

                var novoItem = new ListaCompraItem
                {
                    ProdutoId = item.ProdutoId,
                    Quantidade = item.Quantidade,
                    PrecoUnitarioPrevisto = item.PrecoUnitarioPrevisto,

                    NomeProduto = produto.Nome,
                    UnidadeId = produto.UnidadeId,
                    CategoriaId = produto.CategoriaId
                };

                listaCompra.Itens.Add(novoItem);
                valorTotalPrevisto += item.Quantidade * item.PrecoUnitarioPrevisto;
            }

            listaCompra.PrecoTotalPrevisto = valorTotalPrevisto;
        }

        _context.ListaCompra.Add(listaCompra);
        await _context.SaveChangesAsync();
    }

    public async Task EditarLista(int id, PutListaCompraRequest request)
    {
        var listaCompra = await _context.ListaCompra.FindAsync(id);
        if (listaCompra == null)
            throw new InvalidOperationException("Lista de compras não encontrada.");
        if(string.IsNullOrEmpty(request.Descricao))
            throw new ArgumentException("A descrição da lista de compras é obrigatória.");
        listaCompra.Descricao = request.Descricao;
        listaCompra.Status = request.Status;
        await _context.SaveChangesAsync();
    }

    public async Task DeletarLista(int id)
    {
        var listaCompra = await _context.ListaCompra.FindAsync(id);
        if (listaCompra == null)
            throw new InvalidOperationException("Lista de compras não encontrada.");
        _context.ListaCompra.Remove(listaCompra);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Lista todas as listas de compras, não incluindo os itens.
    /// </summary>
    /// <returns></returns>
    public async Task<List<ListaCompraResponse>> ListarListas()
    {
            return await _context.ListaCompra
            .AsNoTracking()
            .Select(l => new ListaCompraResponse
            {
                Id = l.Id,
                Descricao = l.Descricao,
                Status = l.Status,
                ValorTotalPrevisto = l.PrecoTotalPrevisto,
                ValorTotalRealizado = l.PrecoTotalFinal,
                DataCriacao = l.DataCriacao
            })
            .ToListAsync();
    }

    /// <summary>
    /// Lista uma lista de compras específica, incluindo os itens.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<ListaCompraResponse> ObterListaPorId(int id)
    {
        var listaCompra = await _context.ListaCompra
            .Include(l => l.Itens)
                .ThenInclude(i => i.Produto)
                    .ThenInclude(p => p.UnidadePadrao)
            .Include(l => l.Itens)
                .ThenInclude(i => i.Produto)
                    .ThenInclude(p => p.Categoria)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id);
        if (listaCompra == null)
            throw new InvalidOperationException("Lista de compras não encontrada.");
        return new ListaCompraResponse
        {
            Id = listaCompra.Id,
            Descricao = listaCompra.Descricao,
            Status = listaCompra.Status,
            ValorTotalPrevisto = listaCompra.PrecoTotalPrevisto,
            ValorTotalRealizado = listaCompra.PrecoTotalFinal,
            DataCriacao = listaCompra.DataCriacao,
            Itens = listaCompra.Itens.Select(i => new DTOs.ListaCompraItem.ListaCompraItemResponse
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                Quantidade = i.Quantidade,
                PrecoUnitarioPrevisto = i.PrecoUnitarioPrevisto,
                PrecoUnitarioPago = i.PrecoUnitarioPago,
                Comprado = i.Comprado,

                NomeProduto = i.Produto?.Nome,
                CategoriaProduto = i.Produto?.Categoria?.Nome,
                SiglaUnidade = i.Produto?.UnidadePadrao?.Abreviacao,

                StatusItem = i.Comprado ? "Comprado" : "Pendente"
            }).ToList()
        };
    }

    public async Task AdicionarItemNaLista(int listaId, ListaCompraItemRequest request)
    {
        var listaCompra = await _context.ListaCompra
        .Include(l => l.Itens)
        .FirstOrDefaultAsync(l => l.Id == listaId);

        if (listaCompra == null)
            throw new InvalidOperationException("Lista de compras não encontrada.");
        var produto = await _context.Produto.FindAsync(request.ProdutoId);
        if (produto == null)
            throw new InvalidOperationException("Produto não encontrado.");
        var novoItem = new ListaCompraItem
        {
            ProdutoId = request.ProdutoId,
            Quantidade = request.Quantidade,
            PrecoUnitarioPrevisto = request.PrecoUnitarioPrevisto,
            NomeProduto = produto.Nome,
            UnidadeId = produto.UnidadeId,
            CategoriaId = produto.CategoriaId
        };
        listaCompra.Itens.Add(novoItem);
        listaCompra.RecalcularPrecos();
        await _context.SaveChangesAsync();
    }

    public async Task EditarItemNaLista(int listaId, int itemId, PutListaCompraItem request)
    {
        var listaCompra = await _context.ListaCompra
        .Include(l => l.Itens)
        .FirstOrDefaultAsync(l => l.Id == listaId);

        if (listaCompra == null)
            throw new InvalidOperationException("Lista de compras não encontrada.");
        var item = listaCompra.Itens.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new InvalidOperationException("Item da lista de compras não encontrado.");
        item.Quantidade = request.Quantidade;
        item.PrecoUnitarioPrevisto = request.PrecoUnitarioPrevisto;
        item.PrecoUnitarioPago = request.PrecoUnitarioPago ?? 0;
        item.Comprado = request.Comprado;
        listaCompra.RecalcularPrecos();
        await _context.SaveChangesAsync();
    }

    public async Task DeletarItemNaLista(int listaId, int itemId)
    {
        var listaCompra = await _context.ListaCompra
        .Include(l => l.Itens)
        .FirstOrDefaultAsync(l => l.Id == listaId);

        if (listaCompra == null)
            throw new InvalidOperationException("Lista de compras não encontrada.");
        var item = listaCompra.Itens.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new InvalidOperationException("Item da lista de compras não encontrado.");
        listaCompra.Itens.Remove(item);

        listaCompra.RecalcularPrecos();
        await _context.SaveChangesAsync();
    }

    public async Task MarcarItemComoComprado(int listaId, int itemId, MarcarCompradoRequest request)
    {
        var listaCompra = await _context.ListaCompra
        .Include(l => l.Itens)
            .ThenInclude(i => i.Produto)
        .FirstOrDefaultAsync(l => l.Id == listaId);

        if (listaCompra == null)
            throw new InvalidOperationException("Lista de compras não encontrada.");
        var item = listaCompra.Itens.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new InvalidOperationException("Item da lista de compras não encontrado.");
        item.Comprado = true;
        item.Quantidade = request.QuantidadeComprada;
        item.PrecoUnitarioPago = request.PrecoPago;

        if(request.PrecoPago > 0)
        {
            var produto = item.Produto;
            produto.Preco = request.PrecoPago;

            _context.Entry(produto).State = EntityState.Modified;
        }

        listaCompra.RecalcularPrecos();

        _context.Update(listaCompra);
        await _context.SaveChangesAsync();
    }
}
