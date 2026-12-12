using Microsoft.AspNetCore.Mvc;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/reportes")]
public class ReportesApiController : ControllerBase
{
    private readonly IReporteRepository _repo;
    public ReportesApiController(IReporteRepository repo) => _repo = repo;

    /// <summary>SERVICIO 3: analítica de ventas e inventario crítico (solo lectura).</summary>
    [HttpGet("resumen-ecommerce")]
    [ProducesResponseType(typeof(ResumenEcommerceDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ResumenEcommerce()
        => Ok(await _repo.ObtenerResumenAnaliticoAsync());
}
