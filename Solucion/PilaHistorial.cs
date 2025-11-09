using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion
{
    public class PilaHistorial
    {
        public Nodo Tope;

        public void Apilar(string info)
        {
            Nodo nuevo = new Nodo();
            nuevo.Nombre = info;
            nuevo.Siguiente = Tope;
            Tope = nuevo;
        }

        public void Mostrar()
        {
            if (Tope == null)
            {
                Console.WriteLine("No hay historial.");
                return;
            }
            Nodo actual = Tope;
            while (actual != null)
            {
                Console.WriteLine(actual.Nombre);
                actual = actual.Siguiente;
            }
        }
    }
}
