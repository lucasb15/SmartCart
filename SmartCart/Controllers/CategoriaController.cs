using Microsoft.AspNetCore.Mvc;
using SmartCart.DTOs.Categoria;
using SmartCart.DTOs.Unidade;
using SmartCart.Services;

namespace SmartCart.Controllers;

[ApiController]
[Route("categoria")]
public class CategoriaController : ControllerBase
{
    private readonly CategoriaService _service;

    public CategoriaController(CategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarCategorias()
    {
        try
        {
            var categorias = await _service.ListarCategoria();
            return Ok(categorias);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao listar categorias.", details = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CriarCategoria([FromBody] CategoriaRequest request)
    {
        try
        {
            await _service.AdicionarCategoria(request);
            return StatusCode(201, new { message = "Categoria adicionada com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao criar categoria.", details = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> EditarCategoria(int id, [FromBody] CategoriaRequest request)
    {
        try
        {
            await _service.EditarCategoria(id, request);
            return Ok(new { message = "Categoria editada com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao editar categoria.", details = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarCategoria(int id)
    {
        try
        {
            await _service.DeletarCategoria(id);
            return Ok(new { message = "Categoria deletada com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao deletar categoria.", details = ex.Message });
        }
    }
}
