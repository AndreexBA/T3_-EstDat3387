using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion
{
    public class ArbolProductos
    {
        public Nodo Raiz;
        public void Agregar(Nodo p)
        {
            p.Izquierdo = null;
            p.Derecho = null;
            if (Raiz == null)
            {
                Raiz = p;
            }
            else
            {
                Insertar(Raiz, p);
            }
        }

        private void Insertar(Nodo actual, Nodo nuevo)
        {
            if (nuevo.Codigo < actual.Codigo)
            {
                if (actual.Izquierdo == null)
                {
                    actual.Izquierdo = nuevo;
                }
                else
                {
                    Insertar(actual.Izquierdo, nuevo);
                }
            }
            else
            {
                if (actual.Derecho == null)
                {
                    actual.Derecho = nuevo;
                }
                else
                {
                    Insertar(actual.Derecho, nuevo);
                }
            }
        }

        public void Mostrar(Nodo nodo)
        {
            if (nodo == null)
            {
                return;
            }
            Mostrar(nodo.Izquierdo);
            Console.WriteLine("Código: " + nodo.Codigo + " | Nombre: " + nodo.Nombre + " | Cantidad: " + nodo.Cantidad + " | Precio: S/" + nodo.Precio);
            Mostrar(nodo.Derecho);
        }

        public Nodo Buscar(Nodo nodo, int codigo)
        {
            if (nodo == null)
            {
                return null;
            }
            if (nodo.Codigo == codigo)
            {
                return nodo;
            }
            if (codigo < nodo.Codigo)
            {
                return Buscar(nodo.Izquierdo, codigo);
            }
            else
            {
                return Buscar(nodo.Derecho, codigo);
            }
        }

        public double Vender(int codigo, int cantidad)
        {
            Nodo prod = Buscar(Raiz, codigo);
            if (prod != null)
            {
                if (prod.Cantidad >= cantidad)
                {
                    prod.Cantidad -= cantidad;
                    return cantidad * prod.Precio;
                }
                else
                {
                    Console.WriteLine("No hay suficiente stock.");
                    return 0;
                }
            }
            Console.WriteLine("Producto no encontrado.");
            return 0;
        }
    }
}
