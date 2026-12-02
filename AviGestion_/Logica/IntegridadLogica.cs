using System;
using System.Collections.Generic;
using AviGestion_.Datos;
using AviGestion_.Seguridad;

namespace AviGestion_.Logica
{
    public class Hallazgo
    {
        public string Tipo;            // Externa o Interna
        public string Severidad;       // Crítica, Alta o Media
        public string Tabla;
        public int? IdRegistro;
        public string Descripcion;
    }

    public class ResultadoIntegridad
    {
        public List<Hallazgo> Hallazgos = new List<Hallazgo>();
        public int TablasVerificadas;
        public int RegistrosVerificados;

        public int CantidadExternas
        {
            get { return Hallazgos.FindAll(h => h.Tipo == AnomaliaLogica.EXTERNA).Count; }
        }

        public bool Correcto { get { return Hallazgos.Count == 0; } }

        internal void Agregar(string tipo, string severidad, string tabla, int? id, string descripcion)
        {
            Hallazgos.Add(new Hallazgo { Tipo = tipo, Severidad = severidad, Tabla = tabla, IdRegistro = id, Descripcion = descripcion });
        }
    }

    // Control de integridad con dígitos verificadores.
    //  - Cada vez que el SISTEMA da de alta, modifica o elimina un producto o usuario, actualiza su dígito (Firmar / Quitar).
    //  - Verificar compara lo que hay hoy en la base con los dígitos guardados. Cualquier diferencia significa
    //    que alguien tocó la base por fuera del sistema: se registra como anomalía externa y en la bitácora.
    public class IntegridadLogica
    {
        private static readonly DatosIntegridad datos = new DatosIntegridad();
        private const int MAX_LINEAS_BITACORA = 20;

        // Códigos de anomalía (aparecen al principio de cada descripción, en la bitácora y en la tabla Anomalias).
        public const string COD_MODIFICADO = "EXT-001";   // fila modificada por fuera del sistema
        public const string COD_ELIMINADO = "EXT-002";    // fila eliminada por fuera del sistema
        public const string COD_AGREGADO = "EXT-003";     // fila agregada por fuera del sistema
        public const string COD_TABLA = "EXT-004";        // tabla eliminada por fuera del sistema
        public const string COD_VERTICAL = "EXT-005";     // dígito vertical alterado

        // Versión del formato de dígitos de Productos (2 = incluye Stock). Si cambia, se recalculan una sola vez.
        private const string CLAVE_VERSION_PRODUCTOS = "IntegridadVersionProductos";
        private const string VERSION_PRODUCTOS = "2";

        // ---------- Lo que hace el sistema al escribir en la base ----------

        // Alta o modificación hecha por el sistema: guarda el dígito de esa fila y recalcula el de la tabla.
        public static void Firmar(string tabla, int id)
        {
            try
            {
                Dictionary<int, string> filas = datos.LeerRegistros(tabla, id);
                string fila;
                if (!filas.TryGetValue(id, out fila)) return;

                datos.GuardarControl(tabla, id, DigitoVerificador.CalcularHorizontal(fila));
                RecalcularVertical(tabla);
            }
            catch (Exception ex)
            {
                AnomaliaLogica.RegistrarError("Integridad.Firmar (" + tabla + ")", ex);
            }
        }

        // Baja hecha por el sistema.
        public static void Quitar(string tabla, int id)
        {
            try
            {
                datos.QuitarControl(tabla, id);
                RecalcularVertical(tabla);
            }
            catch (Exception ex)
            {
                AnomaliaLogica.RegistrarError("Integridad.Quitar (" + tabla + ")", ex);
            }
        }

        // Después de un pedido nuevo o de una cancelación (los stored procedures cambian el stock),
        // el sistema vuelve a firmar los productos de ese pedido.
        public static void FirmarProductosDePedido(int idPedido)
        {
            try
            {
                foreach (int id in datos.IdsProductosDePedido(idPedido))
                    Firmar("Productos", id);
            }
            catch (Exception ex)
            {
                AnomaliaLogica.RegistrarError("Integridad.FirmarProductosDePedido", ex);
            }
        }

        private static void RecalcularVertical(string tabla)
        {
            Dictionary<int, long> control = datos.LeerControl(tabla);
            datos.GuardarDVV(tabla, DigitoVerificador.CalcularVertical(control.Values), control.Count);
        }

