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

    [HttpGet]
    public async Task<IActionResult> ListarUnidades()
    {
        try
        {
            var unidades = await _unidadeService.ListarUnidades();
            return Ok(unidades);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao listar unidades.", details = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AdicionarUnidade([FromBody] UnidadeRequest request)
    {
        try
        {
            await _unidadeService.AdicionarUnidade(request);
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

    [HttpPut("{id}")]
    public async Task<IActionResult> EditarUnidade(int id, [FromBody] UnidadeRequest request)
    {
        try
        {
            await _unidadeService.EditarUnidade(id, request);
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
    public async Task<IActionResult> DeletarUnidade(int id)
    {
        try
        {
            await _unidadeService.DeletarUnidade(id);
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