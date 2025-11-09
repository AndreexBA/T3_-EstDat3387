using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solucion;

namespace T3__EstDat3387
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tienda tienda = new Tienda();
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("===== TIENDA DE ROPA =====");
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Mostrar inventario");
                Console.WriteLine("3. Realizar venta");
                Console.WriteLine("4. Registrar pedido");
                Console.WriteLine("5. Mostrar pedidos");
                Console.WriteLine("6. Mostrar deliverys");
                Console.WriteLine("7. Salir");
                Console.Write("Opción: ");
                opcion = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (opcion)
                {
                    case 1: tienda.RegistrarProducto(); break;
                    case 2: tienda.MostrarInventario(); break;
                    case 3: tienda.RealizarVenta(); break;
                    case 4: tienda.RegistrarPedido(); break;
                    case 5: tienda.MostrarPedidos(); break;
                    case 6: tienda.MostrarDeliverys(); break;
                    case 7: Console.WriteLine("Saliendo..."); break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                if (opcion != 7)
                {
                    Console.WriteLine("\nPresiona una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 7);
        }
    } 
}
