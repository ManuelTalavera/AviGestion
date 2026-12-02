using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using AviGestion_.Datos;

namespace AviGestion_.Logica
{
    public class BackupLogica
    {
        private DatosBackup datos = new DatosBackup();

        // CONFIGURACIÓN DEL BACKUP AUTOMÁTICO
        // Se elige desde la pantalla de Backup y se guarda en la tabla Configuracion.
        // Si todavía no está configurado (o la base no responde) se usan estos valores.
        public const int FRECUENCIA_POR_DEFECTO_HORAS = 24;
        public const int RETENCION_POR_DEFECTO_DIAS = 30;

        // Cada cuántas horas se genera una copia automática.
        public static readonly int[] FRECUENCIAS_PERMITIDAS = { 6, 12, 24, 168 };
        // Cuántos días se conservan las copias automáticas (0 = nunca se eliminan).
        public static readonly int[] RETENCIONES_PERMITIDAS = { 0, 7, 15, 30, 60, 90 };

        private static int ocupado = 0;
        private static Timer temporizadorAutomatico;

        // ---------- Configuración ----------

        public static int FrecuenciaHoras()
        {
            return LeerEntero(DatosBackup.CLAVE_FRECUENCIA_HORAS, FRECUENCIA_POR_DEFECTO_HORAS, FRECUENCIAS_PERMITIDAS);
        }

        public static int RetencionDias()
        {
            return LeerEntero(DatosBackup.CLAVE_RETENCION_DIAS, RETENCION_POR_DEFECTO_DIAS, RETENCIONES_PERMITIDAS);
        }

        private static int LeerEntero(string clave, int porDefecto, int[] permitidos)
        {
            try
            {
                string valor = new DatosBackup().LeerConfiguracion(clave);
                int n;
                if (int.TryParse(valor, out n) && Array.IndexOf(permitidos, n) >= 0) return n;
            }
            catch
            {
                // Sin configuración o sin conexión: se usa el valor por defecto.
            }
            return porDefecto;
        }

        public void GuardarConfiguracion(int frecuenciaHoras, int retencionDias, string usuarioActual, string rolActual)
        {
            ValidarAdministrador(rolActual);

            if (Array.IndexOf(FRECUENCIAS_PERMITIDAS, frecuenciaHoras) < 0)
                throw new Exception("La frecuencia elegida no es válida.");
            if (Array.IndexOf(RETENCIONES_PERMITIDAS, retencionDias) < 0)
                throw new Exception("El tiempo de conservación elegido no es válido.");

            try
            {
                datos.GuardarConfiguracion(DatosBackup.CLAVE_FRECUENCIA_HORAS, frecuenciaHoras.ToString());
                datos.GuardarConfiguracion(DatosBackup.CLAVE_RETENCION_DIAS, retencionDias.ToString());
            }
            catch (Exception ex)
            {
                BitacoraLogica.Registrar(usuarioActual, "Backup", "Backup", $"Error al guardar la configuración del backup: {ex.Message}");
                throw new Exception("No se pudo guardar la configuración: " + ex.Message);
            }

            BitacoraLogica.Registrar(usuarioActual, "Backup", "Backup",
                "Configuración del backup automático: " + DescribirFrecuencia(frecuenciaHoras) +
                "; " + DescribirRetencion(retencionDias) + ".");
        }

        public static string DescribirFrecuencia(int horas)
        {
            if (horas == 6) return "se genera una copia cada 6 horas";
            if (horas == 12) return "se genera una copia cada 12 horas";
            if (horas == 168) return "se genera una copia una vez por semana";
            return "se genera una copia una vez por día";
        }

        public static string DescribirRetencion(int dias)
        {
            return dias <= 0 ? "las copias automáticas no se eliminan" : "se conservan " + dias + " días";
        }

        // ---------- Carpeta de las copias automáticas ----------
        // SQL Server y el usuario de Windows tienen permiso en esta carpeta, así que la aplicación
        // puede leer, copiar y borrar los backups que SQL Server genera ahí.
        private static string CarpetaCompartida()
        {
            string carpeta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "AviGestion", "Backups");
            Directory.CreateDirectory(carpeta);
            try
            {
                DirectoryInfo di = new DirectoryInfo(carpeta);
                DirectorySecurity seguridad = di.GetAccessControl();
                SecurityIdentifier todos = new SecurityIdentifier(WellKnownSidType.WorldSid, null);
                seguridad.AddAccessRule(new FileSystemAccessRule(todos, FileSystemRights.Modify,
                    InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                    PropagationFlags.None, AccessControlType.Allow));
                di.SetAccessControl(seguridad);
            }
            catch { }
            return carpeta;
        }

