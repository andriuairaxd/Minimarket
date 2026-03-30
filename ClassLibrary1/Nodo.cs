using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Nodo
    {
        public object dato;  
        public Nodo sig;     
        public Nodo ant;     
        public Nodo izq;     
        public Nodo der;     

        public Nodo(object valor)
        {
            dato = valor;
            sig = null;
            ant = null;
            izq = null;
            der = null;
        }

    }
}
