public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Categoria { get; set; }
    public double Precio { get; set; }
    public int Stock { get; set; }

    public static List<Producto> ListaProductos()
    {
        return new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Laptop", Categoria = "Tecnología", Precio = 3200, Stock = 5 },
            new Producto { Id = 2, Nombre = "Mouse", Categoria = "Tecnología", Precio = 80, Stock = 50 },
            new Producto { Id = 3, Nombre = "Teclado", Categoria = "Tecnología", Precio = 150, Stock = 40 },
            new Producto { Id = 4, Nombre = "Mesa", Categoria = "Muebles", Precio = 600, Stock = 10 },
            new Producto { Id = 5, Nombre = "Silla", Categoria = "Muebles", Precio = 300, Stock = 25 },
            new Producto { Id = 6, Nombre = "Celular", Categoria = "Tecnología", Precio = 2500, Stock = 15 },
            new Producto { Id = 7, Nombre = "Cama", Categoria = "Muebles", Precio = 1800, Stock = 8 },
            new Producto { Id = 8, Nombre = "Audífonos", Categoria = "Tecnología", Precio = 250, Stock = 30 },
            new Producto { Id = 9, Nombre = "Lámpara", Categoria = "Decoración", Precio = 120, Stock = 20 },
            new Producto { Id = 10, Nombre = "Cuadro", Categoria = "Decoración", Precio = 200, Stock = 12 }
        };
    }
}