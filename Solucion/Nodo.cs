using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion
{
    public class Nodo
    {
        public int Codigo;      // Código de producto
        public string Nombre;   // Nombre de producto o cliente
        public int Cantidad;    // Cantidad de producto o pedido
        public double Precio;   // Precio unitario o total
        public string Tipo;     // Tipo: Delivery / Recojo
        public int Telefono;    // Teléfono como número
        public string FechaEntrega; // Fecha en formato AAAA/MM/DD para delivery
        public Nodo Siguiente;  // Para lista, pila o cola
        public Nodo Izquierdo;  // Para árbol
        public Nodo Derecho;    // Para árbol
    }
}
