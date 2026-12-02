using System;
using System.Drawing;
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

        // Solo estos roles pueden aceptar cambios hechos por fuera del sistema (igual que en IntegridadLogica.Restablecer).
        private bool EsAdministrador
        {
            get
            {
                return usuarioActual != null &&
                       (usuarioActual.Rol == "Administrador" || usuarioActual.Rol == "Desarrollador");
            }
        }

        // ---- Integridad: filtros nuevos y botones "Verificar integridad" / "Aceptar cambios" ----
        private void ConfigurarIntegridad()
        {
            // Módulo y acciones con los que el control de integridad deja sus registros
            cmbModulo.Items.Add("Integridad");
            cmbAccion.Items.AddRange(new object[] {
                "Línea base", "Anomalía de integridad", "Verificación de integridad",
                "Anomalía resuelta", "Error interno" });

            // Los botones van en la primera fila, a la derecha de los combos (ahí hay espacio libre).
            Control contenedor = cmbModulo.Parent;
            int alto = 30;
            int izquierda = Math.Max(cmbAccion.Right, cmbModulo.Right) + 15;
            int arriba = cmbModulo.Top + (cmbModulo.Height - alto) / 2;

            // Botón "Verificar integridad"
            Button btn = new Button();
            btn.Text = "Verificar integridad";
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 92, 45);
            btn.BackColor = System.Drawing.Color.FromArgb(46, 92, 45);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.Size = new System.Drawing.Size(160, alto);
            btn.Location = new System.Drawing.Point(izquierda, arriba);
            btn.Click += btnVerificarIntegridad_Click;
            contenedor.Controls.Add(btn);
            btn.BringToFront();

            // Botón "Aceptar cambios": solo para administradores
            if (EsAdministrador)
            {
                Button btnAceptar = new Button();
                btnAceptar.Text = "Aceptar cambios";
                btnAceptar.FlatStyle = FlatStyle.Flat;
                btnAceptar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(150, 90, 20);
                btnAceptar.BackColor = System.Drawing.Color.FromArgb(150, 90, 20);
                btnAceptar.ForeColor = System.Drawing.Color.White;
                btnAceptar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                btnAceptar.Size = new System.Drawing.Size(150, alto);
                btnAceptar.Location = new System.Drawing.Point(btn.Right + 10, arriba);
                btnAceptar.Click += btnAceptarCambios_Click;
                contenedor.Controls.Add(btnAceptar);
                btnAceptar.BringToFront();
            }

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
            MostrarDetalle("Detalle del registro", texto);
        }

        // Ventana con scroll: el detalle de integridad (qué había antes y qué hay ahora) puede ser largo.
        private void MostrarDetalle(string titulo, string texto)
        {
            using (Form f = new Form())
            {
                f.Text = titulo;
                f.StartPosition = FormStartPosition.CenterParent;
                f.Size = new Size(760, 540);
                f.MinimizeBox = false;
                f.ShowInTaskbar = false;

                TextBox txt = new TextBox();
                txt.Multiline = true;
                txt.ReadOnly = true;
                txt.ScrollBars = ScrollBars.Vertical;
                txt.Dock = DockStyle.Fill;
                txt.Font = new Font("Consolas", 10F);
                txt.BackColor = Color.White;
                txt.Text = texto;

                Button btnCerrar = new Button();
                btnCerrar.Text = "Aceptar";
                btnCerrar.Dock = DockStyle.Bottom;
                btnCerrar.Height = 38;
                btnCerrar.Click += (s, e) => f.Close();

                f.Controls.Add(txt);
                f.Controls.Add(btnCerrar);
                f.AcceptButton = btnCerrar;
                f.Shown += (s, e) => txt.Select(0, 0);
                f.ShowDialog(this);
            }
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
                        "Quedaron registradas en la bitácora (módulo Integridad). " +
                        "Haga doble clic en el registro para ver qué cambió.",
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

        private void btnAceptarCambios_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show(
                "Se van a aceptar como correctos los datos que hay hoy en la base (productos y usuarios) " +
                "y se darán por resueltas las anomalías abiertas.\n\n" +
                "Hágalo solo si revisó el detalle de lo que cambió y los datos actuales son los correctos.\n\n" +
                "¿Desea continuar?",
                "Aceptar cambios", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (resp != DialogResult.Yes) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                IntegridadLogica.Restablecer(usuarioActual.Nombre, usuarioActual.Rol);
                MessageBox.Show("Listo: se aceptaron los datos actuales y las anomalías quedaron resueltas.",
                    "Integridad", MessageBoxButtons.OK, MessageBoxIcon.Information);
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