using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransGlobal
{
    public class EnvioEstandarStrategy : ICosteEnvioStrategy
    {
        public double CalcularCoste(double precioProducto)
        {
            return 5.0;
        }
    }
}
