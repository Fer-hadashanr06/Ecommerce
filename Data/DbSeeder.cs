using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Data;

/// <summary>Datos iniciales (tienda de electrónica) para poder probar los 3 servicios.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Categorias.AnyAsync()) return;

        var laptops = new Categoria { Nombre = "Laptops" };
        var celulares = new Categoria { Nombre = "Celulares" };
        var accesorios = new Categoria { Nombre = "Accesorios" };
        var audio = new Categoria { Nombre = "Audio" };

        context.Categorias.AddRange(laptops, celulares, accesorios, audio);

        context.Productos.AddRange(
            new Producto { Nombre = "Laptop Gamer 15\"", Precio = 8500.00m, Stock = 10, Categoria = laptops },
            new Producto { Nombre = "Laptop Ultrabook 14\"", Precio = 6200.50m, Stock = 4, Categoria = laptops },
            new Producto { Nombre = "Smartphone Pro X", Precio = 4300.00m, Stock = 25, Categoria = celulares },
            new Producto { Nombre = "Smartphone Lite", Precio = 1800.99m, Stock = 3, Categoria = celulares },
            new Producto { Nombre = "Mouse Inalámbrico", Precio = 85.00m, Stock = 100, Categoria = accesorios },
            new Producto { Nombre = "Teclado Mecánico", Precio = 320.00m, Stock = 5, Categoria = accesorios },
            new Producto { Nombre = "Cable USB-C 1m", Precio = 25.00m, Stock = 0, Categoria = accesorios },
            new Producto { Nombre = "Audífonos Bluetooth", Precio = 450.00m, Stock = 40, Categoria = audio },
            new Producto { Nombre = "Parlante Portátil", Precio = 280.00m, Stock = 2, Categoria = audio }
        );

        await context.SaveChangesAsync();
    }
}
