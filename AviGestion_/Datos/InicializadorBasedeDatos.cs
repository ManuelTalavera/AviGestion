using System;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

public static class InicializadorBasedeDatos
{
    public static void Inicializar(string cadenaConexionMaster, string nombreBaseDatos, string recursoScript)
    {
        try
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexionMaster))
            {
                conexion.Open();

                // 1. Verificar si la base de datos ya existe
                string queryVerificar = $"SELECT database_id FROM sys.databases WHERE name = '{nombreBaseDatos}'";
                using (SqlCommand cmdVerificar = new SqlCommand(queryVerificar, conexion))
                {
                    var resultado = cmdVerificar.ExecuteScalar();
                    if (resultado != null)
                    {
                        // Si ya existe, no toca nada
                        return;
                    }
                }

                // 2. Si no existe, leer el script incrustado bloque por bloque (separando por GO)
                var assembly = Assembly.GetExecutingAssembly();
                using (Stream stream = assembly.GetManifestResourceStream(recursoScript))
                {
                    if (stream == null)
                    {
                        throw new FileNotFoundException($"No se encontró el recurso incrustado: {recursoScript}");
                    }

                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string contenidoScript = reader.ReadToEnd();

                        // Separar el script usando expresiones regulares buscando la palabra "GO"
                        string[] comandos = Regex.Split(contenidoScript, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                        foreach (string comando in comandos)
                        {
                            if (!string.IsNullOrWhiteSpace(comando))
                            {
                                using (SqlCommand cmdEjecutar = new SqlCommand(comando, conexion))
                                {
                                    cmdEjecutar.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            // Error de conexión común (Servidor no encontrado o inaccesible)
            if (ex.Number == -1 || ex.Number == 2 || ex.Number == 53)
            {
                throw new Exception("No se encontró SQL Server en esta PC.");
            }
            throw;
        }
    }
}
