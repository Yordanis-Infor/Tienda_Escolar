public class Producto
{
    private readonly string codigo;
    private string nombre;
    private double precio;
    private int existencia;

    public Producto(string codigo, string nombre, double precio, int existencia)
    {

        if (string.IsNullOrWhiteSpace(nombre) || precio <= 0 || existencia < 0)
            return;

        this.codigo = codigo;
        this.nombre = nombre;
        this.precio = precio;
        this.existencia = existencia;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Código: {codigo}, Nombre: {nombre}, Precio: {precio}, Existencia: {existencia}");
    }

    public void Vender(int cantidad)
    {
        if (cantidad > 0 && cantidad <= existencia)
        {
            existencia -= cantidad;
            Console.WriteLine($"Se vendieron {cantidad} unidades de {nombre}.");
        }
        else
        {
            Console.WriteLine("Cantidad inválida de productos.");
        }
    }

    public void Reabastecer(int cantidad)
    {
        if (cantidad > 0)
        {
            existencia += cantidad;
            Console.WriteLine($"Se agregaron {cantidad} unidades de {nombre}.");
        }
        else
        {
            Console.WriteLine("Cantidad inválida de productos.");
        }
    }
}
