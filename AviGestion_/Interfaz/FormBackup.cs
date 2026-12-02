using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using AviGestion_.Logica;

namespace AviGestion_.UI
{
    public partial class FormBackup : Form
    {
        private BackupLogica logica = new BackupLogica();
        private Usuario usuarioActual;

        // Ruta del último backup generado en esta sesión de la pantalla.
        private string ultimaRutaBackup = null;

        public FormBackup(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
            this.Load += FormBackup_Load;
        }

        // Opción de las listas de configuración (texto que se ve + valor que se guarda)
        private class Opcion
        {
            public string Texto;
            public int Valor;
            public override string ToString() { return Texto; }
        }

        private void FormBackup_Load(object sender, EventArgs e)
        {
            CargarOpcionesConfiguracion();
            MostrarEstadoAutomatico();
        }

        private void CargarOpcionesConfiguracion()
        {
            cmbFrecuencia.Items.Clear();
            cmbFrecuencia.Items.Add(new Opcion { Texto = "Cada 6 horas", Valor = 6 });
            cmbFrecuencia.Items.Add(new Opcion { Texto = "Cada 12 horas", Valor = 12 });
            cmbFrecuencia.Items.Add(new Opcion { Texto = "Una vez por día", Valor = 24 });
            cmbFrecuencia.Items.Add(new Opcion { Texto = "Una vez por semana", Valor = 168 });

            cmbRetencion.Items.Clear();
            cmbRetencion.Items.Add(new Opcion { Texto = "7 días", Valor = 7 });
            cmbRetencion.Items.Add(new Opcion { Texto = "15 días", Valor = 15 });
            cmbRetencion.Items.Add(new Opcion { Texto = "30 días", Valor = 30 });
            cmbRetencion.Items.Add(new Opcion { Texto = "60 días", Valor = 60 });
            cmbRetencion.Items.Add(new Opcion { Texto = "90 días", Valor = 90 });
            cmbRetencion.Items.Add(new Opcion { Texto = "Nunca eliminar", Valor = 0 });

            SeleccionarValor(cmbFrecuencia, logica.HorasFrecuencia);
            SeleccionarValor(cmbRetencion, logica.DiasRetencion);
        }

