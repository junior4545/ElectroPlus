using System;
using System.Collections.Generic;

class Producto
{
    public string Codigo { get; set; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }

    public Producto(string codigo, string nombre, decimal precio, int cantidad)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
        Cantidad = cantidad;
    }
}

class Program
{
    static List<Producto> productos = new List<Producto>();

    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n=== Inventario ElectroPlus ===");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Listar productos");
            Console.WriteLine("3. Buscar producto por código");
            Console.WriteLine("4. Mostrar productos con cantidad 0");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgregarProducto();
                    break;
                case "2":
                    ListarProductos();
                    break;
                case "3":
                    BuscarProducto();
                    break;
                case "4":
                    MostrarSinStock();
                    break;
                case "5":
                    salir = true;
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción inválida, intente de nuevo.");
                    break;
            }
        }
    }

    static void AgregarProducto()
    {
        Console.Write("Código: ");
        string codigo = Console.ReadLine();

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        decimal precio = 0;
        while (true)
        {
            try
            {
                Console.Write("Precio: ");
                precio = decimal.Parse(Console.ReadLine());
                break;
            }
            catch
            {
                Console.WriteLine("Ingrese un número válido para el precio.");
            }
        }

        int cantidad = 0;
        while (true)
        {
            try
            {
                Console.Write("Cantidad: ");
                cantidad = int.Parse(Console.ReadLine());
                break;
            }
            catch
            {
                Console.WriteLine("Ingrese un número válido para la cantidad.");
            }
        }

        productos.Add(new Producto(codigo, nombre, precio, cantidad));
        Console.WriteLine("Producto agregado correctamente.");
    }

    static void ListarProductos()
    {
        Console.WriteLine("\n--- Lista de Productos ---");
        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        foreach (var p in productos)
        {
            Console.WriteLine($"{p.Codigo}|{p.Nombre}|{p.Precio}|{p.Cantidad}");
        }
    }

    static void BuscarProducto()
    {
        Console.Write("Ingrese el código del producto: ");
        string codigo = Console.ReadLine();

        var producto = productos.Find(p => p.Codigo == codigo);

        if (producto != null)
        {
            Console.WriteLine($"{producto.Codigo}|{producto.Nombre}|{producto.Precio}|{producto.Cantidad}");
        }
        else
        {
            Console.WriteLine("Producto no encontrado.");
        }
    }

    static void MostrarSinStock()
    {
        Console.WriteLine("\n--- Productos sin stock ---");
        bool encontrado = false;
        foreach (var p in productos)
        {
            if (p.Cantidad == 0)
            {
                Console.WriteLine($"{p.Codigo}|{p.Nombre}|{p.Precio}|{p.Cantidad}");
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No hay productos con cantidad 0.");
        }
    }
}
