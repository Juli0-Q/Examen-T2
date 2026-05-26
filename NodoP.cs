using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class NodoP
    {
        public Empleado valor;
        public NodoP Izqu;
        public NodoP Dere;

        public NodoP(Empleado valor)
        {
            this.valor = valor;
            Izqu = null;
            Dere = null;
        }
    }
}
