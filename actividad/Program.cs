using System;
using System.Linq;




var productos = Producto.ListaProductos();


void Separador()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("-----------------------");
    Console.WriteLine();



}

// Los 3 productos más caros
var tresCaros = productos
    .OrderByDescending(p => p.Precio).Take(3);

Console.WriteLine("Los 3 productos más caros:");
foreach (var p in tresCaros)
    Console.WriteLine($"{p.Nombre} - ${p.Precio}");
Console.WriteLine();

Separador();

// Cuántos productos cuestan menos de 500
var menosDe500 = productos.Count(p => p.Precio < 500);
Console.WriteLine($"Productos con precio menor a 500: {menosDe500}");
Console.WriteLine();

// Productos con stock > 20, ordenados alfabéticamente
var stockMayor20 = productos
    .Where(p => p.Stock > 20)
    .OrderBy(p => p.Nombre);

Console.WriteLine("Productos con stock mayor a 20 (ordenados alfabéticamente):");
foreach (var p in stockMayor20)
    Console.WriteLine($"{p.Nombre} - Stock: {p.Stock}");
Console.WriteLine();

Separador();

//Calcular el stock total por categoría usando GroupBy
var stockPorCategoria = productos
    .GroupBy(p => p.Categoria)
    .Select(g => new
    {
        Categoria = g.Key,
        TotalStock = g.Sum(p => p.Stock)
    });

Console.WriteLine("Stock total por categoría:");
foreach (var g in stockPorCategoria)
    Console.WriteLine($"{g.Categoria}: {g.TotalStock}");
Console.WriteLine();

Separador();

// Productos cuyo nombre empieza por 'C'
var empiezanConC = productos
    .Where(p => p.Nombre.StartsWith("C", StringComparison.OrdinalIgnoreCase));

Console.WriteLine("Productos cuyo nombre empieza por 'C':");
foreach (var p in empiezanConC)
    Console.WriteLine($"{p.Nombre} - ${p.Precio}");
Console.WriteLine();

Separador();

// Consulta tipo SQL: productos de la categoría 'Decoración'
var decoracion =
    from p in productos
    where p.Categoria == "Decoración"
    select p;

Console.WriteLine("Productos de la categoría 'Decoración':");
foreach (var p in decoracion)
    Console.WriteLine($"{p.Nombre} - ${p.Precio}");

Separador();
