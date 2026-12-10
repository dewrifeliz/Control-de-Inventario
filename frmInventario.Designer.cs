namespace Inventario
{
    partial class frmInventario
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblProducto = new System.Windows.Forms.Label();
            this.lblCosto = new System.Windows.Forms.Label();
            this.lblExistencia = new System.Windows.Forms.Label();
            this.lblMinimo = new System.Windows.Forms.Label();
            this.lblMovimiento = new System.Windows.Forms.Label();
            this.lblResumen = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtProducto = new System.Windows.Forms.TextBox();
            this.txtCosto = new System.Windows.Forms.TextBox();
            this.txtExistencia = new System.Windows.Forms.TextBox();
            this.txtMinimo = new System.Windows.Forms.TextBox();
            this.txtMovimiento = new System.Windows.Forms.TextBox();
            this.rbtEntrada = new System.Windows.Forms.RadioButton();
            this.rbtSalida = new System.Windows.Forms.RadioButton();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;

            // Fila 1
            this.lblCodigo.AutoSize = true; this.lblCodigo.Location = new System.Drawing.Point(20, 25); this.lblCodigo.Text = "Código:";
            this.txtCodigo.Name = "txtCodigo"; this.txtCodigo.Location = new System.Drawing.Point(90, 22); this.txtCodigo.Size = new System.Drawing.Size(90, 22); this.txtCodigo.MaxLength = 3; this.txtCodigo.TabIndex = 0;
            this.lblProducto.AutoSize = true; this.lblProducto.Location = new System.Drawing.Point(210, 25); this.lblProducto.Text = "Producto:";
            this.txtProducto.Name = "txtProducto"; this.txtProducto.Location = new System.Drawing.Point(280, 22); this.txtProducto.Size = new System.Drawing.Size(230, 22); this.txtProducto.TabIndex = 1;

            // Fila 2
            this.lblCosto.AutoSize = true; this.lblCosto.Location = new System.Drawing.Point(20, 65); this.lblCosto.Text = "Costo:";
            this.txtCosto.Name = "txtCosto"; this.txtCosto.Location = new System.Drawing.Point(90, 62); this.txtCosto.Size = new System.Drawing.Size(90, 22); this.txtCosto.TabIndex = 2;
            this.lblExistencia.AutoSize = true; this.lblExistencia.Location = new System.Drawing.Point(210, 65); this.lblExistencia.Text = "Existencia:";
            this.txtExistencia.Name = "txtExistencia"; this.txtExistencia.Location = new System.Drawing.Point(280, 62); this.txtExistencia.Size = new System.Drawing.Size(70, 22); this.txtExistencia.TabIndex = 3;
            this.lblMinimo.AutoSize = true; this.lblMinimo.Location = new System.Drawing.Point(380, 65); this.lblMinimo.Text = "Mínimo:";
            this.txtMinimo.Name = "txtMinimo"; this.txtMinimo.Location = new System.Drawing.Point(440, 62); this.txtMinimo.Size = new System.Drawing.Size(70, 22); this.txtMinimo.TabIndex = 4;

            // Fila 3
            this.lblMovimiento.AutoSize = true; this.lblMovimiento.Location = new System.Drawing.Point(20, 105); this.lblMovimiento.Text = "Movimiento:";
            this.txtMovimiento.Name = "txtMovimiento"; this.txtMovimiento.Location = new System.Drawing.Point(90, 102); this.txtMovimiento.Size = new System.Drawing.Size(90, 22); this.txtMovimiento.TabIndex = 5;
            this.rbtEntrada.AutoSize = true; this.rbtEntrada.Name = "rbtEntrada"; this.rbtEntrada.Location = new System.Drawing.Point(230, 104); this.rbtEntrada.Text = "Entrada"; this.rbtEntrada.Checked = true; this.rbtEntrada.TabIndex = 6;
            this.rbtSalida.AutoSize = true; this.rbtSalida.Name = "rbtSalida"; this.rbtSalida.Location = new System.Drawing.Point(320, 104); this.rbtSalida.Text = "Salida"; this.rbtSalida.TabIndex = 7;

            // Resumen
            this.lblResumen.AutoSize = true; this.lblResumen.Name = "lblResumen"; this.lblResumen.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Location = new System.Drawing.Point(20, 145); this.lblResumen.Text = "Existencia actual: -   Valor del inventario: -";

            // Botones
            this.btnRegistrar.Name = "btnRegistrar"; this.btnRegistrar.Text = "Registrar"; this.btnRegistrar.Location = new System.Drawing.Point(20, 185); this.btnRegistrar.Size = new System.Drawing.Size(100, 30); this.btnRegistrar.TabIndex = 8; this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            this.btnAplicar.Name = "btnAplicar"; this.btnAplicar.Text = "Aplicar"; this.btnAplicar.Location = new System.Drawing.Point(130, 185); this.btnAplicar.Size = new System.Drawing.Size(100, 30); this.btnAplicar.TabIndex = 9; this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);
            this.btnNuevo.Name = "btnNuevo"; this.btnNuevo.Text = "Nuevo producto"; this.btnNuevo.Location = new System.Drawing.Point(240, 185); this.btnNuevo.Size = new System.Drawing.Size(120, 30); this.btnNuevo.TabIndex = 10; this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            this.btnSalir.Name = "btnSalir"; this.btnSalir.Text = "Salir"; this.btnSalir.Location = new System.Drawing.Point(410, 185); this.btnSalir.Size = new System.Drawing.Size(100, 30); this.btnSalir.TabIndex = 11; this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // Formulario
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 240);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblCodigo, txtCodigo, lblProducto, txtProducto,
                lblCosto, txtCosto, lblExistencia, txtExistencia, lblMinimo, txtMinimo,
                lblMovimiento, txtMovimiento, rbtEntrada, rbtSalida,
                lblResumen, btnRegistrar, btnAplicar, btnNuevo, btnSalir });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmInventario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Almacén La Económica - Inventario (frmInventario)";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lblCodigo, lblProducto, lblCosto, lblExistencia, lblMinimo, lblMovimiento, lblResumen;
        private System.Windows.Forms.TextBox txtCodigo, txtProducto, txtCosto, txtExistencia, txtMinimo, txtMovimiento;
        private System.Windows.Forms.RadioButton rbtEntrada, rbtSalida;
        private System.Windows.Forms.Button btnRegistrar, btnAplicar, btnNuevo, btnSalir;
    }
}
