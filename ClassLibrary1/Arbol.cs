using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Arbol
    {
        public Nodo raiz = null;

        public void RegistrarProducto(Producto producto)
        {
            raiz = Insertar(raiz, producto);
        }

        private Nodo Insertar(Nodo nodo, Producto producto)
        {
            if (nodo == null)
            {
                return new Nodo(producto);
            }

            Producto actual = (Producto)nodo.dato;

            if (producto.Codigo == actual.Codigo)
            {
                Console.WriteLine($" Producto con código {producto.Codigo} ya registrado.");
            }
            else if (EsMenor(producto.Codigo, actual.Codigo))
            {
                nodo.izq = Insertar(nodo.izq, producto);
            }
            else
            {
                nodo.der = Insertar(nodo.der, producto);
            }

            return nodo;
        }
        public Producto BuscarProductos(string codigo)
        {
            Nodo encontrado = Buscar(raiz, codigo);
            if (encontrado != null)
            {
                return (Producto)encontrado.dato;
            }
            else
            {
                return null;
            }
        }

        private Nodo Buscar(Nodo nodo, string codigo)
        {
            if (nodo == null)
            {
                return null;
            }

             Producto actual = (Producto)nodo.dato;


            if (codigo == actual.Codigo)
            {
                return nodo;
            }
            else if (EsMenor(codigo, actual.Codigo))
            {
                return Buscar(nodo.izq, codigo);
            }
            else
            {
                return Buscar(nodo.der, codigo);
            }

        }
        

        public void EliminarProducto(string codigo) 
        {
            bool eliminado = false;
            raiz = Eliminar(raiz, codigo, ref eliminado);

            if (!eliminado)
            {
                Console.WriteLine($"Producto con código {codigo} no encontrado.");
            }
        }

        private Nodo Eliminar(Nodo nodo, string codigo, ref bool eliminado)
        {
            if (nodo == null)
            {
                return null;
            }

            Producto actual = (Producto)nodo.dato;

            if (codigo == actual.Codigo)
            {
                Console.WriteLine("\n Producto eliminado:");
                Console.WriteLine(actual);
                eliminado = true;

                if (nodo.izq == null && nodo.der == null)
                {
                    return null;
                }

                if (nodo.izq == null)
                {
                    return nodo.der;
                }
                if (nodo.der == null)
                {
                    return nodo.izq;
                }

                Nodo reemplazo = Minimo(nodo.der);
                nodo.dato = reemplazo.dato;
                Producto rep = (Producto)reemplazo.dato;
                nodo.der = Eliminar(nodo.der, rep.Codigo, ref eliminado);
            }
            else if (EsMenor(codigo, actual.Codigo))
            {
                nodo.izq = Eliminar(nodo.izq, codigo, ref eliminado);
            }
            else
            {
                nodo.der = Eliminar(nodo.der, codigo, ref eliminado);
            }

            return nodo;
        }

        private Nodo Minimo(Nodo nodo)
        {
            while (nodo.izq != null)
            {
                nodo = nodo.izq;
            }
                return nodo;
        }

        public void MostrarProductos()
        {
            if (raiz == null)
            {
                Console.WriteLine("\nNo hay productos registrados.");
                return;
            }

            Console.WriteLine("\n Inventario (InOrden) ");
            InOrden(raiz);
        }

        private void InOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                InOrden(nodo.izq);
                Console.WriteLine(nodo.dato);
                InOrden(nodo.der);
            }
        }
        private bool EsMenor(string a, string b)
        {
            int numA = int.Parse(a);
            int numB = int.Parse(b);

            return numA < numB;
        }
    }
}



