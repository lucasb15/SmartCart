using Microsoft.AspNetCore.Mvc;
using SmartCart.DTOs.ListaCompra;
using SmartCart.DTOs.ListaCompraItem;

namespace SmartCart.Controllers;

[ApiController]
[Route("listaCompra")]
public class ListaCompraController : ControllerBase
{
    private readonly Services.ListaCompraService _listaCompraService;

    public ListaCompraController(Services.ListaCompraService listaCompraService)
    {
        _listaCompraService = listaCompraService;
    }

    #region Gets Listas de Compras
    [HttpGet]
    public async Task<IActionResult> ListarListas()
    {
        try
        {
            var listas = await _listaCompraService.ListarListas();
            return Ok(listas);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao listar listas de compras.", details = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterListaPorId(int id)
    {
        try
        {
            var lista = await _listaCompraService.ObterListaPorId(id);
            if (lista == null)
                return NotFound(new { message = "Lista de compras não encontrada." });
            return Ok(lista);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao obter lista de compras.", details = ex.Message });
        }
    }
    #endregion

    #region Post Lista de Compras e Itens
    [HttpPost]
    public async Task<IActionResult> AdicionarLista([FromBody] ListaCompraRequest request)
    {
        try
        {
            await _listaCompraService.AdicionarLista(request);
            return StatusCode(201, new { message = "Lista de compras criada com sucesso." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao criar lista de compras.", details = ex.Message });
        }
    }

    [HttpPost("{id}/itens")]
    public async Task<IActionResult> AdicionarItem(int id, [FromBody] ListaCompraItemRequest request)
    {
        try
        {
            await _listaCompraService.AdicionarItemNaLista(id, request);
            return StatusCode(201, new { message = "Item adicionado à lista de compras com sucesso." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao adicionar item à lista de compras.", details = ex.Message });
        }
    }
    #endregion

    #region Atualizar Lista de Compras e Itens
    [HttpPut("{id}")]
    public async Task<IActionResult> EditarLista(int id, [FromBody] PutListaCompraRequest request)
    {
        try
        {
            await _listaCompraService.EditarLista(id, request);
            return Ok(new { message = "Lista de compras atualizada com sucesso." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao atualizar lista de compras.", details = ex.Message });
        }
    }

    [HttpPut("{id}/itens/{itemId}")]
    public async Task<IActionResult> EditarItem(int id, int itemId, [FromBody] PutListaCompraItem request)
    {
        try
        {
            await _listaCompraService.EditarItemNaLista(id, itemId, request);
            return Ok(new { message = "Item da lista de compras atualizado com sucesso." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao atualizar item da lista de compras.", details = ex.Message });
        }
    }
    #endregion

    #region Marcar Item como Comprado
    [HttpPut("{listaId}/itens/{itemId}/comprar")]
    public async Task<IActionResult> MarcarItemComoComprado(int listaId, int itemId, [FromBody] MarcarCompradoRequest request)
    {
        try
        {
            await _listaCompraService.MarcarItemComoComprado(listaId, itemId, request);
            return Ok(new { message = "Item marcado como comprado com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao marcar item como comprado.", details = ex.Message });
        }
    }
    #endregion

    #region Deletar Lista de Compras e Itens
    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoverLista(int id)
    {
        try
        {
            await _listaCompraService.DeletarLista(id);
            return Ok(new { message = "Lista de compras removida com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao remover lista de compras.", details = ex.Message });
        }
    }

    [HttpDelete("{id}/itens/{itemId}")]
    public async Task<IActionResult> RemoverItem(int id, int itemId)
    {
        try
        {
            await _listaCompraService.DeletarItemNaLista(id, itemId);
            return Ok(new { message = "Item removido da lista de compras com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao remover item da lista de compras.", details = ex.Message });
        }
    }
    #endregion
}