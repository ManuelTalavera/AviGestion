using System;
using System.Windows.Forms;
using AviGestion_.Logica;

namespace AviGestion_.UI
{
    public partial class FormBitacora : Form
    {
        private BitacoraLogica logica = new BitacoraLogica();
        private Usuario usuarioActual;

        public FormBitacora(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
            ConfigurarPlaceholderBuscar();
            ConfigurarIntegridad();
            this.Load += FormBitacora_Load;
        }



        private const string PH_BUSCAR = "Buscar por usuario...";
        private bool inicializando = true;


        private string TextoBusqueda
        {
            get { return txtBuscarUsuario.Text == PH_BUSCAR ? "" : txtBuscarUsuario.Text; }
        }

        private void PonerPlaceholder()
        {
            txtBuscarUsuario.Text = PH_BUSCAR;
            txtBuscarUsuario.ForeColor = System.Drawing.Color.Gray;
        }

        private void ConfigurarPlaceholderBuscar()
        {
            PonerPlaceholder();

            txtBuscarUsuario.Enter += (s, e) =>
            {
                if (txtBuscarUsuario.Text == PH_BUSCAR)
                {
                    txtBuscarUsuario.Text = "";
                    txtBuscarUsuario.ForeColor = System.Drawing.Color.Black;
                }
            };

            txtBuscarUsuario.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBuscarUsuario.Text))
                    PonerPlaceholder();
            };
        }

        // ---- Integridad: filtros nuevos y botón "Verificar integridad" ----
        private void ConfigurarIntegridad()
        {
            // Módulo y acciones con los que el control de integridad deja sus registros
            cmbModulo.Items.Add("Integridad");
            cmbAccion.Items.AddRange(new object[] {
                "Línea base", "Anomalía de integridad", "Verificación de integridad",
                "Anomalía resuelta", "Error interno" });

            // Botón al lado de "Limpiar filtros"
            Button btn = new Button();
            btn.Text = "Verificar integridad";
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 92, 45);
            btn.BackColor = System.Drawing.Color.FromArgb(46, 92, 45);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.Size = new System.Drawing.Size(160, btnLimpiarFiltros.Height);
            btn.Location = new System.Drawing.Point(btnLimpiarFiltros.Right + 10, btnLimpiarFiltros.Top);
            btn.Click += btnVerificarIntegridad_Click;
            btnLimpiarFiltros.Parent.Controls.Add(btn);

            // Doble clic en una fila: muestra el detalle completo
            dgvBitacora.CellDoubleClick += dgvBitacora_CellDoubleClick;
        }

        private void dgvBitacora_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvBitacora.Rows[e.RowIndex];
            string texto =
                "Fecha:   " + fila.Cells["colFecha"].FormattedValue + Environment.NewLine +
                "Usuario: " + fila.Cells["colUsuario"].FormattedValue + Environment.NewLine +
                "Acción:  " + fila.Cells["colAccion"].FormattedValue + Environment.NewLine +
                "Módulo:  " + fila.Cells["colModulo"].FormattedValue + Environment.NewLine + Environment.NewLine +
                "Detalle:" + Environment.NewLine + fila.Cells["colDetalle"].FormattedValue;
            MessageBox.Show(texto, "Detalle del registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnVerificarIntegridad_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                ResultadoIntegridad r = IntegridadLogica.Verificar(usuarioActual.Nombre, true);
                if (r.Correcto)
                    MessageBox.Show("Verificación correcta: " + r.TablasVerificadas + " tablas y " +
                        r.RegistrosVerificados + " registros sin alteraciones.",
                        "Integridad", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Se detectaron " + r.Hallazgos.Count + " anomalía(s). " +
                        "Quedaron registradas en la bitácora (módulo Integridad).",
                        "Integridad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Integridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void FormBitacora_Load(object sender, EventArgs e)
        {
            cmbAccion.SelectedIndex = 0;
            cmbModulo.SelectedIndex = 0;
            inicializando = false;
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            DateTime? desde = chkFiltrarFecha.Checked ? dtpDesde.Value.Date : (DateTime?)null;
            DateTime? hasta = chkFiltrarFecha.Checked ? dtpHasta.Value.Date.AddDays(1).AddSeconds(-1) : (DateTime?)null;

            var lista = logica.Buscar(TextoBusqueda, cmbAccion.Text, cmbModulo.Text, desde, hasta);

            dgvBitacora.DataSource = null;
            dgvBitacora.DataSource = lista;

            if (dgvBitacora.Columns.Count > 0)
                dgvBitacora.Columns["colFecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
        }

        private void Filtro_Changed(object sender, EventArgs e)
        {
            if (inicializando) return;
            CargarGrilla();
        }

        private void chkFiltrarFecha_CheckedChanged(object sender, EventArgs e)
        {
            dtpDesde.Enabled = chkFiltrarFecha.Checked;
            dtpHasta.Enabled = chkFiltrarFecha.Checked;
            CargarGrilla();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            PonerPlaceholder();
            cmbAccion.SelectedIndex = 0;
            cmbModulo.SelectedIndex = 0;
            chkFiltrarFecha.Checked = false;
            CargarGrilla();
        }
    }
}