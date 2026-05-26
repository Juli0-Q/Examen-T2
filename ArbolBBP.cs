using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class ArbolBBP
    {
        NodoP Primero = null;
        public void Agregar(Empleado valor)
        {
            NodoP nuevo = new NodoP(valor);
            if (Primero == null) Primero = nuevo;
            
            else AgregarRecursiva(Primero, nuevo);
            
        }
        public void AgregarRecursiva(NodoP Actual, NodoP nuevo)
        {
            if (nuevo.valor.Codigo < Actual.valor.Codigo)
            {
                if (Actual.Izqu == null) Actual.Izqu = nuevo;
                
                else AgregarRecursiva(Actual.Izqu, nuevo);
            }
            else
            {
                if (Actual.Dere == null) Actual.Dere = nuevo;
                
                else AgregarRecursiva(Actual.Dere, nuevo);
                
            }
        }

        public void MuestraInCodigo()
        {
            MuestraInCodigoRecursiva(Primero);
        }

        public void MuestraInCodigoRecursiva(NodoP primero)
        {
            if (primero != null)
            {
                MuestraInCodigoRecursiva(primero.Izqu);
                Console.WriteLine($"Codigo: {primero.valor.Codigo}");
                MuestraInCodigoRecursiva(primero.Dere);
            }
        }

        public void MuestraPosAntiguedad()
        {
            MuestraPosAntiguedadRecursiva(Primero);
        }

        public void MuestraPosAntiguedadRecursiva(NodoP primero)
        {
            if (primero != null)
            {        
                MuestraPosAntiguedadRecursiva(primero.Izqu);
                MuestraPosAntiguedadRecursiva(primero.Dere);
                Console.WriteLine($"Antiguedad: {primero.valor.Antiguedad}");
            }
        }

        public int MayoresA(int antiguedad)
        {
            return MayoresA(Primero);
        }
        public int MayoresA(NodoP primero)
        {
            if (primero == null) return 0;
            int cantidad = 0;
            if (primero.valor.Antiguedad != 0) 
             cantidad++;
             cantidad += MayoresA(primero.Izqu);
             cantidad += MayoresA(primero.Dere);
            return cantidad;
        }

        public Empleado PenultimoEmpleado()
        {
            return PenultimoRecursiva(Primero);
        }

        public Empleado PenultimoRecursiva(NodoP primero)
        {
            if (primero == null) return null;
            if (primero.Dere != null && primero.Dere.Dere == null)
            {
                return primero.valor;
            }
            Empleado resultado = PenultimoRecursiva(primero.Dere);
            if (resultado != null) return resultado;
            return PenultimoRecursiva(primero.Izqu);
        }

    }
}
