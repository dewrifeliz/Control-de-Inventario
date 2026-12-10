using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Inventario
{
    public partial class frmInventario : Form
    {
        
        private string codigo;
        private string producto;
        private decimal costo;
        private int existencia;
        private int minimo;
        private bool registrado = false;

        public frmInventario()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool ok = true;

            if (!Regex.IsMatch(txtCodigo.Text.Trim(), @"^\d{3}$"))
            { errorProvider1.SetError(txtCodigo, "El código debe tener 3 dígitos."); ok = false; }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            { errorProvider1.SetError(txtProducto, "El producto no puede estar vacío."); ok = false; }

            decimal c;
            if (!decimal.TryParse(txtCosto.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out c) || c <= 0)
            { errorProvider1.SetError(txtCosto, "El costo debe ser un decimal mayor que 0."); ok = false; }

            int ex;
            if (!int.TryParse(txtExistencia.Text.Trim(), NumberStyles.None, CultureInfo.CurrentCulture, out ex))
            { errorProvider1.SetError(txtExistencia, "La existencia debe ser un entero de 0 en adelante."); ok = false; }

            int min;
            if (!int.TryParse(txtMinimo.Text.Trim(), NumberStyles.None, CultureInfo.CurrentCulture, out min) || min <= 0)
            { errorProvider1.SetError(txtMinimo, "El mínimo debe ser un entero mayor que 0."); ok = false; }

            if (!ok)
            {
                MessageBox.Show("Hay campos inválidos. Revise los indicadores de error.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            codigo = txtCodigo.Text.Trim();
            producto = txtProducto.Text.Trim();
            costo = c;
            existencia = ex;
            minimo = min;
            registrado = true;

            ActualizarResumen();
            BloquearCampos(true);

            MessageBox.Show("Producto registrado correctamente.\nValor del inventario: " + FormatoValor(existencia * costo),
                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!registrado)
            {
                MessageBox.Show("Debe registrar un producto antes de aplicar un movimiento.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int mov;
            if (!int.TryParse(txtMovimiento.Text.Trim(), NumberStyles.None, CultureInfo.CurrentCulture, out mov) || mov <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "El movimiento debe ser un entero mayor que 0.");
                MessageBox.Show("Hay campos inválidos. Revise los indicadores de error.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (rbtSalida.Checked && mov > existencia)
            {
                errorProvider1.SetError(txtMovimiento, "La salida no puede superar la existencia (" + existencia + ").");
                MessageBox.Show("Hay campos inválidos. Revise los indicadores de error.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (rbtEntrada.Checked) existencia += mov;
            else existencia -= mov;

            ActualizarResumen();
            txtExistencia.Text = existencia.ToString();
            txtMovimiento.Clear();

            MessageBox.Show("Movimiento aplicado.\nExistencia actual: " + existencia +
                            "\nValor del inventario: " + FormatoValor(existencia * costo),
                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (existencia <= minimo)
            {
                MessageBox.Show("El producto \"" + producto + "\" está por reponer.\nExistencia: " + existencia +
                                " (mínimo: " + minimo + ").",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            rbtEntrada.Checked = true;
            lblResumen.Text = "Existencia actual: -   Valor del inventario: -";

            registrado = false;
            codigo = null;
            producto = null;
            costo = 0; existencia = 0; minimo = 0;

            BloquearCampos(false);
            txtCodigo.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Desea salir de la aplicación?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes) Close();
        }

        private void ActualizarResumen()
        {
            lblResumen.Text = "Existencia actual: " + existencia +
                              "   Valor del inventario: " + FormatoValor(existencia * costo);
        }

        private static string FormatoValor(decimal valor)
        {
            return "RD$ " + valor.ToString("N2", CultureInfo.InvariantCulture);
        }

        private void BloquearCampos(bool bloquear)
        {
            txtCodigo.ReadOnly = bloquear;
            txtProducto.ReadOnly = bloquear;
            txtCosto.ReadOnly = bloquear;
            txtExistencia.ReadOnly = bloquear;
            txtMinimo.ReadOnly = bloquear;
        }
    }
}
