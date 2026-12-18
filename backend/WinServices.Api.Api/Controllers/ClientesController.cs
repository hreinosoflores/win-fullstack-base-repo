using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WinServices.Api.Application.DTOs;
using WinServices.Api.Application.Interfaces;
using WinServices.Api.Infrastructure.Http;

namespace WinServices.Api.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/clientes")]
[ApiVersion(1.0)]
public sealed class ClientesController : ControllerBase
{
    private readonly IClientesService _service;

    public ClientesController(IClientesService service)
    {
        _service = service;
    }

    /// <summary>
    /// Búsqueda en memoria.
    /// GET /api/v1/clientes/buscar?q={termino}&limit={limit}
    /// </summary>
    [HttpGet("buscar")]
    public async Task<IActionResult> Search([FromQuery] string q, [FromQuery] int limit, CancellationToken cancellationToken)
    {
        if (q.Length < 3)
        {
            return BadRequest();
        }

        var clientes = await _service.BuscarAsync(q, limit, cancellationToken);
        return Ok(clientes);
    }

}
