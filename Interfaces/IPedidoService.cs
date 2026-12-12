using EcommerceApi.DTOs;

namespace EcommerceApi.Interfaces;

public interface IPedidoService
{
    Task<ResultadoPedido> ProcesarPedidoAsync(CrearPedidoDto dto);
}