        // Detecta el error 3201 / "Operating system error 5 (Acceso denegado)" de SQL Server.
        private static bool EsErrorDePermisos(Exception ex)
        {
            string m = ex.Message ?? "";
            return m.IndexOf("error 5", StringComparison.OrdinalIgnoreCase) >= 0
                || m.IndexOf("Acceso denegado", StringComparison.OrdinalIgnoreCase) >= 0
                || m.IndexOf("Access is denied", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // ---------- Backup manual ----------

        public string GenerarBackup(string carpetaDestino, string usuarioActual, string rolActual)
        {
            ValidarAdministrador(rolActual);

            if (string.IsNullOrWhiteSpace(carpetaDestino) || !Directory.Exists(carpetaDestino))
                throw new Exception("Seleccioná una carpeta de destino válida.");

            string nombreArchivo = $"AviGestion_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            string rutaCompleta = Path.Combine(carpetaDestino, nombreArchivo);

            try
            {
                datos.GenerarBackupCompleto(rutaCompleta);
            }
            catch (Exception ex)
            {
                if (!EsErrorDePermisos(ex))
                {
                    BitacoraLogica.Registrar(usuarioActual, "Backup", "Backup", $"Error al generar backup: {ex.Message}");
                    throw new Exception("Ocurrió un error al generar el backup: " + ex.Message);
                }

                // SQL Server escribe el .bak con SU cuenta de servicio, que no tiene permiso en carpetas
                // personales (Escritorio, Documentos...). Se genera en la carpeta compartida
                // y después la aplicación (que corre con el usuario de Windows) copia el archivo al destino.
                string rutaTemporal = Path.Combine(CarpetaCompartida(), nombreArchivo);
                try
                {
                    datos.GenerarBackupCompleto(rutaTemporal);
                }
                catch (Exception ex2)
                {
                    BitacoraLogica.Registrar(usuarioActual, "Backup", "Backup", $"Error al generar backup: {ex2.Message}");
                    throw new Exception("Ocurrió un error al generar el backup: " + ex2.Message);
                }

                try
                {
                    File.Copy(rutaTemporal, rutaCompleta, true);
                    try { File.Delete(rutaTemporal); } catch { }
                }
                catch
                {
                    // No se pudo copiar a la carpeta elegida: el backup queda en la carpeta compartida.
                    rutaCompleta = rutaTemporal;
                }
            }

            BitacoraLogica.Registrar(usuarioActual, "Backup", "Backup", $"Backup generado en: {rutaCompleta}");
            return rutaCompleta;
        }

        // ---------- Restaurar ----------
        // Reemplaza TODA la base de datos actual por el contenido del backup elegido.
        public void RestaurarBackup(string rutaArchivo, string usuarioActual, string rolActual)
        {
            ValidarAdministrador(rolActual);

            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new Exception("Seleccioná el archivo de backup (.bak) que querés restaurar.");
            if (!File.Exists(rutaArchivo))
                throw new Exception("No se encontró el archivo seleccionado.\n" +
                    "Si la base de datos está en otro equipo (servidor), el archivo tiene que estar en ese equipo.");

            if (Interlocked.Exchange(ref ocupado, 1) == 1)
                throw new Exception("Hay otro backup o restauración en curso. Esperá unos segundos e intentá de nuevo.");

            string copiaTemporal = null;
            try
            {
                // 1) El archivo tiene que ser un backup válido de AviGestion.
                //    Si SQL Server no tiene permiso para leerlo (por ejemplo, está en el Escritorio),
                //    se copia a la carpeta compartida y se usa esa copia.
                string archivo = rutaArchivo;
                try
                {
                    datos.ValidarArchivoBackup(archivo);
                }
                catch (Exception ex)
                {
                    if (!EsErrorDePermisos(ex)) throw;

                    copiaTemporal = Path.Combine(CarpetaCompartida(), "Restaurar_" + Path.GetFileName(rutaArchivo));
                    File.Copy(rutaArchivo, copiaTemporal, true);
                    archivo = copiaTemporal;
                    datos.ValidarArchivoBackup(archivo);
                }

                // 2) Copia de seguridad previa de lo que hay hoy, por si hay que volver atrás.
                string copiaPrevia = null;
                try
                {
                    copiaPrevia = Path.Combine(CarpetaCompartida(),
                        $"AviGestion_AntesDeRestaurar_{DateTime.Now:yyyyMMdd_HHmmss}.bak");
                    datos.GenerarBackupCompleto(copiaPrevia, "Copia previa a restauracion AviGestion");
                }
                catch { copiaPrevia = null; }   // si la base actual está dañada o no existe, se sigue igual

                // 3) Restauración.
                try
                {
                    datos.RestaurarBackup(archivo);
                }
                catch (Exception ex)
                {
                    BitacoraLogica.Registrar(usuarioActual, "Backup", "Backup", $"Error al restaurar backup: {ex.Message}");
                    throw new Exception("Ocurrió un error al restaurar el backup: " + ex.Message);
                }

                // Se registra DESPUÉS de restaurar: la bitácora de la base restaurada es la del backup.
                BitacoraLogica.Registrar(usuarioActual, "Backup", "Backup",
                    $"Base restaurada desde: {rutaArchivo}" +
                    (copiaPrevia != null ? $" | Copia previa guardada en: {copiaPrevia}" : ""));
            }
            finally
            {
                if (copiaTemporal != null)
                {
                    try { File.Delete(copiaTemporal); } catch { }
                }
                Interlocked.Exchange(ref ocupado, 0);
            }
        }

        // ---------- Backup automático ----------
        // Se llama una sola vez al iniciar la aplicación (Program.cs). Cada 15 minutos revisa cuándo fue
        // la última copia automática: si pasó el tiempo elegido en la pantalla de Backup, genera una nueva.
        // También elimina las copias que superan los días de conservación elegidos.
        public static void IniciarBackupAutomatico()
        {
            if (temporizadorAutomatico != null) return;
            temporizadorAutomatico = new Timer(_ => EjecutarBackupAutomaticoSiCorresponde(),
                null, TimeSpan.FromSeconds(20), TimeSpan.FromMinutes(15));
        }

        public static void EjecutarBackupAutomaticoSiCorresponde()
        {
            if (Interlocked.Exchange(ref ocupado, 1) == 1) return;
            try
            {
                var datos = new DatosBackup();

                // Si no se puede consultar el último backup, lanza error y no se genera nada (así no se repite sin parar).
                DateTime? ultimo = datos.FechaUltimoBackupAutomatico();
                int horas = FrecuenciaHoras();

                if (!ultimo.HasValue || (DateTime.Now - ultimo.Value).TotalHours >= horas)
                {
                    string ruta = Path.Combine(CarpetaCompartida(),
                        $"AviGestion_Auto_{DateTime.Now:yyyyMMdd_HHmmss}.bak");

                    datos.GenerarBackupCompleto(ruta, DatosBackup.NOMBRE_BACKUP_AUTOMATICO);
                    BitacoraLogica.Registrar("Sistema", "Backup", "Backup", $"Backup automático generado en: {ruta}");
                }

                BorrarBackupsViejos(CarpetaCompartida());
            }
            catch (Exception ex)
            {
                BitacoraLogica.Registrar("Sistema", "Backup", "Backup", $"Error en backup automático: {ex.Message}");
            }
            finally
            {
                Interlocked.Exchange(ref ocupado, 0);
            }
        }

        // Borra los backups automáticos que superan los días de conservación elegidos.
        // Solo toca archivos creados por el sistema (nombres AviGestion_Auto_*.bak y
        // AviGestion_AntesDeRestaurar_*.bak) dentro de la carpeta compartida.
        private static void BorrarBackupsViejos(string carpeta)
        {
            int dias = RetencionDias();
            if (dias <= 0) return;
            if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta)) return;

            DateTime limite = DateTime.Now.AddDays(-dias);
            int borrados = 0;

            foreach (string patron in new[] { "AviGestion_Auto_*.bak", "AviGestion_AntesDeRestaurar_*.bak" })
            {
                foreach (string archivo in Directory.GetFiles(carpeta, patron))
                {
                    try
                    {
                        if (File.GetLastWriteTime(archivo) < limite)
                        {
                            File.Delete(archivo);
                            borrados++;
                        }
                    }
                    catch
                    {
                        // Si un archivo no se puede borrar, se sigue con los demás.
                    }
                }
            }

            if (borrados > 0)
                BitacoraLogica.Registrar("Sistema", "Backup", "Backup",
                    $"Se borraron {borrados} backup(s) automático(s) con más de {dias} días.");
        }

        // ---------- Datos para mostrar en la pantalla de Backup ----------

        // Cantidad de días que se conservan los backups automáticos (0 = no se eliminan).
        public int DiasRetencion { get { return RetencionDias(); } }
        public int HorasFrecuencia { get { return FrecuenciaHoras(); } }

        public string CarpetaBackupsAutomaticos() { return CarpetaCompartida(); }
        public DateTime? UltimoBackupAutomatico() { return datos.UltimoBackupAutomatico(); }

        private void ValidarAdministrador(string rolActual)
        {
            if (rolActual != "Administrador" && rolActual != "Desarrollador")
                throw new Exception("No cuenta con los permisos necesarios para realizar esta operación.");
        }
    }
}