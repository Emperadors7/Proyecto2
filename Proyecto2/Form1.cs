using System;
using System.Drawing;
using System.Windows.Forms;
using QRCoder; // Para generar códigos QR

namespace Proyecto2
{
    public partial class Form1 : Form
    {
        CalculadoraCodigo calculadora = new CalculadoraCodigo();
        public Form1()
        {
            InitializeComponent();
            // dejamos pre cargado el vector de control para facilitar las pruebas
            txtVectorControl.Text = "1,3,1,5,1,7,1,9,1,1";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // ── Validación centralizada de todos los campos ──────────────
        private bool validarCampos()
        {
            string fecha = txtFecha.Text.Trim();
            if (fecha.Length != 4 || !fecha.All(char.IsDigit))
            {
                MessageBox.Show("La fecha debe tener exactamente 4 números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFecha.Focus();
                return false;
            }

            if (cboCarrera.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona una carrera de la lista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCarrera.Focus();
                return false;
            }

            string correlativo = txtCorrelativo.Text.Trim();
            if (correlativo.Length != 3 || !correlativo.All(char.IsDigit))
            {
                MessageBox.Show("El correlativo debe tener exactamente 3 números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorrelativo.Focus();
                return false;
            }

            if (!calculadora.ActualizarVectorControl(txtVectorControl.Text))
            {
                MessageBox.Show(
                    "El vector debe tener 10 números separados por comas.\n" +
                    "Ejemplo: 1,3,1,5,1,7,1,9,1,1",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVectorControl.Focus();
                return false;
            }

            return true;
        }

        // ── Generar código VÁLIDO ─────────────────────────────────────
        private void btnCorrecto_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validarCampos()) return;

                string idCarrera = cboCarrera.Text.Substring(0, 2);
                string fecha = txtFecha.Text.Trim();
                string correlativo = txtCorrelativo.Text.Trim();

                string codigo = calculadora.GenerarCodigo(fecha, idCarrera, correlativo);
                txtDigito.Text = codigo.Substring(codigo.Length - 1);
                txtCodigoFinal.Text = codigo;
                lblEstado.Text = "✔  CÓDIGO VÁLIDO";
                lblEstado.ForeColor = Color.Green;

                GenerarQR(codigo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnIncorrecto_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validarCampos()) return;

                string idCarrera = cboCarrera.Text.Substring(0, 2);
                string fecha = txtFecha.Text.Trim();
                string correlativo = txtCorrelativo.Text.Trim();

                string codigoReal = calculadora.GenerarCodigo(fecha, idCarrera, correlativo);
                int digitoReal = int.Parse(codigoReal[codigoReal.Length - 1].ToString());
                int digitoFalso = (digitoReal + 1) % 10;
                string codigoFalso = codigoReal.Substring(0, codigoReal.Length - 1) + digitoFalso;

                txtDigito.Text = digitoFalso.ToString();
                txtCodigoFinal.Text = codigoFalso;
                lblEstado.Text = "✕  CÓDIGO INVÁLIDO";
                lblEstado.ForeColor = Color.Red;

                GenerarQR(codigoFalso);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarQR(string texto)
        {
            QRCodeGenerator generator = new QRCodeGenerator();
            QRCodeData data = generator.CreateQrCode(texto, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(data);
            Bitmap imagen = qrCode.GetGraphic(10);

            picQR.Image = imagen;
            picQR.SizeMode = PictureBoxSizeMode.Zoom;
        }
    }
}