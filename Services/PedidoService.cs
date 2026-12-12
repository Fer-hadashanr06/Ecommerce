using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;

namespace EcommerceApi.Services;

/// <summary>
/// Lógica de negocio del checkout: valida existencia y stock, calcula precios en el servidor
/// (Zero Trust), descuenta stock y persiste todo dentro de una única transacción.
/// </summary>
public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _repo;
    private readonly ILogger<PedidoService> _logger;

    public PedidoService(IPedidoRepository repo, ILogger<PedidoService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<ResultadoPedido> ProcesarPedidoAsync(CrearPedidoDto dto)
    {
        // Si el mismo producto viene repetido en la lista, se consolida su cantidad.
        var solicitados = dto.Items
            .GroupBy(i => i.ProductoId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Cantidad));

        await using var tx = await _repo.IniciarTransaccionAsync();
        try
        {
            var productos = await _repo.ObtenerProductosPorIdsAsync(solicitados.Keys);

            // 404: algún producto no existe
            var faltantes = solicitados.Keys.Except(productos.Select(p => p.Id)).ToList();
            if (faltantes.Count > 0)
            {
                await tx.RollbackAsync();
                return ResultadoPedido.Falla(404,
                    $"Producto(s) inexistente(s): {string.Join(", ", faltantes)}.");
            }

            // 409: stock insuficiente
            foreach (var producto in productos)
            {
                var cantidad = solicitados[producto.Id];
                if (producto.Stock < cantidad)
                {
                    await tx.RollbackAsync();
                    return ResultadoPedido.Falla(409,
                        $"Stock insuficiente para '{producto.Nombre}': solicitado {cantidad}, disponible {producto.Stock}.");
                }
            }

            // Zero Trust: precios y totales se calculan con el precio de la BD.
            var pedido = new Pedido
            {
                Fecha = DateTime.UtcNow,
                ClienteNombre = dto.ClienteNombre.Trim(),
                ClienteEmail = dto.ClienteEmail.Trim()
            };

            foreach (var producto in productos)
            {
                var cantidad = solicitados[producto.Id];
                var subtotal = producto.Precio * cantidad;

                pedido.Detalles.Add(new DetallePedido
                {
                    ProductoId = producto.Id,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotal
                });

                producto.Stock -= cantidad; // descuento de inventario
            }

            pedido.Total = pedido.Detalles.Sum(d => d.Subtotal);

            _repo.AgregarPedido(pedido);
            await _repo.GuardarCambiosAsync();
            await tx.CommitAsync();

            return ResultadoPedido.Ok(new PedidoConfirmadoDto(
                pedido.Id, pedido.Fecha, pedido.ClienteNombre, pedido.Total,
                pedido.Detalles.Sum(d => d.Cantidad)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error procesando el pedido; se revierte la transacción.");
            await tx.RollbackAsync();
            throw;
        }
    }
}
