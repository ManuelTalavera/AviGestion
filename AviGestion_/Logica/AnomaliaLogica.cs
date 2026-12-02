using System;
using System.Collections.Generic;
using System.IO;
using AviGestion_.Datos;

namespace AviGestion_.Logica
{
    // Registro de anomalías del sistema.
    //   Externa: alguien tocó la base por fuera del sistema (lo detecta el dígito verificador).
    //   Interna: falló algo dentro del sistema (errores no controlados, fallas de bitácora, etc.).
    // Nunca lanza excepciones: registrar una anomalía no puede romper lo que el usuario estaba haciendo.
    // Si la base de datos no responde, la anomalía se guarda en un archivo de texto.
    public static class AnomaliaLogica
    {
        public const string EXTERNA = "Externa";
        public const string INTERNA = "Interna";

        // Códigos de errores internos.
        public const string COD_ERROR_PANTALLA = "INT-001";   // error no controlado en una pantalla
        public const string COD_ERROR_SISTEMA = "INT-002";    // error no controlado del sistema
        public const string COD_ERROR_BITACORA = "INT-003";   // falló la escritura en la bitácora
        public const string COD_ERROR_INTEGRIDAD = "INT-004"; // falló el control de integridad
        public const string COD_ERROR_GENERAL = "INT-999";    // cualquier otro error interno

        private static string CodigoDe(string origen)
        {
            string o = origen ?? "";
            if (o.StartsWith("Error no controlado (pantalla")) return COD_ERROR_PANTALLA;
            if (o.StartsWith("Error no controlado (sistema")) return COD_ERROR_SISTEMA;
            if (o.StartsWith("Bitácora")) return COD_ERROR_BITACORA;
            if (o.StartsWith("Integridad")) return COD_ERROR_INTEGRIDAD;
            return COD_ERROR_GENERAL;
        }

        private static readonly DatosAnomalia datos = new DatosAnomalia();

        // Evita un ciclo: si la bitácora falla, el error se registra pero no se vuelve a intentar escribir en la bitácora.
        [ThreadStatic]
        private static bool escribiendoBitacora;

        // Devuelve true si es una anomalía nueva (no repetida).
        public static bool Registrar(string tipo, string severidad, string origen, string tabla,
            int? idRegistro, string descripcion, string usuario)
        {
            try
            {
                return datos.Registrar(tipo, severidad, origen, tabla, idRegistro, descripcion, usuario);
            }
            catch (Exception ex)
            {
                EscribirEnArchivo(tipo, severidad, origen, tabla, idRegistro, descripcion, usuario, ex.Message);
                return true;
            }
        }

        public static void RegistrarError(string origen, Exception ex, string usuario = "Sistema")
        {
            if (ex == null) return;
            string detalle = "[" + CodigoDe(origen) + "] " + ex.GetType().Name + ": " + ex.Message;
            string pila = ex.StackTrace;
            if (!string.IsNullOrEmpty(pila))
            {
                string primera = pila.Split('\n')[0].Trim();
                detalle += " | " + primera;
            }
            bool nueva = Registrar(INTERNA, "Media", origen, null, null, detalle, usuario);

            // Los errores internos nuevos también quedan en la bitácora (módulo Integridad).
            if (nueva && !escribiendoBitacora)
            {
                escribiendoBitacora = true;
                try
                {
                    string texto = origen + ": " + detalle;
                    BitacoraLogica.Registrar(usuario, "Error interno", "Integridad",
                        texto.Length <= 300 ? texto : texto.Substring(0, 300));
                }
                finally
                {
                    escribiendoBitacora = false;
                }
            }
        }

        public static List<Anomalia> Listar(string tipo, string estado)
        {
            return datos.Listar(tipo, estado);
        }

        public static void Resolver(int id, string usuario)
        {
            datos.Resolver(id, usuario);
        }

        private static void EscribirEnArchivo(string tipo, string severidad, string origen, string tabla,
            int? idRegistro, string descripcion, string usuario, string motivo)
        {
            try
            {
                string carpeta = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "AviGestion");
                Directory.CreateDirectory(carpeta);
                string linea = string.Format("{0:yyyy-MM-dd HH:mm:ss} | {1} | {2} | {3} | {4} | {5} | {6} | {7} | (no se pudo guardar en la base: {8}){9}",
                    DateTime.Now, tipo, severidad, origen, tabla, idRegistro, usuario, descripcion, motivo, Environment.NewLine);
                File.AppendAllText(Path.Combine(carpeta, "anomalias.log"), linea);
            }
            catch
            {
                // Último recurso: no hay donde registrar. Se ignora para no interrumpir el sistema.
            }
        }
    }
}