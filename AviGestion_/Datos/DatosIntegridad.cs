using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace AviGestion_.Datos
{
    // Una fila leída de la base: el texto que se usa para el dígito + sus campos por separado.
    public class FilaIntegridad
    {
        public string Texto;
        public List<KeyValuePair<string, string>> Campos = new List<KeyValuePair<string, string>>();
    }

    public class AnomaliaAbiertaInfo
    {
        public int Id;
        public string Tabla;
        public int? IdRegistro;
        public string Descripcion;
    }

    // Acceso a datos del control de integridad (dígitos verificadores).
    // Guarda los dígitos en las tablas DigitoVerificadorRegistro (un DVH por fila) y
    // DigitoVerificadorTabla (un DVV por tabla), y lee las filas reales de las tablas controladas.
    // Además guarda una copia de cada fila legítima (DigitoVerificadorSnapshot) para poder mostrar
    // qué había antes cuando alguien modifica la base por fuera del sistema.
    public class DatosIntegridad
    {
        // Tablas que el sistema vigila. Para sumar otra: agregarla acá y en ConsultaDe().
        public static readonly string[] TablasControladas = { "Productos", "Usuarios" };

        // Columnas que forman parte del dígito de cada tabla.
        private static string ConsultaDe(string tabla, out string columnaId)
        {
            switch (tabla)
            {
                case "Productos":
                    columnaId = "Id";
                    return "SELECT Id, Codigo, Descripcion, Precio, Stock, Estado, StockMinimo, StockMaximo FROM Productos";
                case "Usuarios":
                    columnaId = "idUsuario";
                    return "SELECT idUsuario, Nombre, Apellido, Contrasena, Rol, Mail FROM Usuarios";
                default:
                    throw new ArgumentException("Tabla no controlada: " + tabla);
            }
        }

        // ---------- Esquema ----------

        // Crea la tabla de copias (si falta) y agranda Bitacora.Detalle (antes 500 caracteres) para que entre el detalle completo.
        // Devuelve true si Bitacora.Detalle quedó sin límite de largo.
        public bool AsegurarEsquema()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    @"IF OBJECT_ID(N'dbo.DigitoVerificadorSnapshot', N'U') IS NULL
                      CREATE TABLE dbo.DigitoVerificadorSnapshot (
                          Tabla      NVARCHAR(50)  NOT NULL,
                          IdRegistro INT           NOT NULL,
                          Contenido  NVARCHAR(MAX) NOT NULL,
                          CONSTRAINT PK_DigitoVerificadorSnapshot PRIMARY KEY (Tabla, IdRegistro)
                      )", cn))
                {
                    cmd.ExecuteNonQuery();
                }

                try
                {
                    using (SqlCommand cmd = new SqlCommand(
                        @"IF EXISTS (SELECT 1 FROM sys.columns
                                     WHERE object_id = OBJECT_ID(N'dbo.Bitacora') AND name = N'Detalle' AND max_length <> -1)
                              ALTER TABLE dbo.Bitacora ALTER COLUMN Detalle NVARCHAR(MAX) NULL", cn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                catch
                {
                    // Si no hay permisos para modificar la tabla, el detalle se recorta a 500 caracteres.
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                                               WHERE object_id = OBJECT_ID(N'dbo.Bitacora') AND name = N'Detalle' AND max_length = -1)
                                  THEN 1 ELSE 0 END", cn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                }
            }
        }

        // Ids de los productos que tiene un pedido (el detalle guarda la descripción del producto).
        public List<int> IdsProductosDePedido(int idPedido)
        {
            List<int> ids = new List<int>();
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT DISTINCT p.Id FROM Productos p
                  INNER JOIN DetallePedidoCompra d ON d.Producto = p.Descripcion
                  WHERE d.Id_Pedido = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", idPedido);
                cn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read()) ids.Add(r.GetInt32(0));
                }
            }
            return ids;
        }

        public bool ExisteTabla(string tabla)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT CASE WHEN OBJECT_ID(@tabla, 'U') IS NULL THEN 0 ELSE 1 END", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", "dbo." + tabla);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        // Devuelve Id -> fila (texto para el dígito + campos por separado).
        public Dictionary<int, FilaIntegridad> LeerFilas(string tabla, int? id = null)
        {
            string columnaId;
            string sql = ConsultaDe(tabla, out columnaId);
            if (id.HasValue) sql += " WHERE " + columnaId + " = @id";

            Dictionary<int, FilaIntegridad> filas = new Dictionary<int, FilaIntegridad>();
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                if (id.HasValue) cmd.Parameters.AddWithValue("@id", id.Value);
                cn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        StringBuilder sb = new StringBuilder(tabla);
                        FilaIntegridad fila = new FilaIntegridad();
                        for (int i = 0; i < r.FieldCount; i++)
                        {
                            string t = Texto(r.GetValue(i));
                            sb.Append('|');
                            sb.Append(t);
                            fila.Campos.Add(new KeyValuePair<string, string>(r.GetName(i), t));
                        }
                        fila.Texto = sb.ToString();
                        filas[Convert.ToInt32(r.GetValue(0))] = fila;
                    }
                }
            }
            return filas;
        }

        // Devuelve Id -> texto de la fila (con las columnas que cuentan para el dígito).
        public Dictionary<int, string> LeerRegistros(string tabla, int? id = null)
        {
            Dictionary<int, string> resultado = new Dictionary<int, string>();
            foreach (KeyValuePair<int, FilaIntegridad> kv in LeerFilas(tabla, id))
                resultado[kv.Key] = kv.Value.Texto;
            return resultado;
        }

        private static string Texto(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            if (valor is decimal) return ((decimal)valor).ToString("0.00", CultureInfo.InvariantCulture);
            return Convert.ToString(valor, CultureInfo.InvariantCulture);
        }

        // ---------- Dígitos guardados ----------

        public Dictionary<int, long> LeerControl(string tabla)
        {
            Dictionary<int, long> control = new Dictionary<int, long>();
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT IdRegistro, DVH FROM DigitoVerificadorRegistro WHERE Tabla = @tabla", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        control[r.GetInt32(0)] = r.GetInt64(1);
                }
            }
            return control;
        }

        public void GuardarControl(string tabla, int id, long dvh)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE DigitoVerificadorRegistro SET DVH = @dvh WHERE Tabla = @tabla AND IdRegistro = @id;
                  IF @@ROWCOUNT = 0
                      INSERT INTO DigitoVerificadorRegistro (Tabla, IdRegistro, DVH) VALUES (@tabla, @id, @dvh);", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@dvh", dvh);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void QuitarControl(string tabla, int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM DigitoVerificadorRegistro WHERE Tabla = @tabla AND IdRegistro = @id", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void BorrarControlDeTabla(string tabla)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM DigitoVerificadorRegistro WHERE Tabla = @tabla", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public long? LeerDVV(string tabla)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT DVV FROM DigitoVerificadorTabla WHERE Tabla = @tabla", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cn.Open();
                object r = cmd.ExecuteScalar();
                if (r == null || r == DBNull.Value) return null;
                return Convert.ToInt64(r);
            }
        }

        public void GuardarDVV(string tabla, long dvv, int cantidad)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE DigitoVerificadorTabla SET DVV = @dvv, Cantidad = @cantidad, FechaActualizacion = GETDATE() WHERE Tabla = @tabla;
                  IF @@ROWCOUNT = 0
                      INSERT INTO DigitoVerificadorTabla (Tabla, DVV, Cantidad, FechaActualizacion) VALUES (@tabla, @dvv, @cantidad, GETDATE());", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cmd.Parameters.AddWithValue("@dvv", dvv);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ¿Ya se creó alguna vez la línea base de esta tabla? (queda anotado en la bitácora)
        // Sirve para distinguir "primera vez" de "alguien vació las tablas de control".
        public bool LineaBaseRegistrada(string tabla)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Bitacora WHERE Accion = N'Línea base' AND Detalle LIKE @detalle", cn))
            {
                cmd.Parameters.AddWithValue("@detalle", "%tabla " + tabla + "%");
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // ---------- Copias de los datos legítimos (para mostrar "antes") ----------

        public Dictionary<int, string> LeerSnapshots(string tabla)
        {
            Dictionary<int, string> copias = new Dictionary<int, string>();
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT IdRegistro, Contenido FROM DigitoVerificadorSnapshot WHERE Tabla = @tabla", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        copias[r.GetInt32(0)] = r.GetString(1);
                }
            }
            return copias;
        }

        public string LeerSnapshot(string tabla, int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Contenido FROM DigitoVerificadorSnapshot WHERE Tabla = @tabla AND IdRegistro = @id", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                object r = cmd.ExecuteScalar();
                if (r == null || r == DBNull.Value) return null;
                return Convert.ToString(r);
            }
        }

        public void GuardarSnapshot(string tabla, int id, string contenido)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE DigitoVerificadorSnapshot SET Contenido = @contenido WHERE Tabla = @tabla AND IdRegistro = @id;
                  IF @@ROWCOUNT = 0
                      INSERT INTO DigitoVerificadorSnapshot (Tabla, IdRegistro, Contenido) VALUES (@tabla, @id, @contenido);", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@contenido", contenido ?? "");
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void QuitarSnapshot(string tabla, int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM DigitoVerificadorSnapshot WHERE Tabla = @tabla AND IdRegistro = @id", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void BorrarSnapshotsDeTabla(string tabla)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM DigitoVerificadorSnapshot WHERE Tabla = @tabla", cn))
            {
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- Anomalías externas abiertas ----------

        // tabla / idRegistro / prefijoCodigo en null = sin filtrar por ese dato. prefijoCodigo ej.: "[EXT-002]".
        public List<AnomaliaAbiertaInfo> LeerAnomaliasExternasAbiertas(string tabla, int? idRegistro, string prefijoCodigo)
        {
            List<AnomaliaAbiertaInfo> lista = new List<AnomaliaAbiertaInfo>();
            string sql = "SELECT Id, Tabla, IdRegistro, Descripcion FROM dbo.Anomalias WHERE Tipo = N'Externa' AND Estado = N'Abierta'";
            if (tabla != null) sql += " AND Tabla = @tabla";
            if (idRegistro.HasValue) sql += " AND IdRegistro = @idr";
            if (prefijoCodigo != null) sql += " AND LEFT(Descripcion, " + prefijoCodigo.Length + ") = @cod";

            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                if (tabla != null) cmd.Parameters.AddWithValue("@tabla", tabla);
                if (idRegistro.HasValue) cmd.Parameters.AddWithValue("@idr", idRegistro.Value);
                if (prefijoCodigo != null) cmd.Parameters.AddWithValue("@cod", prefijoCodigo);
                cn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        AnomaliaAbiertaInfo a = new AnomaliaAbiertaInfo();
                        a.Id = r.GetInt32(0);
                        a.Tabla = r.IsDBNull(1) ? null : r.GetString(1);
                        a.IdRegistro = r.IsDBNull(2) ? (int?)null : r.GetInt32(2);
                        a.Descripcion = r.IsDBNull(3) ? "" : r.GetString(3);
                        lista.Add(a);
                    }
                }
            }
            return lista;
        }

        public void ResolverAnomalia(int id, string usuario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE dbo.Anomalias SET Estado = N'Resuelta', FechaResolucion = GETDATE(), ResueltaPor = @usuario
                  WHERE Id = @id AND Estado = N'Abierta'", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@usuario", (usuario ?? "Sistema").Length <= 50 ? (usuario ?? "Sistema") : usuario.Substring(0, 50));
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}