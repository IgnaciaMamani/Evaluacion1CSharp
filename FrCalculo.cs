using System.Globalization;

namespace Evaluacion1CSharp
{
    public partial class FrCalculo : Form
    {
        private readonly List<Producto> productos = new List<Producto>();

        private readonly Dictionary<string, decimal> productosSugeridos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            { "Arroz Grado 1 grano largo Líder", 1650 },
            { "Pan de molde blanco Líder", 1990 },
            { "Leche entera Soprole", 1150 },
            { "Aceite de maravilla Chef", 2890 },
            { "Azúcar Iansa", 1390 },
            { "Fideos Carozzi spaghetti", 890 },
            { "Huevos blancos", 2990 },
            { "Pollo entero Super Pollo", 3490 },
            { "Mantequilla Soprole con sal", 2990 },
            { "Bebida Coca-Cola original", 2170 }
        };

        public FrCalculo()
        {
            InitializeComponent();
            CargarProductosSugeridos();
        }

        private void CargarProductosSugeridos()
        {
            cmbProductosSugeridos.Items.Clear();

            foreach (string producto in productosSugeridos.Keys)
            {
                cmbProductosSugeridos.Items.Add(producto);
            }
        }

        private void cmbProductosSugeridos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProductosSugeridos.SelectedItem == null)
            {
                return;
            }

            string nombre = cmbProductosSugeridos.SelectedItem.ToString() ?? string.Empty;
            txtProducto.Text = nombre;

            if (productosSugeridos.ContainsKey(nombre))
            {
                txtPrecio.Text = productosSugeridos[nombre].ToString("0", CultureInfo.InvariantCulture);
            }

            txtCantidad.Focus();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string cliente = txtCliente.Text.Trim();
            string nombreProducto = txtProducto.Text.Trim();

            if (string.IsNullOrWhiteSpace(cliente))
            {
                MessageBox.Show("Debe ingresar el nombre del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCliente.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(nombreProducto))
            {
                MessageBox.Show("Debe ingresar el nombre del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProducto.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio))
            {
                MessageBox.Show("Debe ingresar un precio unitario válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtCantidad.Text.Trim(), out int cantidad))
            {
                MessageBox.Show("Debe ingresar una cantidad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Focus();
                return;
            }

            if (precio <= 0)
            {
                MessageBox.Show("El precio debe ser mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Focus();
                return;
            }

            bool productoRepetido = productos.Any(p => p.Nombre.Equals(nombreProducto, StringComparison.OrdinalIgnoreCase));

            if (productoRepetido)
            {
                MessageBox.Show("No se puede repetir la compra de un mismo producto.", "Producto repetido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProducto.Focus();
                return;
            }

            Producto producto = new Producto(nombreProducto, precio, cantidad);
            productos.Add(producto);

            lstProductos.Items.Add($"{producto.Nombre} | Precio: ${producto.PrecioUnitario:N0} | Cantidad: {producto.Cantidad} | Subtotal: ${producto.Subtotal:N0}");

            txtProducto.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            cmbProductosSugeridos.SelectedIndex = -1;
            txtProducto.Focus();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCliente.Focus();
                return;
            }

            if (productos.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = productos.Sum(p => p.Subtotal);
            decimal iva = subtotal * 0.19m;
            decimal descuento = 0;

            if (subtotal > 20000)
            {
                descuento = subtotal * 0.10m;
            }

            decimal totalFinal = subtotal + iva - descuento;

            MostrarBoleta(subtotal, iva, descuento, totalFinal);
        }

        private void MostrarBoleta(decimal subtotal, decimal iva, decimal descuento, decimal totalFinal)
        {
            txtBoleta.Clear();
            txtBoleta.AppendText("==============================================\r\n");
            txtBoleta.AppendText("                BOLETA DE COMPRA              \r\n");
            txtBoleta.AppendText("==============================================\r\n");
            txtBoleta.AppendText($"Cliente: {txtCliente.Text.Trim()}\r\n");
            txtBoleta.AppendText($"Fecha: {DateTime.Now:dd-MM-yyyy HH:mm}\r\n");
            txtBoleta.AppendText("----------------------------------------------\r\n");

            foreach (Producto p in productos)
            {
                txtBoleta.AppendText($"Producto: {p.Nombre}\r\n");
                txtBoleta.AppendText($"Precio: ${p.PrecioUnitario:N0}  Cantidad: {p.Cantidad}  Subtotal: ${p.Subtotal:N0}\r\n");
                txtBoleta.AppendText("----------------------------------------------\r\n");
            }

            txtBoleta.AppendText($"Subtotal:       ${subtotal:N0}\r\n");
            txtBoleta.AppendText($"IVA 19%:        ${iva:N0}\r\n");
            txtBoleta.AppendText($"Descuento 10%:  ${descuento:N0}\r\n");
            txtBoleta.AppendText("==============================================\r\n");
            txtBoleta.AppendText($"TOTAL A PAGAR:  ${totalFinal:N0}\r\n");
            txtBoleta.AppendText("==============================================\r\n");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCliente.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            txtBoleta.Clear();
            lstProductos.Items.Clear();
            cmbProductosSugeridos.SelectedIndex = -1;
            productos.Clear();
            txtCliente.Focus();
        }
    }
}
