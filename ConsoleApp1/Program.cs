
using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static ListaInventario Inv = new ListaInventario();
        static Cola_Pila cl = new Cola_Pila();
        static PilaVentas pla = new PilaVentas();
        static Arbol arb = new Arbol();

        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.WriteLine("=== MINIMARKET: SISTEMA DE VENTAS ===");
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Mostrar inventario");
                Console.WriteLine("3. Registrar cliente en cola");
                Console.WriteLine("4. Atender cliente");
                Console.WriteLine("5. Registrar venta");
                Console.WriteLine("6. Deshacer última venta");
                Console.WriteLine("7. Mostrar pila de ventas");
                Console.WriteLine("8. Buscar producto en árbol");
                Console.WriteLine("9. Eliminar producto del árbol");
                Console.WriteLine("10. Mostrar árbol (inorden)");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                Menu(opcion);
            } while (opcion != 0); Console.ReadLine();

        }
        static void Menu(int opcion)
        {
            switch (opcion)
            {
                case 1: RegistrarProducto(); break;
                case 2: Inv.MostrarInventario(); break;
                case 3: RegistrarCliente(); break;
                case 4: AtenderCliente(); break;
                case 5: RegistrarVenta(); break;
                case 6: DeshacerVenta(); break;
                case 7: pla.Mostrar(); break;
                case 8: BuscarProductoArbol(); break;
                case 9: EliminarProductoArbol(); break;
                case 0: Console.WriteLine("Saliendo del sistema..."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        }

        static void RegistrarProducto()
        {
            Console.WriteLine("=== REGISTRAR PRODUCTO ===");
            Console.Write("Código: "); string codigo = Console.ReadLine();
            Console.Write("Nombre: "); string nombre = Console.ReadLine();
            Console.Write("Categoría: "); string categoria = Console.ReadLine();

            double precio;
            while (true)
            {
                Console.Write("Precio: ");
                if (double.TryParse(Console.ReadLine(), out precio)) break;
                Console.WriteLine("Ingrese un valor numérico válido.");
            }

            int stock;
            while (true)
            {
                Console.Write("Stock: ");
                if (int.TryParse(Console.ReadLine(), out stock)) break;
                Console.WriteLine("Ingrese un número entero válido.");
            }

            Producto p = new Producto(codigo, nombre, categoria, precio, stock);
            Inv.InsertarProducto(p);
            arb.RegistrarProducto(p);

            Console.WriteLine("Producto registrado correctamente.");
        }

        static void RegistrarCliente()
        {
            Console.WriteLine("=== REGISTRAR CLIENTE ===");
            Console.Write("DNI: "); double dni = double.Parse(Console.ReadLine());
            Console.Write("Nombre: "); string nombre = Console.ReadLine();
            Console.Write("Teléfono: "); double telefono = double.Parse(Console.ReadLine());

            Cliente c = new Cliente(dni, nombre, telefono);
            cl.Encolar(c);

            Console.WriteLine("Cliente agregado a la cola.");
        }

        static void AtenderCliente()
        {
            Cliente atendido = cl.Desencolar();
            if (atendido == null)
                Console.WriteLine("No hay clientes en espera.");
            else
                Console.WriteLine($"Cliente atendido: {atendido.Nombre}");
        }

        static void RegistrarVenta()
        {
            Console.Write("Código del producto vendido: "); string codigo = Console.ReadLine();
            Producto p = Inv.BuscarProducto(codigo);

            if (p == null)
                Console.WriteLine("Producto no encontrado.");
            else if (p.Stock <= 0)
                Console.WriteLine("No hay stock disponible.");
            else
            {
                p.Stock--;
                pla.Apilar(p);
                Console.WriteLine($"Venta registrada: {p.Nombre}. Stock restante: {p.Stock}");
            }
        }

        static void DeshacerVenta()
        {
            Producto p = pla.Desapilar();
            if (p == null)
                Console.WriteLine("No hay ventas para deshacer.");
            else
            {
                p.Stock++;
                Console.WriteLine($"Venta deshecha. Producto devuelto: {p.Nombre} (Stock: {p.Stock})");
            }
        }

        static void BuscarProductoArbol()
        {
            Console.Write("Código del producto a buscar: "); string codigo = Console.ReadLine();
            arb.BuscarProductos(codigo);
        }

        static void EliminarProductoArbol()
        {
            Console.Write("Código del producto a eliminar: "); string codigo = Console.ReadLine();
            arb.EliminarProducto(codigo);
        }
    }
}

     