        private static void FirmarTodo(string tabla)
        {
            datos.BorrarControlDeTabla(tabla);
            foreach (KeyValuePair<int, string> fila in datos.LeerRegistros(tabla))
                datos.GuardarControl(tabla, fila.Key, DigitoVerificador.CalcularHorizontal(fila.Value));
            RecalcularVertical(tabla);
        }

        // ---------- Línea base (primera vez) ----------

        // Se llama al iniciar el sistema. Si es la primera vez que se controla una tabla, calcula los dígitos
        // de lo que ya hay (se toma como correcto) y lo anota en la bitácora.
        public static void InicializarLineaBase()
        {
            try
            {
                foreach (string tabla in DatosIntegridad.TablasControladas)
                {
                    if (!datos.ExisteTabla(tabla)) continue;
                    if (datos.LineaBaseRegistrada(tabla)) continue;   // ya se hizo: si faltan datos, es una anomalía

                    FirmarTodo(tabla);
                    BitacoraLogica.Registrar("Sistema", "Línea base", "Integridad",
                        "Línea base de dígitos verificadores creada para la tabla " + tabla + ".");
                }

                MigrarFormatoProductos();
            }
            catch (Exception ex)
            {
                AnomaliaLogica.RegistrarError("Integridad.InicializarLineaBase", ex);
            }
        }

        // Cuando se agregó el Stock a los dígitos de Productos, los dígitos viejos dejaron de servir.
        // Esta migración los recalcula UNA sola vez (versión guardada en Configuracion).
        private static void MigrarFormatoProductos()
        {
            DatosBackup cfg = new DatosBackup();
            if (!datos.ExisteTabla("Productos")) return;
            if (cfg.LeerConfiguracion(CLAVE_VERSION_PRODUCTOS) == VERSION_PRODUCTOS) return;

            FirmarTodo("Productos");
            cfg.GuardarConfiguracion(CLAVE_VERSION_PRODUCTOS, VERSION_PRODUCTOS);
            BitacoraLogica.Registrar("Sistema", "Línea base", "Integridad",
                "Dígitos verificadores de Productos actualizados: ahora también controlan el stock.");
        }

        // ---------- Verificación ----------

        // manual = true cuando la pide un administrador desde la pantalla (siempre deja una línea en la bitácora).
        public static ResultadoIntegridad Verificar(string usuario, bool manual)
        {
            ResultadoIntegridad res = new ResultadoIntegridad();
            string quien = string.IsNullOrEmpty(usuario) ? "Sistema" : usuario;

            try
            {
                foreach (string tabla in DatosIntegridad.TablasControladas)
                {
                    if (!datos.ExisteTabla(tabla))
                    {
                        res.Agregar(AnomaliaLogica.EXTERNA, "Crítica", tabla, null,
                            "[" + COD_TABLA + "] La tabla " + tabla + " no existe: fue eliminada por fuera del sistema.");
                        continue;
                    }

                    res.TablasVerificadas++;
                    Dictionary<int, string> filas = datos.LeerRegistros(tabla);
                    Dictionary<int, long> control = datos.LeerControl(tabla);
                    res.RegistrosVerificados += filas.Count;

                    // 1) Filas que tenían dígito y ya no están en la tabla: eliminadas por fuera.
                    foreach (KeyValuePair<int, long> c in control)
                    {
                        if (!filas.ContainsKey(c.Key))
                            res.Agregar(AnomaliaLogica.EXTERNA, "Alta", tabla, c.Key,
                                "[" + COD_ELIMINADO + "] El registro Id " + c.Key + " de " + tabla + " fue eliminado por fuera del sistema.");
                    }

                    // 2) Filas sin dígito (agregadas por fuera) o con dígito distinto (modificadas por fuera).
                    foreach (KeyValuePair<int, string> f in filas)
                    {
                        long esperado;
                        if (!control.TryGetValue(f.Key, out esperado))
                            res.Agregar(AnomaliaLogica.EXTERNA, "Alta", tabla, f.Key,
                                "[" + COD_AGREGADO + "] El registro Id " + f.Key + " de " + tabla + " fue agregado por fuera del sistema (no tiene dígito verificador).");
                        else if (DigitoVerificador.CalcularHorizontal(f.Value) != esperado)
                            res.Agregar(AnomaliaLogica.EXTERNA, "Alta", tabla, f.Key,
                                "[" + COD_MODIFICADO + "] El registro Id " + f.Key + " de " + tabla + " fue modificado por fuera del sistema (el dígito verificador horizontal no coincide).");
                    }

                    // 3) Dígito vertical de la tabla.
                    long? guardado = datos.LeerDVV(tabla);
                    long calculado = DigitoVerificador.CalcularVertical(control.Values);
                    if (!guardado.HasValue || guardado.Value != calculado)
                        res.Agregar(AnomaliaLogica.EXTERNA, "Crítica", tabla, null,
                            "[" + COD_VERTICAL + "] El dígito verificador vertical de " + tabla + " no coincide: se alteró el control de integridad o hubo altas/bajas no autorizadas.");
                }
            }
            catch (Exception ex)
            {
                AnomaliaLogica.RegistrarError("Integridad.Verificar", ex, quien);
                res.Agregar(AnomaliaLogica.INTERNA, "Media", null, null,
                    "No se pudo completar la verificación de integridad: " + ex.Message);
            }

            RegistrarResultado(res, quien, manual);
            return res;
        }

