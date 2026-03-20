using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransGlobal
{
    public class EnvioExpressStrategy : ICosteEnvioStrategy
    {
        public double CalcularCoste(double precioProducto)
        {
            return 12.0;
        }
    }
}
