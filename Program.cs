const string NombreComercio = "KIOSCO EL RECREO";

Console.WriteLine($"=== {NombreComercio} ===");
Console.Write("Nombre del cajero: ");
string nombreCajero = Console.ReadLine();

Console.WriteLine($"Bienvenido/a, {nombreCajero}. Caja abierta.");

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

            const decimal DescuentoAlto = 0.10m;
            const decimal DescuentoMedio = 0.05m;

            decimal porcentajeDescuento;

            if (totalVenta > 50000)
            {
                porcentajeDescuento = DescuentoAlto;
            }
            else if (totalVenta > 20000)
            {
                porcentajeDescuento = DescuentoMedio;
            }
            else
            {
                porcentajeDescuento = 0;
            }

            decimal montoDescuento = totalVenta * porcentajeDescuento;
            decimal totalConDescuento = totalVenta - montoDescuento;

            const decimal DescuentoEfectivo = 0.10m;
            const decimal RecargoCredito = 0.15m;

            decimal montoDescuentoPago = 0;   
            decimal montoRecargo = 0;

            bool medioPagoValido = false;

            do
            {
                Console.WriteLine();
                Console.WriteLine("Medio de pago:");
                Console.WriteLine("1 - Efectivo");
                Console.WriteLine("2 - Débito");
                Console.WriteLine("3 - Crédito");
                Console.Write("Opción: ");
                string opcionPago = Console.ReadLine();

                switch (opcionPago)
                {
                    case "1":
                        montoDescuentoPago = totalConDescuento * DescuentoEfectivo;
                        totalConDescuento -= montoDescuentoPago;
                        medioPagoValido = true;
                        break;

                    case "2":
                        medioPagoValido = true;
                        break;

                    case "3":
                        montoRecargo = totalConDescuento * RecargoCredito;
                        totalConDescuento += montoRecargo;
                        medioPagoValido = true;
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
            while (!medioPagoValido);

            decimal descuentoTotal = montoDescuento + montoDescuentoPago;

            Console.WriteLine();
            for (int i = 0; i < 30; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();

            Console.WriteLine($"       {NombreComercio}");

            for (int i = 0; i < 30; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();

            Console.WriteLine($"Cajero: {nombreCajero}");
            Console.WriteLine($"Productos: {cantidadProductos}");
            Console.WriteLine($"Subtotal: {totalVenta}");
            Console.WriteLine($"Descuento: {descuentoTotal}");
            Console.WriteLine($"Recargo: {montoRecargo}");

            for (int i = 0; i < 30; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();

            Console.WriteLine($"TOTAL: {totalConDescuento}");

            for (int i = 0; i < 30; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();
            break;

        default:
            Console.WriteLine("Opción inválida.");
            break;
    }
}
while (!ventaCerrada);

Console.ReadLine();