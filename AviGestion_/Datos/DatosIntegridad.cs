using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace AviGestion_.Datos
{
    // Acceso a datos del control de integridad (dígitos verificadores).
    // Guarda los dígitos en las tablas DigitoVerificadorRegistro (un DVH por fila) y
    // DigitoVerificadorTabla (un DVV por tabla), y lee las filas reales de las tablas controladas.
    public class DatosIntegridad
    {
        // Tablas que el sistema vigila. Para sumar otra: agregarla acá y en ConsultaDe().
        public static readonly string[] TablasControladas = { "Productos", "Usuarios" };

        // Columnas que forman parte del dígito de cada tabla.
        // Productos incluye el Stock: lo cambian los pedidos, las cancelaciones y la carga de stock,
        // y en esos casos el sistema vuelve a firmar el producto (ver IntegridadLogica.FirmarProductosDePedido).
        // No incluye Categoria porque la puede cambiar el ABM de categorías.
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

        // Devuelve Id -> texto de la fila (con las columnas que cuentan para el dígito).
        public Dictionary<int, string> LeerRegistros(string tabla, int? id = null)
        {
            string columnaId;
            string sql = ConsultaDe(tabla, out columnaId);
            if (id.HasValue) sql += " WHERE " + columnaId + " = @id";

            Dictionary<int, string> filas = new Dictionary<int, string>();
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
                        for (int i = 0; i < r.FieldCount; i++)
                        {
                            sb.Append('|');
                            sb.Append(Texto(r.GetValue(i)));
                        }
                        filas[Convert.ToInt32(r.GetValue(0))] = sb.ToString();
                    }
                }
            }
            return filas;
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
    }
}