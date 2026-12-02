using AviGestion_.Datos;
using AviGestion_.Interfaz;
using AviGestion_.Logica;
using AviGestion_.Seguridad;
using System;
using System.Configuration;
using System.Windows.Forms;

namespace AviGestion_
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Título de las ventanas: los formularios que no tienen un Text propio muestran el nombre
            // de su clase (por ejemplo "FormMenu"). Acá se les pone el nombre del sistema.
            Application.Idle += (s, e) =>
            {
                foreach (Form f in Application.OpenForms)
                {
                    if (string.IsNullOrWhiteSpace(f.Text) ||
                        string.Equals(f.Text, f.GetType().Name, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(f.Text, f.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        f.Text = "AviGestión";
                    }
                }
            };

            // Errores no controlados: quedan registrados como anomalías internas (no se cierra el sistema por eso).
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                AnomaliaLogica.RegistrarError("Error no controlado (pantalla)", e.Exception);
                MessageBox.Show("Ocurrió un error inesperado y quedó registrado como anomalía.\n\n" + e.Exception.Message,
                    "AviGestión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Exception ex = e.ExceptionObject as Exception;
                if (ex != null) AnomaliaLogica.RegistrarError("Error no controlado (sistema)", ex);
            };

            // ==========================================
            // INICIALIZACIÓN DE LA BASE DE DATOS
            // (si no existe en esta PC, la crea con el script incrustado)
            // ==========================================
            try
            {
                string cnxMaster = ConfigurationManager.ConnectionStrings["CnxMaster"].ConnectionString;
                string nombreBD = "AviGestion";
                string recursoScript = "AviGestion_.Resources.CrearBasedeDatos.sql";

                InicializadorBasedeDatos.Inicializar(cnxMaster, nombreBD, recursoScript);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ==========================================
            // LÓGICA EXISTENTE
            // ==========================================
            MigracionContrasenas.Ejecutar();   // pasa a SHA256 las contraseñas que estén en texto plano

            // Control de integridad: la primera vez crea la línea base; siempre verifica si alguien tocó la base por fuera.
            IntegridadLogica.InicializarLineaBase();
            ResultadoIntegridad integridad = IntegridadLogica.Verificar("Sistema", false);
            if (integridad.CantidadExternas > 0)
            {
                MessageBox.Show("Se detectaron " + integridad.CantidadExternas + " anomalía(s) de integridad: " +
                    "hay datos de la base que fueron modificados, agregados o eliminados por fuera del sistema.\n\n" +
                    "Un administrador puede revisarlas en la Bitácora (módulo Integridad).",
                    "AviGestión - Integridad de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            BackupLogica.IniciarBackupAutomatico();

            Application.Run(new Form1());
        }
    }
}