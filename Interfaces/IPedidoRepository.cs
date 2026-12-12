using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace EcommerceApi.Interfaces;

/// <summary>Acceso a datos del checkout. No contiene reglas de negocio (eso vive en IPedidoService).</summary>
public interface IPedidoRepository
{
    Task<IDbContextTransaction> IniciarTransaccionAsync();

    /// <summary>Devuelve los productos (con tracking, para poder descontar stock) cuyos Id estén en la lista.</summary>
    Task<List<Producto>> ObtenerProductosPorIdsAsync(IEnumerable<int> ids);

    void AgregarPedido(Pedido pedido);

    Task GuardarCambiosAsync();
}
