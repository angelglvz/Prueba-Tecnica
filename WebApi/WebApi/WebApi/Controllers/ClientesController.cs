using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _svc;

    public ClientesController(ClienteService svc)
    {
        _svc = svc;
    }

    // GET /clientes
    [HttpGet]
    public IActionResult GetAll() => Ok(_svc.GetAll());

    // GET /clientes/{dni}
    [HttpGet("{dni}")]
    public IActionResult GetByDni(string dni)
    {
        var cliente = _svc.GetByDni(dni);
        return cliente is not null ? Ok(cliente) : NotFound();
    }

    // POST /clientes
    [HttpPost]
    public IActionResult Add([FromBody] Cliente cliente)
    {
        var errors = Validate(cliente);
        if (errors.Count > 0)
            return BadRequest(new { errors });

        var added = _svc.Add(cliente);
        return added
          ? CreatedAtAction(nameof(GetByDni), new { dni = cliente.Dni }, cliente)
          : BadRequest(new { errors = new[] { "El DNI ya existe." } });
    }

    // DELETE /clientes/{dni}
    [HttpDelete("{dni}")]
    public IActionResult Delete(string dni)
    {
        var deleted = _svc.Delete(dni);
        return deleted ? NoContent() : NotFound();
    }

    private static List<string> Validate(Cliente c)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(c.Dni))
            errors.Add("El DNI no puede estar vacío.");

        if (!DateTime.TryParseExact(c.FechaNacimiento, "yyyy-MM-dd",
              null, System.Globalization.DateTimeStyles.None, out _))
            errors.Add("FechaNacimiento debe tener formato yyyy-MM-dd.");

        if (!Regex.IsMatch(c.Email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            errors.Add("Email no válido.");

        if (!Regex.IsMatch(c.Telefono ?? "", @"^\+?[\d\s\-]{7,15}$"))
            errors.Add("Teléfono no válido.");

        return errors;
    }
}