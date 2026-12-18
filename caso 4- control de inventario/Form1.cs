using System.Globalization;
using System.Text;

namespace caso_4__control_de_inventario
{
    public partial class Form1 : Form
    {
        private bool _productoRegistrado;
        private int _existencia;
        private int _minimo;
        private decimal _costo;
        private string _codigo = string.Empty;
        private string _nombreProducto = string.Empty;

        public Form1()
        {
            InitializeComponent();
            button1.Click += btnRegistrar_Click;
            button2.Click += btnAplicar_Click;
            button3.Click += btnNuevoProducto_Click;
            button4.Click += btnSalir_Click;
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            errorProvider1.Clear();
            var errores = new StringBuilder();

            string codigo = txtCodigo.Text.Trim();
            if (codigo.Length != 3 || codigo.Any(caracter => caracter < '0' || caracter > '9'))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener exactamente 3 dígitos.");
                errores.AppendLine("• Código: debe tener exactamente 3 dígitos.");
            }

            string nombre = txtProducto.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                errorProvider1.SetError(txtProducto, "Escriba el nombre del producto.");
                errores.AppendLine("• Producto: no puede estar vacío.");
            }

            bool costoValido = decimal.TryParse(txtCosto.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out decimal costo) && costo > 0;
            if (!costoValido)
            {
                errorProvider1.SetError(txtCosto, "El costo debe ser un decimal mayor que 0.");
                errores.AppendLine("• Costo: escriba un decimal mayor que 0.");
            }

            bool existenciaValida = int.TryParse(txtExistencia.Text, out int existencia) && existencia >= 0;
            if (!existenciaValida)
            {
                errorProvider1.SetError(txtExistencia, "La existencia debe ser un entero de 0 en adelante.");
                errores.AppendLine("• Existencia: escriba un entero de 0 en adelante.");
            }

            bool minimoValido = int.TryParse(txtMinimo.Text, out int minimo) && minimo > 0;
            if (!minimoValido)
            {
                errorProvider1.SetError(txtMinimo, "El mínimo debe ser un entero mayor que 0.");
                errores.AppendLine("• Mínimo: escriba un entero mayor que 0.");
            }

            if (errores.Length > 0)
            {
                MessageBox.Show("Corrija los siguientes campos:\n" + errores,
                    "Error: hay campos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _codigo = codigo;
            _nombreProducto = nombre;
            _costo = costo;
            _existencia = existencia;
            _minimo = minimo;
            _productoRegistrado = true;
            ActualizarResumen();

            MessageBox.Show($"Producto {_nombreProducto} (código {_codigo}) registrado correctamente.",
                "Producto registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AvisarReposicion();
        }

        private void btnAplicar_Click(object? sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (!_productoRegistrado)
            {
                MessageBox.Show("Registre un producto antes de aplicar un movimiento.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var errores = new StringBuilder();
            bool movimientoValido = int.TryParse(txtMovimiento.Text, out int movimiento) && movimiento > 0;
            if (!movimientoValido)
            {
                errorProvider1.SetError(txtMovimiento, "El movimiento debe ser un entero mayor que 0.");
                errores.AppendLine("• Movimiento: escriba un entero mayor que 0.");
            }

            bool esEntrada = radioButton1.Checked;
            bool esSalida = radioButton2.Checked;
            if (!esEntrada && !esSalida)
            {
                errorProvider1.SetError(radioButton1, "Seleccione Entrada o Salida.");
                errorProvider1.SetError(radioButton2, "Seleccione Entrada o Salida.");
                errores.AppendLine("• Tipo de movimiento: seleccione Entrada o Salida.");
            }

            if (movimientoValido && esSalida && movimiento > _existencia)
            {
                errorProvider1.SetError(txtMovimiento, "La salida no puede superar la existencia actual.");
                errores.AppendLine("• La salida no puede superar la existencia actual.");
            }

            if (movimientoValido && esEntrada && movimiento > int.MaxValue - _existencia)
            {
                errorProvider1.SetError(txtMovimiento, "La existencia resultante supera el límite permitido.");
                errores.AppendLine("• La entrada supera el límite de existencia permitido.");
            }

            if (errores.Length > 0)
            {
                MessageBox.Show("Corrija los siguientes datos:\n" + errores,
                    "Error: hay campos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (esSalida && MessageBox.Show($"¿Confirma la salida de {movimiento} unidades de {_nombreProducto}?",
                "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            _existencia += esEntrada ? movimiento : -movimiento;
            txtExistencia.Text = _existencia.ToString();
            txtMovimiento.Clear();
            ActualizarResumen();

            MessageBox.Show("Movimiento aplicado correctamente.", "Movimiento aplicado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            AvisarReposicion();
        }

        private void btnNuevoProducto_Click(object? sender, EventArgs e)
        {
            _productoRegistrado = false;
            _existencia = 0;
            _minimo = 0;
            _costo = 0;
            _codigo = string.Empty;
            _nombreProducto = string.Empty;
            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            errorProvider1.Clear();
            ActualizarResumen();
            txtCodigo.Focus();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir?", "Confirmación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void ActualizarResumen()
        {
            label8.Text = $"Existencia actual: {_existencia}";
            label9.Text = $"Valor del inventario: RD$ {_costo * _existencia:N2}";
        }

        private void AvisarReposicion()
        {
            if (_productoRegistrado && _existencia <= _minimo)
            {
                MessageBox.Show($"El producto {_nombreProducto} está por reponer. Existencia: {_existencia}; mínimo: {_minimo}.",
                    "Advertencia: producto por reponer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
