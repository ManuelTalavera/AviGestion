using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace AviGestion_.Datos
{
    public class Anomalia
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }          // Interna (errores del sistema) o Externa (cambios por fuera del sistema)
        public string Severidad { get; set; }     // Crítica, Alta o Media
        public string Origen { get; set; }
        public string Tabla { get; set; }
        public int? IdRegistro { get; set; }
        public string Descripcion { get; set; }
        public string Usuario { get; set; }
        public string Estado { get; set; }        // Abierta o Resuelta
        public int Repeticiones { get; set; }
        public DateTime? FechaResolucion { get; set; }
        public string ResueltaPor { get; set; }
    }

    // Usa los stored procedures SP_RegistrarAnomalia, SP_ListarAnomalias y SP_ResolverAnomalia.
    public class DatosAnomalia
    {
        // Devuelve true si es una anomalía nueva y false si ya había una igual abierta (en ese caso solo suma una repetición).
        public bool Registrar(string tipo, string severidad, string origen, string tabla, int? idRegistro,
            string descripcion, string usuario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("SP_RegistrarAnomalia", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Tipo", tipo);
                cmd.Parameters.AddWithValue("@Severidad", severidad);
                cmd.Parameters.AddWithValue("@Origen", Recortar(origen, 100));
                cmd.Parameters.AddWithValue("@Tabla", (object)tabla ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IdRegistro", idRegistro.HasValue ? (object)idRegistro.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion ?? "");
                cmd.Parameters.AddWithValue("@Usuario", Recortar(usuario ?? "Sistema", 50));

                SqlParameter esNueva = new SqlParameter("@EsNueva", SqlDbType.Bit);
                esNueva.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(esNueva);

                cn.Open();
                cmd.ExecuteNonQuery();
                return esNueva.Value != DBNull.Value && (bool)esNueva.Value;
            }
        }

        // tipo / estado en null = sin filtrar.
        public List<Anomalia> Listar(string tipo, string estado)
        {
            List<Anomalia> lista = new List<Anomalia>();
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("SP_ListarAnomalias", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Tipo", string.IsNullOrEmpty(tipo) ? (object)DBNull.Value : tipo);
                cmd.Parameters.AddWithValue("@Estado", string.IsNullOrEmpty(estado) ? (object)DBNull.Value : estado);
                cn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new Anomalia
                        {
                            Id = (int)r["Id"],
                            Fecha = (DateTime)r["Fecha"],
                            Tipo = r["Tipo"].ToString(),
                            Severidad = r["Severidad"].ToString(),
                            Origen = r["Origen"].ToString(),
                            Tabla = r["Tabla"] == DBNull.Value ? "" : r["Tabla"].ToString(),
                            IdRegistro = r["IdRegistro"] == DBNull.Value ? (int?)null : (int)r["IdRegistro"],
                            Descripcion = r["Descripcion"].ToString(),
                            Usuario = r["Usuario"].ToString(),
                            Estado = r["Estado"].ToString(),
                            Repeticiones = (int)r["Repeticiones"],
                            FechaResolucion = r["FechaResolucion"] == DBNull.Value ? (DateTime?)null : (DateTime)r["FechaResolucion"],
                            ResueltaPor = r["ResueltaPor"] == DBNull.Value ? "" : r["ResueltaPor"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public void Resolver(int id, string usuario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("SP_ResolverAnomalia", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Usuario", Recortar(usuario ?? "Sistema", 50));
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static string Recortar(string texto, int largo)
        {
            if (texto == null) return "";
            return texto.Length <= largo ? texto : texto.Substring(0, largo);
        }
    }
}