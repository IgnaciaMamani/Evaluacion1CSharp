namespace Evaluacion1CSharp
{
    partial class FrCalculo
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblCliente;
        private Label lblProducto;
        private Label lblPrecio;
        private Label lblCantidad;
        private Label lblSugeridos;
        private TextBox txtCliente;
        private TextBox txtProducto;
        private TextBox txtPrecio;
        private TextBox txtCantidad;
        private ComboBox cmbProductosSugeridos;
        private Button btnAgregar;
        private Button btnCalcular;
        private Button btnLimpiar;
        private ListBox lstProductos;
        private TextBox txtBoleta;
        private GroupBox grpDatos;
        private GroupBox grpLista;
        private GroupBox grpBoleta;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblCliente = new Label();
            lblProducto = new Label();
            lblPrecio = new Label();
            lblCantidad = new Label();
            lblSugeridos = new Label();
            txtCliente = new TextBox();
            txtProducto = new TextBox();
            txtPrecio = new TextBox();
            txtCantidad = new TextBox();
            cmbProductosSugeridos = new ComboBox();
            btnAgregar = new Button();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            lstProductos = new ListBox();
            txtBoleta = new TextBox();
            grpDatos = new GroupBox();
            grpLista = new GroupBox();
            grpBoleta = new GroupBox();
            grpDatos.SuspendLayout();
            grpLista.SuspendLayout();
            grpBoleta.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(36, 66, 96);
            lblTitulo.Location = new Point(251, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(349, 31);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registro de Venta - Supermercado";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCliente.Location = new Point(21, 33);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(51, 15);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente:";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProducto.Location = new Point(21, 117);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(62, 15);
            lblProducto.TabIndex = 2;
            lblProducto.Text = "Producto:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecio.Location = new Point(21, 161);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(90, 15);
            lblPrecio.TabIndex = 3;
            lblPrecio.Text = "Precio unitario:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidad.Location = new Point(21, 204);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(61, 15);
            lblCantidad.TabIndex = 4;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblSugeridos
            // 
            lblSugeridos.AutoSize = true;
            lblSugeridos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSugeridos.Location = new Point(21, 75);
            lblSugeridos.Name = "lblSugeridos";
            lblSugeridos.Size = new Size(122, 15);
            lblSugeridos.TabIndex = 5;
            lblSugeridos.Text = "Producto sugerido:";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(147, 30);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(277, 23);
            txtCliente.TabIndex = 0;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(147, 114);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(277, 23);
            txtProducto.TabIndex = 2;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(147, 158);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 23);
            txtPrecio.TabIndex = 3;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(147, 201);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(125, 23);
            txtCantidad.TabIndex = 4;
            // 
            // cmbProductosSugeridos
            // 
            cmbProductosSugeridos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductosSugeridos.FormattingEnabled = true;
            cmbProductosSugeridos.Location = new Point(147, 72);
            cmbProductosSugeridos.Name = "cmbProductosSugeridos";
            cmbProductosSugeridos.Size = new Size(277, 23);
            cmbProductosSugeridos.TabIndex = 1;
            cmbProductosSugeridos.SelectedIndexChanged += cmbProductosSugeridos_SelectedIndexChanged;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(36, 96, 145);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(21, 248);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(130, 34);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar producto";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.FromArgb(42, 125, 111);
            btnCalcular.FlatStyle = FlatStyle.Flat;
            btnCalcular.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCalcular.ForeColor = Color.White;
            btnCalcular.Location = new Point(168, 248);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(130, 34);
            btnCalcular.TabIndex = 6;
            btnCalcular.Text = "Calcular total";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(110, 110, 110);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(315, 248);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(109, 34);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lstProductos
            // 
            lstProductos.FormattingEnabled = true;
            lstProductos.ItemHeight = 15;
            lstProductos.Location = new Point(17, 29);
            lstProductos.Name = "lstProductos";
            lstProductos.Size = new Size(361, 244);
            lstProductos.TabIndex = 0;
            // 
            // txtBoleta
            // 
            txtBoleta.Font = new Font("Consolas", 10F);
            txtBoleta.Location = new Point(17, 28);
            txtBoleta.Multiline = true;
            txtBoleta.Name = "txtBoleta";
            txtBoleta.ReadOnly = true;
            txtBoleta.ScrollBars = ScrollBars.Vertical;
            txtBoleta.Size = new Size(793, 205);
            txtBoleta.TabIndex = 0;
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(lblCliente);
            grpDatos.Controls.Add(lblSugeridos);
            grpDatos.Controls.Add(lblProducto);
            grpDatos.Controls.Add(lblPrecio);
            grpDatos.Controls.Add(lblCantidad);
            grpDatos.Controls.Add(txtCliente);
            grpDatos.Controls.Add(cmbProductosSugeridos);
            grpDatos.Controls.Add(txtProducto);
            grpDatos.Controls.Add(txtPrecio);
            grpDatos.Controls.Add(txtCantidad);
            grpDatos.Controls.Add(btnAgregar);
            grpDatos.Controls.Add(btnCalcular);
            grpDatos.Controls.Add(btnLimpiar);
            grpDatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDatos.Location = new Point(24, 67);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(451, 300);
            grpDatos.TabIndex = 1;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos de la venta";
            // 
            // grpLista
            // 
            grpLista.Controls.Add(lstProductos);
            grpLista.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpLista.Location = new Point(491, 67);
            grpLista.Name = "grpLista";
            grpLista.Size = new Size(397, 300);
            grpLista.TabIndex = 2;
            grpLista.TabStop = false;
            grpLista.Text = "Productos agregados";
            // 
            // grpBoleta
            // 
            grpBoleta.Controls.Add(txtBoleta);
            grpBoleta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpBoleta.Location = new Point(24, 383);
            grpBoleta.Name = "grpBoleta";
            grpBoleta.Size = new Size(864, 251);
            grpBoleta.TabIndex = 3;
            grpBoleta.TabStop = false;
            grpBoleta.Text = "Resumen de compra";
            // 
            // FrCalculo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(912, 654);
            Controls.Add(grpBoleta);
            Controls.Add(grpLista);
            Controls.Add(grpDatos);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            Name = "FrCalculo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrCalculo - Cálculo de venta";
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            grpLista.ResumeLayout(false);
            grpBoleta.ResumeLayout(false);
            grpBoleta.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
