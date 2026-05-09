namespace Evaluacion1CSharp
{
    partial class Frmovimiento
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picGif;
        private TextBox txtLimite;
        private Button btnDerecha;
        private Button btnAbajo;
        private Button btnReiniciar;
        private Label lblLimite;
        private Label lblTitulo;
        private Panel panelBotones;
        private System.Windows.Forms.Timer timerDerecha;
        private System.Windows.Forms.Timer timerAbajo;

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
            components = new System.ComponentModel.Container();
            picGif = new PictureBox();
            txtLimite = new TextBox();
            btnDerecha = new Button();
            btnAbajo = new Button();
            btnReiniciar = new Button();
            lblLimite = new Label();
            lblTitulo = new Label();
            panelBotones = new Panel();
            timerDerecha = new System.Windows.Forms.Timer(components);
            timerAbajo = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picGif).BeginInit();
            panelBotones.SuspendLayout();
            SuspendLayout();
            // 
            // picGif
            // 
            picGif.BackColor = Color.White;
            picGif.BorderStyle = BorderStyle.FixedSingle;
            picGif.Location = new Point(0, 0);
            picGif.Name = "picGif";
            picGif.Size = new Size(100, 100);
            picGif.SizeMode = PictureBoxSizeMode.Zoom;
            picGif.TabIndex = 0;
            picGif.TabStop = false;
            // 
            // txtLimite
            // 
            txtLimite.Location = new Point(88, 45);
            txtLimite.Name = "txtLimite";
            txtLimite.Size = new Size(90, 23);
            txtLimite.TabIndex = 0;
            txtLimite.Text = "300";
            // 
            // btnDerecha
            // 
            btnDerecha.BackColor = Color.FromArgb(36, 96, 145);
            btnDerecha.FlatStyle = FlatStyle.Flat;
            btnDerecha.ForeColor = Color.White;
            btnDerecha.Location = new Point(204, 39);
            btnDerecha.Name = "btnDerecha";
            btnDerecha.Size = new Size(110, 34);
            btnDerecha.TabIndex = 1;
            btnDerecha.Text = "Derecha";
            btnDerecha.UseVisualStyleBackColor = false;
            btnDerecha.Click += btnDerecha_Click;
            // 
            // btnAbajo
            // 
            btnAbajo.BackColor = Color.FromArgb(42, 125, 111);
            btnAbajo.FlatStyle = FlatStyle.Flat;
            btnAbajo.ForeColor = Color.White;
            btnAbajo.Location = new Point(332, 39);
            btnAbajo.Name = "btnAbajo";
            btnAbajo.Size = new Size(110, 34);
            btnAbajo.TabIndex = 2;
            btnAbajo.Text = "Abajo";
            btnAbajo.UseVisualStyleBackColor = false;
            btnAbajo.Click += btnAbajo_Click;
            // 
            // btnReiniciar
            // 
            btnReiniciar.BackColor = Color.FromArgb(110, 110, 110);
            btnReiniciar.FlatStyle = FlatStyle.Flat;
            btnReiniciar.ForeColor = Color.White;
            btnReiniciar.Location = new Point(460, 39);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(110, 34);
            btnReiniciar.TabIndex = 3;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = false;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // lblLimite
            // 
            lblLimite.AutoSize = true;
            lblLimite.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLimite.Location = new Point(28, 46);
            lblLimite.Name = "lblLimite";
            lblLimite.Size = new Size(54, 19);
            lblLimite.TabIndex = 5;
            lblLimite.Text = "Límite:";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(36, 66, 96);
            lblTitulo.Location = new Point(28, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(345, 25);
            lblTitulo.TabIndex = 6;
            lblTitulo.Text = "Movimiento de imagen punto a punto";
            // 
            // panelBotones
            // 
            panelBotones.BackColor = Color.FromArgb(240, 244, 248);
            panelBotones.Controls.Add(lblTitulo);
            panelBotones.Controls.Add(lblLimite);
            panelBotones.Controls.Add(txtLimite);
            panelBotones.Controls.Add(btnDerecha);
            panelBotones.Controls.Add(btnAbajo);
            panelBotones.Controls.Add(btnReiniciar);
            panelBotones.Dock = DockStyle.Bottom;
            panelBotones.Location = new Point(0, 372);
            panelBotones.Name = "panelBotones";
            panelBotones.Size = new Size(684, 89);
            panelBotones.TabIndex = 7;
            // 
            // timerDerecha
            // 
            timerDerecha.Interval = 10;
            timerDerecha.Tick += timerDerecha_Tick;
            // 
            // timerAbajo
            // 
            timerAbajo.Interval = 10;
            timerAbajo.Tick += timerAbajo_Tick;
            // 
            // Frmovimiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(684, 461);
            Controls.Add(panelBotones);
            Controls.Add(picGif);
            MaximizeBox = false;
            Name = "Frmovimiento";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Frmovimiento - Movimiento";
            ((System.ComponentModel.ISupportInitialize)picGif).EndInit();
            panelBotones.ResumeLayout(false);
            panelBotones.PerformLayout();
            ResumeLayout(false);
        }
    }
}
