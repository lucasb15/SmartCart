using Microsoft.AspNetCore.Mvc;

namespace SmartCart.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnumsController : ControllerBase
{
    [HttpGet("status-lista")]
    public IActionResult GetStatusLista()
    {
        var statusLista = Enum.GetValues(typeof(Entities.Enums.StatusLista))
            .Cast<Entities.Enums.StatusLista>()
            .Select(s => new
            {
                Name = s.ToString(),
                Value = s.GetType().GetMember(s.ToString()).FirstOrDefault()?
                    .GetCustomAttributes(false)
                    .OfType<System.ComponentModel.DescriptionAttribute>()
                    .FirstOrDefault()?.Description ?? s.ToString()
            })
            .ToList();
        return Ok(statusLista);
    }

    [HttpGet("status-item")]
    public IActionResult GetStatusItem()
    {
        var statusItem = Enum.GetValues(typeof(Entities.Enums.StatusItem))
            .Cast<Entities.Enums.StatusItem>()
            .Select(s => new
            {
                Name = s.ToString(),
                Value = s.GetType().GetMember(s.ToString()).FirstOrDefault()?
                    .GetCustomAttributes(false)
                    .OfType<System.ComponentModel.DescriptionAttribute>()
                    .FirstOrDefault()?.Description ?? s.ToString()
            })
            .ToList();
        return Ok(statusItem);
    }

}
