using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WindowsForms.Models;
using WindowsForms.Services;

namespace WindowsForms
{
    public partial class Form1 : Form
    {
        private readonly ClienteService _svc = new ClienteService();
        private BindingList<Cliente> _clientes = new BindingList<Cliente>();

        public Form1()
        {
            InitializeComponent();
            ConfigurarGrid();
            CargarAlIniciar();
        }

        // ── Configuración del grid ────────────────────────────────

        private void ConfigurarGrid()
        {
            dataGridView.DataSource = _clientes;
            dataGridView.AutoSizeColumnsMode =
              DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.AllowUserToAddRows = false;
        }

        // ── Carga automática al iniciar ───────────────────────────

        private void CargarAlIniciar()
        {
            var lista = _svc.CargarDescoFichero();
            _clientes = new BindingList<Cliente>(lista);
            dataGridView.DataSource = _clientes;
        }

        // ── Importar fichero ──────────────────────────────────────

        private void btnImportar_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "CSV|*.csv|JSON|*.json";
                dlg.Title = "Selecciona fichero de clientes";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                var path = dlg.FileName;
                var ext = Path.GetExtension(path).ToLower();

                List<Cliente> importados;
                try
                {
                    importados = ext == ".csv"
                      ? _svc.ImportarCsv(path)
                      : _svc.ImportarJson(path);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al leer el fichero:\n{ex.Message}",
                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Progreso simulado
                progressBar.Visible = true;
                progressBar.Maximum = importados.Count;
                progressBar.Value = 0;

                var errores = new List<string>();

                foreach (var c in importados)
                {
                    var errs = _svc.Validar(c);
                    if (errs.Count == 0)
                    {
                        // Evitar duplicados por DNI
                        if (!_clientes.Any(x => x.Dni == c.Dni))
                            _clientes.Add(c);
                    }
                    else
                    {
                        errores.Add($"DNI {c.Dni}: {string.Join(", ", errs)}");
                    }

                    progressBar.Value++;
                    Application.DoEvents(); // refresca la UI
                }

                progressBar.Visible = false;

                if (errores.Count > 0)
                    MessageBox.Show(
                      $"Se omitieron {errores.Count} registro(s) con errores:\n\n"
                      + string.Join("\n", errores),
                      "Avisos de importación",
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Warning);
                else
                    MessageBox.Show(
                      $"Importación completada: {importados.Count} cliente(s).",
                      "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── Añadir cliente ────────────────────────────────────────

        private void btnAnadir_Click(object sender, EventArgs e)
        {
            using (var form = new FormCliente())
            {
                if (form.ShowDialog() != DialogResult.OK) return;

                var nuevo = form.ClienteResultado;

                if (_clientes.Any(x => x.Dni == nuevo.Dni))
                {
                    MessageBox.Show("Ya existe un cliente con ese DNI.",
                      "DNI duplicado",
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Warning);
                    return;
                }

                _clientes.Add(nuevo);
                MessageBox.Show("Cliente añadido correctamente.",
                  "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── Eliminar cliente ──────────────────────────────────────

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            var cliente = dataGridView.CurrentRow.DataBoundItem as Cliente;
            if (cliente == null) return;

            var confirm = MessageBox.Show(
              $"¿Seguro que quieres eliminar a {cliente.Nombre} {cliente.Apellidos}?",
              "Confirmar eliminación",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
                _clientes.Remove(cliente);
        }

        // ── Persistir al cerrar ───────────────────────────────────

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _svc.GuardarEnFichero(_clientes.ToList());
            base.OnFormClosing(e);
        }

    }
}