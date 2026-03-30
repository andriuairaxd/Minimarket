using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Cliente
    {
        public double DNI;
        public string Nombre;
        public double Telefono;
        
        public Cliente(double dni, string nombre, double telefono)
        {
            this.DNI = dni;
            this.Nombre = nombre;
            this.Telefono = telefono;     
        }
        public override string ToString()
        {
            return $"{DNI} - {Nombre} - Tel: {Telefono}";
        }
    }
}
