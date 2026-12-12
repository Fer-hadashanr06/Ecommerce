using EcommerceApi.Data;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositories;

public class ReporteRepository : IReporteRepository
{
    private const int UmbralStockCritico = 5;
    private const int TopN = 3;

    private readonly ApplicationDbContext _context;
    public ReporteRepository(ApplicationDbContext context) => _context = context;

    public async Task<ResumenEcommerceDto> ObtenerResumenAnaliticoAsync()
    {
        // 1) Agregaciones globales (SUM y COUNT ejecutados en PostgreSQL)
        var ingresosTotales = await _context.Pedidos.AsNoTracking()
            .SumAsync(p => (decimal?)p.Total) ?? 0m;

        var totalPedidos = await _context.Pedidos.AsNoTracking().CountAsync();

        // 2) Top 3 de productos más vendidos (GROUP BY + SUM + ORDER BY + LIMIT en SQL)
        var topProductos = await _context.DetallesPedido.AsNoTracking()
            .GroupBy(d => new { d.ProductoId, d.Producto.Nombre })
            .OrderByDescending(g => g.Sum(x => x.Cantidad))
            .ThenBy(g => g.Key.Nombre)
            .Take(TopN)
            .Select(g => new TopProductoDto(
                g.Key.ProductoId,
                g.Key.Nombre,
                g.Sum(x => x.Cantidad),
                g.Sum(x => x.Subtotal)))
            .ToListAsync();

        // 3) Alertas de stock crítico (<= 5 unidades)
        var alertas = await _context.Productos.AsNoTracking()
            .Where(p => p.Stock <= UmbralStockCritico)
            .OrderBy(p => p.Stock).ThenBy(p => p.Nombre)
            .Select(p => new StockCriticoDto(p.Id, p.Nombre, p.Stock))
            .ToListAsync();

        return new ResumenEcommerceDto(ingresosTotales, totalPedidos, topProductos, alertas);
    }
}
