using EcommerceApi.Data;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace EcommerceApi.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly ApplicationDbContext _context;
    public PedidoRepository(ApplicationDbContext context) => _context = context;

    public Task<IDbContextTransaction> IniciarTransaccionAsync()
        => _context.Database.BeginTransactionAsync();

    public Task<List<Producto>> ObtenerProductosPorIdsAsync(IEnumerable<int> ids)
    {
        var lista = ids.Distinct().ToList();
        // Con tracking: se modificará Stock y EF generará el UPDATE.
        return _context.Productos.Where(p => lista.Contains(p.Id)).ToListAsync();
    }

    public void AgregarPedido(Pedido pedido) => _context.Pedidos.Add(pedido);

    public Task GuardarCambiosAsync() => _context.SaveChangesAsync();
}
