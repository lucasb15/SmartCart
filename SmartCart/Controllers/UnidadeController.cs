using Microsoft.AspNetCore.Mvc;
using SmartCart.DTOs.Unidade;
using SmartCart.Services;

namespace SmartCart.Controllers;

[ApiController]
[Route("unidade")]
public class UnidadeController : ControllerBase
{
    private readonly UnidadeService _unidadeService;

    public UnidadeController(UnidadeService unidadeService)
    {
        _unidadeService = unidadeService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(UnidadeResponse), StatusCodes.Status201Created)]
    public IActionResult AdicionarUnidade([FromBody] UnidadeRequest request)
    {
        try
        {
            _unidadeService.AdicionarUnidade(request);
            return StatusCode(201, new { message = "Unidade adicionada com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao criar unidade.", details = ex.Message });
        }
    }

    [HttpGet]
    public IActionResult ListarUnidades()
    {
        try
        {
            var unidades = _unidadeService.ListarUnidades();
            return Ok(unidades);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao listar unidades.", details = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public IActionResult EditarUnidade(int id, [FromBody] UnidadeRequest request)
    {
        try
        {
            _unidadeService.EditarUnidade(id, request);
            return Ok(new { message = "Unidade editada com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao editar unidade.", details = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public IActionResult DeletarUnidade(int id)
    {
        try
        {
            _unidadeService.DeletarUnidade(id);
            return Ok(new { message = "Unidade deletada com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao deletar unidade.", details = ex.Message });
        }
    }
}