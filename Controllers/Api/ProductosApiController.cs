using Microsoft.AspNetCore.Mvc;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/productos")]
public class ProductosApiController : ControllerBase
{
    private readonly IProductoRepository _repo;
    public ProductosApiController(IProductoRepository repo) => _repo = repo;

    /// <summary>SERVICIO 1: catálogo con filtros dinámicos opcionales.</summary>
    /// <remarks>GET /api/productos/buscar?categoriaId=1&amp;precioMax=100&amp;soloDisponibles=true&amp;termino=lap</remarks>
    [HttpGet("buscar")]
    [ProducesResponseType(typeof(IEnumerable<ProductoCatalogoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Buscar(
        [FromQuery] int? categoriaId,
        [FromQuery] decimal? precioMax,
        [FromQuery] bool? soloDisponibles,
        [FromQuery] string? termino)
    {
        var resultado = await _repo.BuscarCatalogoAsync(categoriaId, precioMax, soloDisponibles, termino);
        return Ok(resultado); // lista vacía si no hay coincidencias
    }
}
