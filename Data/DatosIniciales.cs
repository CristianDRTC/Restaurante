using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Restaurante.Models;

namespace Restaurante.Data;

/// <summary>
/// Inserta mesas, platos y un administrador inicial solo cuando la base de datos está vacía.
/// Se llama al iniciar la aplicación y también al abrir las vistas principales.
/// </summary>
public static class DatosIniciales
{
    public static async Task AsegurarDatosBasicosAsync(RestauranteContext context)
    {
        await AsegurarMesasAsync(context);
        await AsegurarCartaAsync(context);
        await AsegurarAdminAsync(context);
    }

    private static async Task AsegurarMesasAsync(RestauranteContext context)
    {
        if (await context.Mesas.AnyAsync())
            return;

        context.Mesas.AddRange(
            new Mesa { Numero = 1, Capacidad = 2, Estado = "Disponible" },
            new Mesa { Numero = 2, Capacidad = 4, Estado = "Disponible" },
            new Mesa { Numero = 3, Capacidad = 4, Estado = "Reservada" },
            new Mesa { Numero = 4, Capacidad = 6, Estado = "Disponible" },
            new Mesa { Numero = 5, Capacidad = 2, Estado = "Disponible" },
            new Mesa { Numero = 6, Capacidad = 8, Estado = "Disponible" }
        );

        await context.SaveChangesAsync();
    }

    private static async Task AsegurarCartaAsync(RestauranteContext context)
    {
        // Buscamos o creamos las categorías principales.
        var entradas = await context.Categorias.FirstOrDefaultAsync(c => c.Nombre == "Entradas");
        if (entradas is null)
        {
            entradas = new Categoria { Nombre = "Entradas", Descripcion = "Para abrir el apetito", Activo = true };
            context.Categorias.Add(entradas);
        }

        var fuertes = await context.Categorias.FirstOrDefaultAsync(c => c.Nombre == "Platos Fuertes");
        if (fuertes is null)
        {
            fuertes = new Categoria { Nombre = "Platos Fuertes", Descripcion = "Especialidades de la casa", Activo = true };
            context.Categorias.Add(fuertes);
        }

        var bebidas = await context.Categorias.FirstOrDefaultAsync(c => c.Nombre == "Bebidas");
        if (bebidas is null)
        {
            bebidas = new Categoria { Nombre = "Bebidas", Descripcion = "Jugos y bebidas frías", Activo = true };
            context.Categorias.Add(bebidas);
        }

        await context.SaveChangesAsync();

        // Si ya hay productos, no volvemos a insertarlos.
        if (await context.Productos.AnyAsync())
            return;

        context.Productos.AddRange(
            new Producto
            {
                IdCategoria = entradas.IdCategoria,
                Nombre = "Empanadas de la casa",
                Descripcion = "Crujientes, rellenas de carne y papa, con ají artesanal (x4)",
                Precio = 14000,
                Disponible = true
            },
            new Producto
            {
                IdCategoria = entradas.IdCategoria,
                Nombre = "Croquetas de yuca",
                Descripcion = "Con queso costeño y salsa de la casa (x5)",
                Precio = 12000,
                Disponible = true
            },
            new Producto
            {
                IdCategoria = fuertes.IdCategoria,
                Nombre = "Pechuga a la plancha",
                Descripcion = "Con arroz cremoso, vegetales y ensalada fresca",
                Precio = 32000,
                Disponible = true
            },
            new Producto
            {
                IdCategoria = fuertes.IdCategoria,
                Nombre = "Lomo en salsa de pimienta",
                Descripcion = "Acompañado de papas rústicas y ensalada",
                Precio = 44000,
                Disponible = true
            },
            new Producto
            {
                IdCategoria = fuertes.IdCategoria,
                Nombre = "Costillas a la brasa",
                Descripcion = "Glaseadas con panela y especias, con papas al romero",
                Precio = 38000,
                Disponible = true
            },
            new Producto
            {
                IdCategoria = bebidas.IdCategoria,
                Nombre = "Limonada de hierbabuena",
                Descripcion = "Natural, recién preparada y bien fría",
                Precio = 9500,
                Disponible = true
            },
            new Producto
            {
                IdCategoria = bebidas.IdCategoria,
                Nombre = "Jugo de maracuyá",
                Descripcion = "Con un toque de limón y hielo",
                Precio = 8500,
                Disponible = true
            }
        );

        await context.SaveChangesAsync();
    }

    private static async Task AsegurarAdminAsync(RestauranteContext context)
    {
        // Si ya existe un administrador, no creamos otro.
        if (await context.Usuarios.AnyAsync(u => u.Rol == "Admin"))
            return;

        // Evitamos chocar con el índice único si alguien ya usó el nombre "admin".
        if (await context.Usuarios.AnyAsync(u => u.NombreUsuario == "admin"))
            return;

        var admin = new Usuario
        {
            NombreUsuario = "admin",
            Rol = "Admin",
            Activo = true
        };

        var hasher = new PasswordHasher<Usuario>();
        admin.Clave = hasher.HashPassword(admin, "Admin2026");

        context.Usuarios.Add(admin);
        await context.SaveChangesAsync();
    }
}
