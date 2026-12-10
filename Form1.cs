namespace CONTROL_DE_INVENTARIO
{
    public partial class frmInventario : Form
    {
        string codigoProducto;
        string nombreProducto;

        decimal costoProducto;
        int existencia;
        int minimo;

        bool productoRegistrado = false;

        public frmInventario()
        {
            InitializeComponent();
            txtExistencia.Text = "";
            lblValor.Text = "RD$ 0.00";
            txtCodigo.Enabled = true;
            txtProducto.Enabled = true;
            txtCosto.Enabled = true;
            txtExistencia.Enabled = true;
            txtMinimo.Enabled = true;

            txtMovimiento.Enabled = false;

            btnAplicar.Enabled = false;


            btnRegistrar.Click += btnRegistrar_Click;
            btnAplicar.Click += btnAplicar_Click;
            btnNuevoProducto.Click += btnNuevoProducto_Click;
            btnSalir.Click += btnSalir_Click;
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            bool valido = true;

            if (txtCodigo.Text.Trim().Length != 3 ||
                !EsNumero(txtCodigo.Text.Trim()))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener 3 dígitos.");
                valido = false;
            }

            if (txtProducto.Text.Trim() == "")
            {
                errorProvider1.SetError(txtProducto, "Debe introducir el producto.");
                valido = false;
            }

            decimal costo;

            if (!decimal.TryParse(txtCosto.Text, out costo) || costo <= 0)
            {
                errorProvider1.SetError(txtCosto, "Introduzca un costo mayor que 0.");
                valido = false;
            }

            int cantidad;

            if (!int.TryParse(txtExistencia.Text, out cantidad) || cantidad < 0)
            {
                errorProvider1.SetError(txtExistencia, "La existencia debe ser un entero de 0 en adelante.");
                valido = false;
            }

            int minimoProducto;

            if (!int.TryParse(txtMinimo.Text, out minimoProducto) || minimoProducto <= 0)
            {
                errorProvider1.SetError(txtMinimo, "El mínimo debe ser un entero mayor que 0.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos inválidos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            codigoProducto = txtCodigo.Text.Trim();
            nombreProducto = txtProducto.Text.Trim();
            costoProducto = costo;
            existencia = cantidad;
            minimo = minimoProducto;

            productoRegistrado = true;

            decimal valor = existencia * costoProducto;
            lblExistencia.Text = existencia.ToString();

            lblValor.Text = "RD$ " + valor.ToString("N2");

            txtCodigo.Enabled = false;
            txtProducto.Enabled = false;
            txtCosto.Enabled = false;
            txtExistencia.Enabled = false;
            txtMinimo.Enabled = false;

            txtMovimiento.Enabled = true;
            btnAplicar.Enabled = true;

            MessageBox.Show(
                "Producto registrado correctamente.",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (existencia <= minimo)
            {
                MessageBox.Show(
                    "El producto necesita reposición.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        private bool EsNumero(string texto)
        {
            foreach (char caracter in texto)
            {
                if (!char.IsDigit(caracter))
                {
                    return false;
                }
            }

            return true;
        }
        private void btnAplicar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!productoRegistrado)
            {
                MessageBox.Show(
                    "Primero debe registrar un producto.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int movimiento;

            if (!int.TryParse(txtMovimiento.Text, out movimiento) || movimiento <= 0)
            {
                errorProvider1.SetError(
                    txtMovimiento,
                    "El movimiento debe ser un entero mayor que 0.");

                MessageBox.Show(
                    "Hay campos inválidos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!rdbEntrada.Checked && !rdbSalida.Checked)
            {
                MessageBox.Show(
                    "Debe seleccionar Entrada o Salida.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (rdbSalida.Checked)
            {
                if (movimiento > existencia)
                {
                    errorProvider1.SetError(
                        txtMovimiento,
                        "La salida supera la existencia disponible.");

                    MessageBox.Show(
                        "No puede retirar más unidades de las existentes.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro de que desea registrar esta salida?",
                    "Confirmar salida de inventario",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.No)
                {
                    return;
                }

                existencia = existencia - movimiento;
            }
            else if (rdbEntrada.Checked)
            {
                existencia = existencia + movimiento;
            }

            decimal valor = existencia * costoProducto;
            lblExistencia.Text = existencia.ToString();

            lblValor.Text = "RD$ " + valor.ToString("N2");

            MessageBox.Show(
                "Movimiento aplicado correctamente.",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (existencia <= minimo)
            {
                MessageBox.Show(
                    "Advertencia: debe reponer este producto.",
                    "Inventario bajo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            txtMovimiento.Clear();
            rdbEntrada.Checked = false;
            rdbSalida.Checked = false;
        }
        private void btnNuevoProducto_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();

            rdbEntrada.Checked = false;
            rdbSalida.Checked = false;

            errorProvider1.Clear();
            lblExistencia.Text = "0";
            lblValor.Text = "RD$ 0.00";

            txtCodigo.Enabled = true;
            txtProducto.Enabled = true;
            txtCosto.Enabled = true;
            txtExistencia.Enabled = true;
            txtMinimo.Enabled = true;

            txtMovimiento.Enabled = false;
            btnAplicar.Enabled = false;

            codigoProducto = "";
            nombreProducto = "";
            costoProducto = 0;
            existencia = 0;
            minimo = 0;

            productoRegistrado = false;

            txtCodigo.Focus();
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
