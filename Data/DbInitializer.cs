using MiApiSwagger.Models;

namespace MiApiSwagger.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Crear la base de datos si no existe
            context.Database.EnsureCreated();

            // Si ya hay datos, salir
            if (context.Categorias.Any())
            {
                return;
            }

            // Seed de Categorías
            var categorias = new Categoria[]
            {
                new Categoria
                {
                    Nombre = "Electrónicos",
                    Descripcion = "Dispositivos y gadgets electrónicos",
                    FechaCreacion = DateTime.Now
                },
                new Categoria
                {
                    Nombre = "Ropa",
                    Descripcion = "Prendas de vestir para todas las edades",
                    FechaCreacion = DateTime.Now
                },
                new Categoria
                {
                    Nombre = "Alimentos",
                    Descripcion = "Productos alimenticios y bebidas",
                    FechaCreacion = DateTime.Now
                },
                new Categoria
                {
                    Nombre = "Libros",
                    Descripcion = "Literatura y material educativo",
                    FechaCreacion = DateTime.Now
                }
            };

            context.Categorias.AddRange(categorias);
            context.SaveChanges();

            // Seed de Productos
            var productos = new Producto[]
            {
                new Producto
                {
                    Nombre = "Laptop Dell XPS 15",
                    Descripcion = "Laptop de alto rendimiento con procesador Intel i7",
                    Precio = 1299.99m,
                    Stock = 15,
                    CategoriaId = 1,
                    Activo = true,
                    FechaCreacion = DateTime.Now
                },
                new Producto
                {
                    Nombre = "iPhone 14 Pro",
                    Descripcion = "Smartphone Apple con cámara de 48MP",
                    Precio = 999.99m,
                    Stock = 25,
                    CategoriaId = 1,
                    Activo = true,
                    FechaCreacion = DateTime.Now
                },
                new Producto
                {
                    Nombre = "Camiseta Nike Deportiva",
                    Descripcion = "Camiseta transpirable para deportes",
                    Precio = 29.99m,
                    Stock = 100,
                    CategoriaId = 2,
                    Activo = true,
                    FechaCreacion = DateTime.Now
                },
                new Producto
                {
                    Nombre = "Jeans Levi's 501",
                    Descripcion = "Jeans clásicos de mezclilla",
                    Precio = 59.99m,
                    Stock = 50,
                    CategoriaId = 2,
                    Activo = true,
                    FechaCreacion = DateTime.Now
                },
                new Producto
                {
                    Nombre = "Café Orgánico Premium",
                    Descripcion = "Café grano 100% arábica 1kg",
                    Precio = 15.99m,
                    Stock = 200,
                    CategoriaId = 3,
                    Activo = true,
                    FechaCreacion = DateTime.Now
                },
                new Producto
                {
                    Nombre = "El Quijote de la Mancha",
                    Descripcion = "Edición especial ilustrada",
                    Precio = 24.99m,
                    Stock = 30,
                    CategoriaId = 4,
                    Activo = true,
                    FechaCreacion = DateTime.Now
                }
            };

            context.Productos.AddRange(productos);
            context.SaveChanges();
        }
    }
}