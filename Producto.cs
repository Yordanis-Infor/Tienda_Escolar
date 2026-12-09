public class Producto
{
    private readonly int codigo;
    private string nombre;
    private decimal precio;
    private int existencia;

    public Producto(int codigo, string nombre, decimal precio, int existencia)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacio");

        if (precio < 0)
            throw new ArgumentException("El precio no puede ser menor que 0");

        if (existencia < 0)
            throw new ArgumentException("La existencia no puede ser menor que 0");

        this.codigo = codigo;
        this.nombre = nombre;
        this.precio = precio;
        this.existencia = existencia;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Codigo: {codigo}, Nombre: {nombre}, Precio: {precio}, Existencia: {existencia}");
    }

    public void Reabastecer(int cantidad)
    {
        if (cantidad <= 0)
        {
            Console.WriteLine("La cantidad a reabastecer debe ser mayor que 0");
        }
        else
        {
            existencia += cantidad;
            Console.WriteLine("Reabastecimiento realizado exitosamente");
        }
    }

    public void Vender(int cantidad)
    {
        if (cantidad <= 0)
        {
            Console.WriteLine("La cantidad a vender debe ser mayor que 0");
        }
        else if (cantidad > existencia)
        {
            Console.WriteLine("No hay suficiente existencia para realizar la venta");
        }
        else
        {
            existencia -= cantidad;
            Console.WriteLine("Venta realizada Exitosamente");
        }
    }
}