        private void SeleccionarValor(ComboBox combo, int valor)
        {
            foreach (object item in combo.Items)
            {
                Opcion o = item as Opcion;
                if (o != null && o.Valor == valor)
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        // Texto de abajo: cómo está configurado el backup automático y cuándo fue el último.
        private void MostrarEstadoAutomatico()
        {
            try
            {
                string carpeta = logica.CarpetaBackupsAutomaticos();
                DateTime? ultimo = logica.UltimoBackupAutomatico();
                lblAutomatico.Text = "Backup automático: " + BackupLogica.DescribirFrecuencia(logica.HorasFrecuencia) +
                    " mientras el sistema está abierto; " + BackupLogica.DescribirRetencion(logica.DiasRetencion) + ".\n" +
                    "Carpeta: " + carpeta + "   |   Último: " +
                    (ultimo.HasValue ? ultimo.Value.ToString("dd/MM/yyyy HH:mm") : "todavía no se generó ninguno");
            }
            catch
            {
                lblAutomatico.Text = "Backup automático: activo mientras el sistema está abierto.";
            }
        }

        private void btnGuardarConfig_Click(object sender, EventArgs e)
        {
            Opcion frecuencia = cmbFrecuencia.SelectedItem as Opcion;
            Opcion retencion = cmbRetencion.SelectedItem as Opcion;
            if (frecuencia == null || retencion == null)
            {
                lblConfigResultado.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
                lblConfigResultado.Text = "✗ Elegí la frecuencia y los días de conservación.";
                return;
            }

            try
            {
                logica.GuardarConfiguracion(frecuencia.Valor, retencion.Valor, usuarioActual.Nombre, usuarioActual.Rol);

                lblConfigResultado.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
                lblConfigResultado.Text = "✓ Configuración guardada. Se aplica desde ahora.";
                MostrarEstadoAutomatico();
            }
            catch (Exception ex)
            {
                lblConfigResultado.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
                lblConfigResultado.Text = "✗ " + ex.Message;
            }
        }

        private void btnSeleccionarCarpeta_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                txtCarpeta.Text = folderBrowserDialog1.SelectedPath;
        }

        private void btnGenerarBackup_Click(object sender, EventArgs e)
        {
            try
            {

                ultimaRutaBackup = null;
                btnDescargarBackup.Enabled = false;

                lblResultado.ForeColor = System.Drawing.Color.FromArgb(46, 92, 45);
                lblResultado.Text = "Generando backup, por favor espere...";
                Application.DoEvents();

                string ruta = logica.GenerarBackup(txtCarpeta.Text, usuarioActual.Nombre, usuarioActual.Rol);

                ultimaRutaBackup = ruta;
                btnDescargarBackup.Enabled = true;

                lblResultado.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
                lblResultado.Text = $"✓ Backup generado correctamente en:\n{ruta}";
            }
            catch (Exception ex)
            {
                lblResultado.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
                lblResultado.Text = "✗ " + ex.Message;
            }
        }

        private void btnDescargarBackup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ultimaRutaBackup))
            {
                MessageBox.Show("Primero generá un backup para poder descargarlo.", "Descargar backup",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!File.Exists(ultimaRutaBackup))
            {
                MessageBox.Show(
                    "No se encontró el archivo de backup en:\n" + ultimaRutaBackup +
                    "\n\nSi la base de datos está en otro equipo (servidor), el archivo quedó guardado en ese equipo.",
                    "Descargar backup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Descargar copia del backup";
                dlg.FileName = Path.GetFileName(ultimaRutaBackup);
                dlg.Filter = "Backup de SQL Server (*.bak)|*.bak|Todos los archivos (*.*)|*.*";
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                dlg.OverwritePrompt = true;

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    string origen = Path.GetFullPath(ultimaRutaBackup);
                    string destino = Path.GetFullPath(dlg.FileName);

                    if (string.Equals(origen, destino, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("El backup ya se encuentra en esa ubicación. Elegí otra carpeta para la copia.",
                            "Descargar backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    File.Copy(origen, destino, true);

                    lblResultado.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
                    lblResultado.Text = $"✓ Copia del backup descargada en:\n{destino}";
                }
                catch (Exception ex)
                {
                    lblResultado.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
                    lblResultado.Text = "✗ No se pudo descargar la copia: " + ex.Message;
                }
            }
        }


        private void btnExaminarArchivo_Click(object sender, EventArgs e)
        {
            try { openFileDialog1.InitialDirectory = logica.CarpetaBackupsAutomaticos(); } catch { }

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                txtArchivoRestaurar.Text = openFileDialog1.FileName;
        }

        private async void btnRestaurarBackup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArchivoRestaurar.Text))
            {
                MessageBox.Show("Primero seleccioná el archivo de backup (.bak) que querés restaurar.",
                    "Restaurar backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmacion = MessageBox.Show(
                "Se van a REEMPLAZAR todos los datos actuales del sistema por los de esta copia:\n\n" +
                txtArchivoRestaurar.Text + "\n\n" +
                "Los cambios hechos después de esa copia se perderán (antes se guarda una copia de lo actual).\n" +
                "Al terminar, el sistema se reiniciará.\n\n¿Desea continuar?",
                "Confirmar restauración", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (confirmacion != DialogResult.Yes) return;

            string archivo = txtArchivoRestaurar.Text;
            string nombre = usuarioActual.Nombre;
            string rol = usuarioActual.Rol;

            Habilitar(false);
            lblResultado.ForeColor = System.Drawing.Color.FromArgb(46, 92, 45);
            lblResultado.Text = "Restaurando backup, por favor espere... (no cierre el sistema)";

            try
            {
                await Task.Run(() => logica.RestaurarBackup(archivo, nombre, rol));

                MessageBox.Show("La base de datos se restauró correctamente.\nEl sistema se reiniciará para cargar los datos restaurados.",
                    "Restaurar backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Application.Restart();
            }
            catch (Exception ex)
            {
                lblResultado.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
                lblResultado.Text = "✗ " + ex.Message;
                Habilitar(true);
            }
        }

        private void Habilitar(bool habilitado)
        {
            btnGenerarBackup.Enabled = habilitado;
            btnSeleccionarCarpeta.Enabled = habilitado;
            btnExaminarArchivo.Enabled = habilitado;
            btnRestaurarBackup.Enabled = habilitado;
            btnDescargarBackup.Enabled = habilitado && !string.IsNullOrEmpty(ultimaRutaBackup);
            btnGuardarConfig.Enabled = habilitado;
        }
    }
}