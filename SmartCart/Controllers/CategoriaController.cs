using Microsoft.AspNetCore.Mvc;
using SmartCart.DTOs.Categoria;
using SmartCart.DTOs.Unidade;
using SmartCart.Services;

namespace SmartCart.Controllers;

[Controller]
[Route("categoria")]
public class CategoriaController : ControllerBase
{
    private readonly CategoriaService _service;

    public CategoriaController(CategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult ListarCategorias()
    {
        try
        {
            var categorias = _service.ListarCategoria();
            return Ok(categorias);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao listar categorias.", details = ex.Message });
        }
    }

    [HttpPost]
    public ActionResult CriarCategoria([FromBody] CategoriaRequest request)
    {
        try
        {
            _service.AdicionarCategoria(request);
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
    public ActionResult EditarCategoria(int id, [FromBody] CategoriaRequest request)
    {
        try
        {
            _service.EditarCategoria(id, request);
            return Ok(new { message = "Unidade editada com sucesso." });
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
    public ActionResult DeletarCategoria(int id)
    {
        try
        {
            _service.DeletarCategoria(id);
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
