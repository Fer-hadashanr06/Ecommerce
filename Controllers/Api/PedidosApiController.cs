using Microsoft.AspNetCore.Mvc;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/pedidos")]
public class PedidosApiController : ControllerBase
{
    private readonly IPedidoService _service;
    public PedidosApiController(IPedidoService service) => _service = service;

    /// <summary>SERVICIO 2: checkout transaccional (201 / 400 / 404 / 409).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PedidoConfirmadoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] CrearPedidoDto dto)
    {
        // [ApiController] ya devuelve 400 automático si el ModelState es inválido;
        // se deja la verificación explícita por claridad.
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var resultado = await _service.ProcesarPedidoAsync(dto);

        return resultado.CodigoHttp switch
        {
            201 => Created($"/api/pedidos/{resultado.Pedido!.PedidoId}", resultado.Pedido),
            404 => NotFound(new { mensaje = resultado.Error }),
            409 => Conflict(new { mensaje = resultado.Error }),
            _ => BadRequest(new { mensaje = resultado.Error })
        };
    }
}
