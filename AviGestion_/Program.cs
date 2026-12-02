using AviGestion_.Interfaz;
using AviGestion_.Logica;
using AviGestion_.Seguridad;
using AviGestion_.Datos; // <--- AGREGÁ ESTA LÍNEA AQUÍ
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

            // ==========================================
            // PASO 3: INICIALIZACIÓN DE LA BASE DE DATOS
            // ==========================================
            try
            {
                string cnxMaster = ConfigurationManager.ConnectionStrings["CnxMaster"].ConnectionString;
                string nombreBD = "AviGestion";

                // Ruta del recurso incrustado en la raíz del proyecto
                string recursoScript = "AviGestion_.Resources.CrearBasedeDatos.sql";

                // Ahora sí lo va a reconocer sin errores gracias al using de arriba
                InicializadorBasedeDatos.Inicializar(cnxMaster, nombreBD, recursoScript);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ==========================================
            // LOGICA EXISTENTE
            // ==========================================
            MigracionContrasenas.Ejecutar();
            BackupLogica.IniciarBackupAutomatico();

            Application.Run(new Form1());
        }
    }
}
