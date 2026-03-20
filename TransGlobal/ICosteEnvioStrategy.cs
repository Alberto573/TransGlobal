using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransGlobal
{
    public interface ICosteEnvioStrategy
    {
        double CalcularCoste(double precioProducto);
    }
}
