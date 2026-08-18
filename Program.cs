const string NombreComercio = "KIOSCO EL RECREO";

Console.WriteLine($"=== {NombreComercio} ===");
Console.Write("Nombre del cajero: ");
string nombreCajero = Console.ReadLine();

decimal totalVenta = 0;
int cantidadProductos = 0;
bool ventaCerrada = false;

do
{
    Console.WriteLine();
    Console.WriteLine("¿Qué desea hacer?");
    Console.WriteLine("1 - Cargar un producto");
    Console.WriteLine("2 - Cerrar la venta");
    Console.Write("Opción: ");
    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.Write("Nombre del producto: ");
            string nombreProducto = Console.ReadLine();

            Console.Write("Precio del producto: ");
            decimal precioProducto = decimal.Parse(Console.ReadLine());

            Console.WriteLine($"Producto cargado: {nombreProducto} - ${precioProducto}");

            totalVenta += precioProducto;
            cantidadProductos++;
            break;

        case "2":
            ventaCerrada = true;
            Console.WriteLine();
            Console.WriteLine($"Venta cerrada. Productos: {cantidadProductos} - Total: ${totalVenta}");
            break;

        default:
            Console.WriteLine("Opción inválida.");
            break;
    }
}
while (!ventaCerrada);

Console.ReadLine();