using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class Empleado
    {
        public int Codigo;
        public string Nombre;
        public int Antiguedad;

        public Empleado(int codigo, string nombre, int antiguedad)
        {
            this.Codigo = codigo;
            this.Nombre = nombre;
            this.Antiguedad = antiguedad;
        }
    }
}
