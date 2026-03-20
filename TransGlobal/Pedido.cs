using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransGlobal
{
    public class Pedido
    {
        public double PrecioProducto { get; set; }
        private ICosteEnvioStrategy _estrategia;

        public Pedido(double precioProducto)
        {
            PrecioProducto = precioProducto;
        }

        public void SetEstrategia(ICosteEnvioStrategy estrategia)
        {
            _estrategia = estrategia;
        }

        public void MostrarTotal()
        {
            double costeEnvio = _estrategia.CalcularCoste(PrecioProducto);
            double total = PrecioProducto + costeEnvio;

            Console.WriteLine($"  Precio producto : {PrecioProducto:F2}€");
            Console.WriteLine($"  Coste de envío  : {costeEnvio:F2}€");
            Console.WriteLine($"  TOTAL           : {total:F2}€");
            Console.WriteLine();
        }
    }
}
