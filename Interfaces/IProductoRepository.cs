using EcommerceApi.DTOs;

namespace EcommerceApi.Interfaces;

public interface IProductoRepository
{
    Task<IEnumerable<ProductoCatalogoDto>> BuscarCatalogoAsync(
        int? categoriaId, decimal? precioMax, bool? soloDisponibles, string? termino);
}
