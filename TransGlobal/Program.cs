using TransGlobal;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Pedido pedido = new Pedido(100.0);

        Console.WriteLine("=== Envío Estándar ===");
        pedido.SetEstrategia(new EnvioEstandarStrategy());
        pedido.MostrarTotal();

        Console.WriteLine("=== Envío Internacional ===");
        pedido.SetEstrategia(new EnvioInternacionalStrategy());
        pedido.MostrarTotal();

        Console.WriteLine("=== Recogida en Tienda ===");
        pedido.SetEstrategia(new RecogidaTiendaStrategy());
        pedido.MostrarTotal();
    }
}
