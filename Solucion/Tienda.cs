using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion
{
    public class Tienda
    {
        public ArbolProductos inventario = new ArbolProductos();
        public ColaPedidos pedidos = new ColaPedidos();
        public ColaPedidos deliveryCola = new ColaPedidos();
        public PilaHistorial historial = new PilaHistorial();

        public void RegistrarProducto()
        {
            Nodo p = new Nodo();
            Console.Write("Código del producto: ");
            int codigo = int.Parse(Console.ReadLine());

            Nodo existente = inventario.Buscar(inventario.Raiz, codigo);
            if (existente != null)
            {
                Console.WriteLine("¡Este código de producto ya existe!");
                return; 
            }

            p.Codigo = codigo;
            Console.Write("Nombre del producto: ");
            p.Nombre = Console.ReadLine();
            Console.Write("Cantidad: ");
            p.Cantidad = int.Parse(Console.ReadLine());
            Console.Write("Precio: ");
            p.Precio = double.Parse(Console.ReadLine());

            inventario.Agregar(p);
            Console.WriteLine("Producto registrado correctamente.");
        }

        public void MostrarInventario()
        {
            Console.WriteLine("=== Inventario Actual ===");
            inventario.Mostrar(inventario.Raiz);
        }

        public void RealizarVenta()
        {
            double totalVenta = 0;
            string respuesta = "si";
            Nodo ventaProductos = null;
            Nodo ultimo = null;

            while (respuesta == "si")
            {
                Console.Write("Ingrese código del producto: ");
                int codigo = int.Parse(Console.ReadLine());
                Console.Write("Ingrese la cantidad a vender: ");
                int cantidad = int.Parse(Console.ReadLine());

                double subtotal = inventario.Vender(codigo, cantidad);

                if (subtotal != 0)
                {
                    totalVenta += subtotal;

                    Nodo nuevo = new Nodo();
                    nuevo.Codigo = codigo;
                    nuevo.Cantidad = cantidad;
                    nuevo.Precio = subtotal;

                    if (ventaProductos == null)
                    {
                        ventaProductos = nuevo;
                        ultimo = nuevo;
                    }
                    else
                    {
                        ultimo.Siguiente = nuevo;
                        ultimo = nuevo;
                    }

                    historial.Apilar("Venta: Producto " + codigo + ", Total S/" + subtotal);
                }

                Console.Write("¿Desea agregar otro producto a la venta? (si/no): ");
                respuesta = Console.ReadLine().ToLower();
            }

            if (ventaProductos != null)
            {
                Console.WriteLine("\n=== Resumen de la venta ===");
                Nodo actual = ventaProductos;
                while (actual != null)
                {
                    Nodo prod = inventario.Buscar(inventario.Raiz, actual.Codigo);
                    string nombre = prod != null ? prod.Nombre : "Producto";
                    Console.WriteLine("Producto: " + nombre + " | Cantidad: " + actual.Cantidad + " | Subtotal: S/" + actual.Precio);
                    actual = actual.Siguiente;
                }
                Console.WriteLine("TOTAL A PAGAR: S/" + totalVenta);
            }
            else
            {
                Console.WriteLine("No se realizaron ventas.");
            }
        }

        public void RegistrarPedido()
        {
            Nodo p = new Nodo();

            Console.Write("Nombre del cliente: ");
            p.Nombre = Console.ReadLine();
            Console.Write("Teléfono: ");
            p.Telefono = int.Parse(Console.ReadLine());
            Console.Write("Código del producto: ");
            p.Codigo = int.Parse(Console.ReadLine());
            Console.Write("Cantidad: ");
            p.Cantidad = int.Parse(Console.ReadLine());

            Nodo prod = inventario.Buscar(inventario.Raiz, p.Codigo);
            double subtotal = prod != null ? prod.Precio * p.Cantidad : 0;

            Console.Write("¿Desea delivery? (si/no): ");
            string respuesta = Console.ReadLine().ToLower();

            if (respuesta == "si")
            {
                p.Tipo = "Delivery";
                Console.Write("Ingrese fecha de entrega (AAAA/MM/DD): ");
                p.FechaEntrega = Console.ReadLine();
                p.Precio = subtotal + 5;
                deliveryCola.Encolar(p);
            }
            else
            {
                p.Tipo = "Recojo";
                Console.Write("Ingrese fecha de recogida en tienda (AAAA/MM/DD): ");
                p.FechaEntrega = Console.ReadLine();
                p.Precio = subtotal;
            }

            pedidos.Encolar(p);

            Console.WriteLine("\n=== Resumen del Pedido ===");
            Console.WriteLine("Cliente: " + p.Nombre);
            Console.WriteLine("Teléfono: " + p.Telefono);
            string nombreProducto = prod != null ? prod.Nombre : "Producto";
            Console.WriteLine("Producto: " + nombreProducto + " | Cantidad: " + p.Cantidad + " | Subtotal: S/" + subtotal);
            Console.WriteLine("Tipo: " + p.Tipo);
            if (p.Tipo == "Delivery")
                Console.WriteLine("Costo de delivery: S/5.00");
            Console.WriteLine("Fecha: " + p.FechaEntrega);
            Console.WriteLine("TOTAL A PAGAR: S/" + p.Precio);
        }

        public void MostrarPedidos()
        {
            Console.WriteLine("=== Pedidos de Recojo en Tienda ===");
            Nodo actual = pedidos.Frente;
            while (actual != null)
            {
                if (actual.Tipo == "Recojo")
                {
                    Console.WriteLine("Cliente: " + actual.Nombre + " | Teléfono: " + actual.Telefono + " | Producto: " + actual.Codigo + " | Cantidad: " + actual.Cantidad + " | Fecha de recogida: " + actual.FechaEntrega + " | Total: S/" + actual.Precio);
                }
                actual = actual.Siguiente;
            }
        }

        public void MostrarDeliverys()
        {
            Console.WriteLine("=== Pedidos de Delivery ===");
            Nodo actual = deliveryCola.Frente;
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

