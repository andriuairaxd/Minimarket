using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Minimarket
{
    public partial class clb_ProductosRegistrados : Form
    {
        ListaInventario Inv = new ListaInventario();
        Cola_Pila cl = new Cola_Pila();
        PilaVentas pla = new PilaVentas();
        Arbol arb = new Arbol();

        public clb_ProductosRegistrados()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txt_CodigoProducto.Text;
                string nombre = txt_NombreProducto.Text;
                string categoria = txt_CategoriaProducto.Text;
                double precio = double.Parse(txt_PrecioProducto.Text);
                int stock = int.Parse(txt_StockProducto.Text);

                Producto p = new Producto(codigo, nombre, categoria, precio, stock);
                Inv.InsertarProducto(p);
                arb.RegistrarProducto(p);

                lst_ProductosRegistrados.Items.Add(p.ToString());

                MessageBox.Show("Producto registrado correctamente.");
                LimpiarCamposProducto();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar producto: " + ex.Message);
            }
        }

        private void LimpiarCamposProducto()
        {
            txt_CodigoProducto.Clear();
            txt_NombreProducto.Clear();
            txt_CategoriaProducto.Clear();
            txt_PrecioProducto.Clear();
            txt_StockProducto.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_DniCliente.Text) ||
                    string.IsNullOrWhiteSpace(txt_NombreCliente.Text) ||
                    string.IsNullOrWhiteSpace(txt_TelefonoCliente.Text))
                {
                    MessageBox.Show("Complete todos los campos antes de registrar.", "Campos incompletos",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double dni = double.Parse(txt_DniCliente.Text);
                string nombre = txt_NombreCliente.Text.Trim();
                double telefono = double.Parse(txt_TelefonoCliente.Text);

                Cliente c = new Cliente(dni, nombre, telefono);
                cl.Encolar(c);

                lst_ClienteRegistrado.Items.Add($"DNI:{c.DNI} - {c.Nombre} - Tel: {c.Telefono}");

                MessageBox.Show($"Cliente '{c.Nombre}' agregado a la cola correctamente.",
                    "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txt_DniCliente.Clear();
                txt_NombreCliente.Clear();
                txt_TelefonoCliente.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Formato inválido. Asegúrese de ingresar solo números en DNI y Teléfono.",
                    "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar cliente: " + ex.Message,
                    "Error inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void btn_RegistrarVenta_Click(object sender, EventArgs e)
        {
            string codigo = txt_CodigoVenta.Text.Trim();

            Producto p = Inv.BuscarProducto(codigo);

            if (p == null)
            {
                MessageBox.Show(" Producto no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (p.Stock <= 0)
            {
                MessageBox.Show(" No hay stock disponible.", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            p.Stock--;
            pla.Apilar(p);
            
            MessageBox.Show($" Venta registrada: {p.Nombre}\nStock restante: {p.Stock}",
                "Venta exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lst_VentaRegistrada.Items.Add($"{DateTime.Now:HH:mm} - {p.Nombre} - s/.{p.Precio} - Stock restante: {p.Stock}");


            btn_MostrarInventario_Click(sender, e);

            txt_CodigoVenta.Clear();
        }

        private void lst_ProductosRegistrados_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_AtenderCliente_Click(object sender, EventArgs e)
        {
            Cliente atendido = cl.Desencolar();
            if (atendido == null)
            {
                MessageBox.Show("No hay clientes en espera.");
            }
            else
            {
                lst_ClienteRegistrado.Items.RemoveAt(0);
                MessageBox.Show($"Cliente atendido: {atendido.Nombre}");
            }
        }

        private void btn_EliminarVenta_Click(object sender, EventArgs e)
        {
            Producto p = pla.Desapilar();

            if (p == null)
            {
                MessageBox.Show("No hay ventas para deshacer.");
            }
            else
            {
                p.Stock++;
                MessageBox.Show($"↩️ Venta deshecha: {p.Nombre} (Stock: {p.Stock})");
                btn_MostrarInventario_Click(sender, e);
            }
        }

        private void btn_Buscar_Click(object sender, EventArgs e)
        {

            string codigo = txt_CodigoBP.Text.Trim();

            if (string.IsNullOrEmpty(codigo))
            {
                lbl_ProductoEncontrado.Text = " Ingrese un código para buscar.";
                lbl_ProductoEncontrado.ForeColor = Color.DarkOrange;
                return;
            }
            Producto encontrado = arb.BuscarProductos(codigo);

            if (encontrado != null)
            {
                lbl_ProductoEncontrado.Text = $"Producto encontrado: {encontrado.Nombre} (s/.{encontrado.Precio}) | Stock: {encontrado.Stock}";
                lbl_ProductoEncontrado.ForeColor = Color.Green;
            }
            else
            {
                lbl_ProductoEncontrado.Text = "Producto no encontrado.";
                lbl_ProductoEncontrado.ForeColor = Color.Red;


            }
        }
        private void btn_EliminarProducto_Click(object sender, EventArgs e)
        {
            
            string codigo = txt_CodigoProductoEliminado.Text.Trim();

            if (string.IsNullOrEmpty(codigo))
            {
                lbl_ProductoEliminado.Text = "Ingrese un código para eliminar.";
                lbl_ProductoEliminado.ForeColor = Color.DarkOrange;
                return;
            }

            Producto producto = arb.BuscarProductos(codigo);

            if (producto != null)
            {
                arb.EliminarProducto(codigo);
                lbl_ProductoEliminado.Text = $"Producto eliminado: {producto.Nombre}";
                lbl_ProductoEliminado.ForeColor = Color.Red;

                btn_MostrarInventario_Click(sender, e);
            }
            else
            {
                lbl_ProductoEliminado.Text = "No se encontró ningún producto con ese código.";
                lbl_ProductoEliminado.ForeColor = Color.Gray;
            }
        }

        private void btn_MostrarInventario_Click(object sender, EventArgs e)
        {
            lst_ProductosRegistrados.Items.Clear();

            Nodo temp = Inv.primero;
            while (temp != null)
            {
                lst_ProductosRegistrados.Items.Add(temp.dato.ToString());
                temp = temp.sig;
            }
        }
    }
}
