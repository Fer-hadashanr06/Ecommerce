using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs;

// ---------- Servicio 1 (salida) ----------
public record ProductoCatalogoDto(int Id, string Nombre, decimal Precio, int Stock, string Categoria);

// ---------- Servicio 2 (entrada y salida) ----------
// Nota Zero Trust: el DTO de entrada NO contiene precio; si el cliente envía uno, se ignora.
public record ItemPedidoRequestDto(
    [Required] int ProductoId,
    [Range(1, 1000)] int Cantidad);

public record CrearPedidoDto(
    [Required, StringLength(100)] string ClienteNombre,
    [Required, EmailAddress] string ClienteEmail,
    [Required, MinLength(1)] List<ItemPedidoRequestDto> Items);

public record PedidoConfirmadoDto(int PedidoId, DateTime Fecha, string Cliente, decimal Total, int TotalArticulos);

// ---------- Servicio 3 (salida) ----------
public record TopProductoDto(int ProductoId, string Nombre, int CantidadVendida, decimal IngresoGenerado);
public record StockCriticoDto(int ProductoId, string Nombre, int StockActual);
public record ResumenEcommerceDto(
    decimal IngresosTotales,
    int TotalPedidos,
    List<TopProductoDto> TopProductos,
    List<StockCriticoDto> AlertasStock);

// ---------- Resultado interno de la capa de servicio ----------
public record ResultadoPedido(bool Exito, int CodigoHttp, string? Error, PedidoConfirmadoDto? Pedido)
{
    public static ResultadoPedido Ok(PedidoConfirmadoDto p) => new(true, 201, null, p);
    public static ResultadoPedido Falla(int codigo, string error) => new(false, codigo, error, null);
}
