using System;
using System.Windows.Forms;
using WindowsForms.Models;
using WindowsForms.Services;

namespace WindowsForms
{
    public partial class FormCliente : Form
    {
        private readonly ClienteService _svc = new ClienteService();
        public Cliente ClienteResultado { get; private set; }

        public FormCliente()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente
            {
                Dni = txtDni.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                FechaNacimiento = txtFecha.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            var errores = _svc.Validar(cliente);
            if (errores.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errores),
                  "Errores de validación",
                  MessageBoxButtons.OK,
                  MessageBoxIcon.Warning);
                return;
            }

            ClienteResultado = cliente;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}