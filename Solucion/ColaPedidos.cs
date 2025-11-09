using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion
{
    public class ColaPedidos
    {
        public Nodo Frente;
        public Nodo Final;

        public void Encolar(Nodo p)
        {
            p.Siguiente = null;
            if (Frente == null)
            {
                Frente = p;
                Final = p;
            }
            else
            {
                Final.Siguiente = p;
                Final = p;
            }
        }

        public void Mostrar()
        {
            if (Frente == null)
            {
                Console.WriteLine("No hay pedidos.");
                return;
            }
            Nodo actual = Frente;
            while (actual != null)
            {
                string fecha = string.IsNullOrEmpty(actual.FechaEntrega) ? "-" : actual.FechaEntrega;
                Console.WriteLine("Cliente: " + actual.Nombre + " | Teléfono: " + actual.Telefono + " | Producto: " + actual.Codigo + " | Cantidad: " + actual.Cantidad + " | Tipo: " + actual.Tipo + " | Fecha: " + fecha + " | Total: S/" + actual.Precio);
                actual = actual.Siguiente;
            }
        }

        public void MostrarDelivery()
        {
            if (Frente == null)
            {
                Console.WriteLine("No hay pedidos de delivery.");
                return;
            }
            Nodo actual = Frente;
            while (actual != null)
            {
                if (actual.Tipo == "Delivery")
                {
                    Console.WriteLine("Cliente: " + actual.Nombre + " | Teléfono: " + actual.Telefono + " | Producto: " + actual.Codigo + " | Cantidad: " + actual.Cantidad + " | Fecha de entrega: " + actual.FechaEntrega + " | Total: S/" + actual.Precio);
                }
                actual = actual.Siguiente;
            }
        }
    }
}
