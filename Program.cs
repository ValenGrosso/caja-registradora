const string NombreComercio = "KIOSCO EL RECREO";

Console.WriteLine($"=== {NombreComercio} ===");
Console.Write("Nombre del cajero: ");
string nombreCajero = Console.ReadLine();

Console.WriteLine($"Bienvenido/a, {nombreCajero}. Caja abierta.");

Console.Write("Nombre del producto: ");
string nombreProducto = Console.ReadLine();

Console.Write("Precio del producto: ");
decimal precioProducto = decimal.Parse(Console.ReadLine()); // Parse convierte el string a decimal

Console.WriteLine($"Producto cargado: {nombreProducto} - ${precioProducto}");

Console.ReadLine();