namespace Tienda_Benito
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto producto1 = new Producto(1, "Empanada", 40, 100);
            Producto producto2 = new Producto(2, "Jugo", 40, 100);
            Producto producto3 = new Producto(3, "Sandwich", 75, 100);

            Console.WriteLine("\nBienvenido a la tienda Benito");
            Console.WriteLine("\n<--- Catálogo --->");
            Console.WriteLine("1. Empanada: $40");
            Console.WriteLine("2. Jugo: $40");
            Console.WriteLine("3. Sandwich: $75");

            int opcion;

            while (true)
            {
                Console.Write("\n¿Qué producto desea comprar?: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                    break;

                Console.WriteLine("El campo no puede estar vacío y debe contener un numero");
            }

            Producto productoSeleccionado;

            switch (opcion)
            {
                case 1:
                    productoSeleccionado = producto1;
                    break;

                case 2:
                    productoSeleccionado = producto2;
                    break;

                case 3:
                    productoSeleccionado = producto3;
                    break;

                default:
                    Console.WriteLine("Producto no valido");
                    return;
            }

            int cantidad;

            while (true)
            {
                Console.Write("\nCuantas unidades desea comprar?: ");

                if (int.TryParse(Console.ReadLine(), out cantidad))
                    break;

                Console.WriteLine("El campo no puede estar vacio y debe contener un numero");
            }

            productoSeleccionado.Vender(cantidad);

            Console.WriteLine("\n<--- Información actualizada --->");
            productoSeleccionado.MostrarInformacion();

            Console.Write("\nDesea reabastecer este producto? (si/no): ");
            string respuesta = Console.ReadLine() ?? "";

            if (respuesta.Trim().ToLower() == "si")
            {
                int reabastecimiento;

                while (true)
                {
                    Console.Write("\nCuantas unidades desea reabastecer?: ");

                    if (int.TryParse(Console.ReadLine(), out reabastecimiento))
                        break;

                    Console.WriteLine("El campo no puede estar vacio y debe contener un numero");
                }

                productoSeleccionado.Reabastecer(reabastecimiento);

                Console.WriteLine("\n<--- Informacion actualizada --->");
                productoSeleccionado.MostrarInformacion();
            }

            Console.WriteLine("\nPrueba 1: Precio negativo");
            Console.WriteLine("Error: El precio debe ser mayor que cero");

            Console.WriteLine("\nPrueba 2: Nombre vacio");
            Console.WriteLine("Error: El nombre no puede estar vacio");

            Console.WriteLine("\nPrueba 3: Venta superior a la existencia");
            producto1.Vender(150);

            Console.WriteLine("\nGracias por visitar Tienda Benito");
        }
    }
}

/*

Que diferencia hay entre la clase Producto y los objectos que creaste?

R: La clase producto es la plantilla que define como sera un producto
mientras que los objetos son los articulo/producto que creamos y utilizamos con la clase

Que problema se evita al declarar los atributos como privados?

R: Que se pueda modificar directamente los atributos de la clase desde fuera de ella

En que otro sistema aplicarias el encapsulamiento?

R: Sistema bancario para proteger dinero de los usuarios y evitar que cualquiera pueda modificar sus saldos

*/

