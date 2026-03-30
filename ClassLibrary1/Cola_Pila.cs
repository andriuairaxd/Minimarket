using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Cola_Pila
    {
        private Nodo frente = null;
        private Nodo final = null;

        public void Encolar(Cliente c)
        {
            Nodo nuevo = new Nodo(c);
            if (frente == null)
            {
                frente = final = nuevo;
                nuevo.sig = nuevo;
                nuevo.ant = nuevo;
            }
            else
            {
                nuevo.ant = final;
                nuevo.sig = frente;
                final.sig = nuevo;
                frente.ant = nuevo;
                final = nuevo;
            }
        }

        public Cliente Desencolar()
        {
            if (frente == null)
            {
                return null;
            }

            Cliente dato = (Cliente)frente.dato;
            if (frente == final)
            {
                frente = final = null;
            }
            else
            {
                Nodo siguiente = frente.sig;
                final.sig = siguiente;
                siguiente.ant = final;
                frente = siguiente;
            }
            return dato;
        }

        public bool EstaVacia() => frente == null;

        public void Mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay clientes en la cola.");
                return;
            }

            Nodo temp = frente;
            Console.WriteLine("\n=== COLA DE CLIENTES ===");
            do
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            } while (temp != frente);
        }
    }
    public class PilaVentas
    {
        public Nodo cima = null;

        public void Apilar(Producto p)
        {
            Nodo nuevo = new Nodo(p);
            if (cima == null)
            {
                nuevo.sig = nuevo;
                nuevo.ant = nuevo;
                cima = nuevo;
            }
            else
            {
                nuevo.sig = cima;
                nuevo.ant = cima.ant;
                cima.ant.sig = nuevo;
                cima.ant = nuevo;
                cima = nuevo;
            }
        }

        public Producto Desapilar()
        {
            if (cima == null)
            {
                return null;
            }

            Producto dato = (Producto)cima.dato;

            if (cima.sig == cima)
            {
                cima = null;
            }
            else
            {
                Nodo ultimo = cima.ant;
                cima = cima.sig;
                ultimo.sig = cima;
                cima.ant = ultimo;
            }
            return dato;
        }

        public bool EstaVacia()
        {
            if (cima == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Mostrar()
        {
            if (cima == null)
            {
                Console.WriteLine("No hay productos en la pila (historial vacío).");
                return;
            }

            Nodo temp = cima;
            Console.WriteLine("\n=== PILA DE VENTAS ===");
            do
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            } while (temp != cima);
        }
    }
    public class ListaInventario
    {
        public Nodo primero = null;

        public void InsertarProducto(Producto p)
        {
            Nodo nuevo = new Nodo(p);
            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo temp = primero;
                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                temp.sig = nuevo;
                nuevo.ant = temp;
            }
        }
        public Producto BuscarProducto(string codigo)
        {
            Nodo temp = primero;
            while (temp != null)
            {
                Producto producto = (Producto)temp.dato;
                if (producto.Codigo == codigo)
                {
                    return producto;
                }
                temp = temp.sig;
            }
            return null;
        }
        public void MostrarInventario()
        {
            if (primero == null)
            {
                Console.WriteLine("El inventario está vacío.");
                return;
            }

            Nodo temp = primero;
            Console.WriteLine("\n=== INVENTARIO DE PRODUCTOS ===");
            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
        }
        public void ActualizarStock(string codigo, int cantidad)
        {
            Producto producto = BuscarProducto(codigo);
            if (producto != null)
            {
                producto.Stock += cantidad;
            }
        }
    }

}