        private static void RegistrarResultado(ResultadoIntegridad res, string usuario, bool manual)
        {
            int enBitacora = 0;
            int externas = 0;
            int yaRegistradas = 0;
            System.Collections.Generic.SortedDictionary<string, int> porCodigo = new System.Collections.Generic.SortedDictionary<string, int>();

            foreach (Hallazgo h in res.Hallazgos)
            {
                if (h.Tipo != AnomaliaLogica.EXTERNA) continue;
                externas++;

                string codigo = h.Descripcion != null && h.Descripcion.StartsWith("[") && h.Descripcion.IndexOf(']') > 0
                    ? h.Descripcion.Substring(1, h.Descripcion.IndexOf(']') - 1) : "EXT";
                int cant;
                porCodigo.TryGetValue(codigo, out cant);
                porCodigo[codigo] = cant + 1;

                bool nueva = AnomaliaLogica.Registrar(AnomaliaLogica.EXTERNA, h.Severidad,
                    "Verificación de integridad", h.Tabla, h.IdRegistro, h.Descripcion, usuario);

                if (!nueva) yaRegistradas++;

                if (nueva && enBitacora < MAX_LINEAS_BITACORA)
                {
                    BitacoraLogica.Registrar(usuario, "Anomalía de integridad", "Integridad", h.Descripcion);
                    enBitacora++;
                }
            }

            if (externas > 0)
            {
                BitacoraLogica.Registrar(usuario, "Verificación de integridad", "Integridad",
                    "Se detectaron " + externas + " anomalía(s) por modificaciones fuera del sistema (" + ListarCodigos(porCodigo) + ")" +
                    (yaRegistradas > 0 ? ", " + yaRegistradas + " ya registrada(s) antes y sin resolver" : "") + ". " +
                    "Tablas verificadas: " + res.TablasVerificadas + ", registros: " + res.RegistrosVerificados + ".");
            }
            else if (manual)
            {
                BitacoraLogica.Registrar(usuario, "Verificación de integridad", "Integridad",
                    "Verificación correcta. Tablas verificadas: " + res.TablasVerificadas +
                    ", registros: " + res.RegistrosVerificados + ".");
            }
        }

        private static string ListarCodigos(System.Collections.Generic.SortedDictionary<string, int> porCodigo)
        {
            System.Collections.Generic.List<string> partes = new System.Collections.Generic.List<string>();
            foreach (System.Collections.Generic.KeyValuePair<string, int> kv in porCodigo)
                partes.Add(kv.Key + " x" + kv.Value);
            return string.Join(", ", partes);
        }

        // ---------- Restablecer (reconocer cambios hechos por fuera) ----------

        // Vuelve a calcular todos los dígitos con lo que hay hoy en la base (se acepta como correcto)
        // y da por resueltas las anomalías externas abiertas. Solo para administradores.
        public static void Restablecer(string usuario, string rol)
        {
            if (rol != "Administrador" && rol != "Desarrollador")
                throw new Exception("No cuenta con los permisos necesarios para realizar esta operación.");

            foreach (string tabla in DatosIntegridad.TablasControladas)
            {
                if (!datos.ExisteTabla(tabla)) continue;
                FirmarTodo(tabla);
                BitacoraLogica.Registrar(usuario, "Línea base", "Integridad",
                    "Línea base restablecida para la tabla " + tabla + " (se aceptaron los datos actuales).");
            }

            foreach (Anomalia a in AnomaliaLogica.Listar(AnomaliaLogica.EXTERNA, "Abierta"))
                AnomaliaLogica.Resolver(a.Id, usuario);
        }
    }
}