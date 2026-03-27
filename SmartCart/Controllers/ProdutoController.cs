using Microsoft.AspNetCore.Mvc;
using SmartCart.Services;

namespace SmartCart.Controllers;

[ApiController]
[Route("produto")]
public class ProdutoController : ControllerBase
{
    private readonly ProdutoService _produtoService;

    public ProdutoController(ProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    [HttpGet]
    public async Task<IActionResult> ListarProdutos([FromQuery] int? categoriaId = null)
    {
        try
        {
            var produtos = await _produtoService.ListarProdutos(categoriaId);
            return Ok(produtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao listar produtos.", details = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AdicionarProduto([FromBody] DTOs.Produto.ProdutoRequest request)
    {
        try
        {
            await _produtoService.AdicionarProduto(request);
            return StatusCode(201, new { message = "Produto adicionado com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao criar produto.", details = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> EditarProduto(int id, [FromBody] DTOs.Produto.ProdutoRequest request)
    {
        try
        {
            await _produtoService.EditarProduto(id, request);
            return Ok(new { message = "Produto editado com sucesso." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao editar produto.", details = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarProduto(int id)
    {
        try
        {
            await _produtoService.DeletarProduto(id);
            return Ok(new { message = "Produto deletado com sucesso." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao deletar produto.", details = ex.Message });
        }
    }
}
