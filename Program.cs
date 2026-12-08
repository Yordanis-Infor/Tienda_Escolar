namespace Pedro_Feliciano
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto empanada = new Producto("P001", "Empanada", 40, 10);
            Producto jugo = new Producto("P002", "Jugo", 35, 15);
            Producto sandwich = new Producto("P003", "Sandwich", 75, 8);

            Console.WriteLine("<- CATALOGO ->");

            empanada.MostrarInformacion();
            jugo.MostrarInformacion();
            sandwich.MostrarInformacion();

            Console.Write("\nQue producto desea comprar?: ");
            string p = Console.ReadLine();

            Console.Write("\nCuantas unidades desea?: ");
            int c = Convert.ToInt32(Console.ReadLine());

            Producto seleccionado;

            switch (p.ToLower())
            {
                case "empanada":
                    seleccionado = empanada;
                    break;
                case "jugo":
                    seleccionado = jugo;
                    break;
                case "sandwich":
                    seleccionado = sandwich;
                    break;
                default:
                    Console.WriteLine("Producto no disponible.");
                    return;
            }

            seleccionado.Vender(c);

            Console.Write("\nCuantas unidades desea reabastecer?: ");
            int r = Convert.ToInt32(Console.ReadLine());

            seleccionado.Reabastecer(r);


            /*

            // Pruebas de validación de datos utilizadas

            Producto pruebaPrecio = new Producto("P004", "Pizza", -50, 10);

            Producto pruebaNombre = new Producto("P005", "", 20, 5);

            Producto pruebaVenta = new Producto("P006", "Prueba", 20, 5);
            pruebaVenta.Vender(100);
            pruebaVenta.MostrarInformacion();

            */


        }
    }
}

/*

Que diferencia hay entre la clase Producto y los objectos que creaste?

R: La clase producto es la plantilla que define como sera un producto,
mientras que los objetos son los articulo/producto que creamos con la plantilla

Que problema se evita al declarar los atributos como privados?

R: Que se pueda modificar directamente los atributos de la clase desde fuera de ella

En que otro sistema aplicarias el encapsulamiento?

R: Sistema bancario, para proteger dinero de los usuarios y evitar que cualquiera pueda modificar sus saldos

*/