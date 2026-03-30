using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Producto
    {
        public string Codigo;
        public string Nombre;
        public string Categoria;
        public double Precio;
        public int Stock;

        public Producto(string codigo, string nombre, string categoria, double precio, int stock)
        {
            this.Codigo = codigo;
            this.Nombre = nombre;
            this.Categoria = categoria;
            this.Precio = precio;
            this.Stock = stock;
        }

        public override string ToString()
        {
            return $"{Codigo} - {Nombre} - {Categoria} - ${Precio} - Stock:{Stock}";
        }
    }
}
