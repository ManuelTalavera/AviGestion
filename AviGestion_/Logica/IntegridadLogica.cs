using System;
using System.Collections.Generic;
using System.Text;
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
    //  - Cada vez que el SISTEMA da de alta, modifica o elimina un producto o usuario, actualiza su dígito (Firmar / Quitar)
    //    y guarda una copia de los datos (para poder mostrar qué había antes).
    //  - Verificar compara lo que hay hoy en la base con los dígitos guardados. Cualquier diferencia significa
    //    que alguien tocó la base por fuera del sistema: se registra como anomalía externa y en la bitácora,
    //    indicando qué había antes y qué hay ahora.
    //  - Cuando el sistema vuelve a guardar el registro afectado (o lo vuelve a crear, si había sido eliminado),
    //    la anomalía se da por resuelta sola.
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

        // Separadores para guardar los campos de una fila en un solo texto.
        private const char SEP_CAMPO = '\u001F';
        private const char SEP_VALOR = '\u001E';

        // ---------- Preparación (tabla de copias y largo de la bitácora) ----------

        private static bool esquemaListo = false;
        private static int limiteBitacora = 500;
        private static readonly object candado = new object();

        private static void PrepararEsquema()
        {
            if (esquemaListo) return;
            lock (candado)
            {
                if (esquemaListo) return;
                try
                {
                    limiteBitacora = datos.AsegurarEsquema() ? int.MaxValue : 500;
                    esquemaListo = true;
                }
                catch (Exception ex)
                {
                    AnomaliaLogica.RegistrarError("Integridad.PrepararEsquema", ex);
                }
            }
        }

        // Si la columna Detalle de la bitácora todavía tiene límite, se recorta para que el registro no falle.
        private static string Recortar(string texto)
        {
            if (texto == null) return "";
            if (texto.Length <= limiteBitacora) return texto;
            return texto.Substring(0, limiteBitacora - 3) + "...";
        }

        // ---------- Lo que hace el sistema al escribir en la base ----------

        // Alta o modificación hecha por el sistema: guarda el dígito y la copia de esa fila y recalcula el de la tabla.
        // Si había una anomalía abierta sobre ese registro, queda resuelta.
        public static void Firmar(string tabla, int id)
        {
            try
            {
                PrepararEsquema();
                Dictionary<int, FilaIntegridad> filas = datos.LeerFilas(tabla, id);
                FilaIntegridad fila;
                if (!filas.TryGetValue(id, out fila)) return;

                datos.GuardarControl(tabla, id, DigitoVerificador.CalcularHorizontal(fila.Texto));
                datos.GuardarSnapshot(tabla, id, Serializar(fila.Campos));

                ResolverDeRegistro(tabla, id, "el registro fue guardado desde el sistema.");
                ReconocerReemplazo(tabla, id, fila.Campos);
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
                PrepararEsquema();
                datos.QuitarControl(tabla, id);
                datos.QuitarSnapshot(tabla, id);
                ResolverDeRegistro(tabla, id, "el registro fue eliminado desde el sistema.");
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
            datos.BorrarSnapshotsDeTabla(tabla);
            foreach (KeyValuePair<int, FilaIntegridad> fila in datos.LeerFilas(tabla))
            {
                datos.GuardarControl(tabla, fila.Key, DigitoVerificador.CalcularHorizontal(fila.Value.Texto));
                datos.GuardarSnapshot(tabla, fila.Key, Serializar(fila.Value.Campos));
            }
            RecalcularVertical(tabla);
        }

        // ---------- Resolución automática de anomalías ----------

        // El sistema guardó o eliminó este registro: las anomalías abiertas sobre él quedan resueltas.
        private static void ResolverDeRegistro(string tabla, int id, string motivo)
        {
            try
            {
                List<AnomaliaAbiertaInfo> abiertas = datos.LeerAnomaliasExternasAbiertas(tabla, id, null);
                foreach (AnomaliaAbiertaInfo a in abiertas)
                {
                    datos.ResolverAnomalia(a.Id, "Sistema");
                    BitacoraLogica.Registrar("Sistema", "Anomalía resuelta", "Integridad",
                        Recortar("Anomalía resuelta: " + motivo + Environment.NewLine + PrimeraLinea(a.Descripcion)));
                }
            }
            catch (Exception ex)
            {
                AnomaliaLogica.RegistrarError("Integridad.ResolverDeRegistro (" + tabla + ")", ex);
            }
        }

        // Si algo fue eliminado por fuera del sistema y ahora el sistema crea un registro con el mismo código
        // (productos) o nombre (usuarios), se considera repuesto aunque los demás datos sean distintos.
        private static void ReconocerReemplazo(string tabla, int idNuevo, List<KeyValuePair<string, string>> camposNuevos)
        {
            try
            {
                string clave = ClaveNatural(tabla);
                if (clave == null) return;
                string valor = Valor(camposNuevos, clave);
                if (valor == "") return;

                foreach (AnomaliaAbiertaInfo a in datos.LeerAnomaliasExternasAbiertas(tabla, null, "[" + COD_ELIMINADO + "]"))
                {
                    if (!a.IdRegistro.HasValue || a.IdRegistro.Value == idNuevo) continue;

                    string copia = datos.LeerSnapshot(tabla, a.IdRegistro.Value);
                    if (copia == null) continue;
                    if (!string.Equals(Valor(Deserializar(copia), clave), valor, StringComparison.OrdinalIgnoreCase)) continue;

                    datos.QuitarControl(tabla, a.IdRegistro.Value);
                    datos.QuitarSnapshot(tabla, a.IdRegistro.Value);
                    datos.ResolverAnomalia(a.Id, "Sistema");
                    BitacoraLogica.Registrar("Sistema", "Anomalía resuelta", "Integridad",
                        Recortar("Anomalía resuelta: el registro Id " + a.IdRegistro.Value + " de " + tabla +
                        " fue vuelto a crear desde el sistema (nuevo Id " + idNuevo + ")." + Environment.NewLine + PrimeraLinea(a.Descripcion)));
                }
            }
            catch (Exception ex)
            {
                AnomaliaLogica.RegistrarError("Integridad.ReconocerReemplazo (" + tabla + ")", ex);
            }
        }

        private static string ClaveNatural(string tabla)
        {
            if (tabla == "Productos") return "Codigo";
            if (tabla == "Usuarios") return "Nombre";
            return null;
        }

        // Anomalías abiertas que ya no se detectan (el dato se corrigió) quedan resueltas.
        private static void CerrarAnomaliasSuperadas(ResultadoIntegridad res, string usuario)
        {
            try
            {
                foreach (AnomaliaAbiertaInfo a in datos.LeerAnomaliasExternasAbiertas(null, null, null))
                {
                    bool sigue = false;
                    bool mismoRegistro = false;

                    foreach (Hallazgo h in res.Hallazgos)
                    {
                        if (h.Tipo != AnomaliaLogica.EXTERNA) continue;
                        if (h.Descripcion == a.Descripcion || (a.Descripcion.Length > 0 && h.Descripcion.StartsWith(a.Descripcion)))
                        {
                            sigue = true;
                            break;
                        }
                        if (h.Tabla == a.Tabla && h.IdRegistro == a.IdRegistro) mismoRegistro = true;
                    }

                    if (sigue) continue;

                    datos.ResolverAnomalia(a.Id, usuario);

                    // Si el mismo registro tiene ahora otra anomalía distinta, la vieja solo se reemplaza (sin avisar de "resuelta").
                    if (!mismoRegistro)
                        BitacoraLogica.Registrar(usuario, "Anomalía resuelta", "Integridad",
                            Recortar("Anomalía resuelta: la diferencia ya no se detecta." + Environment.NewLine + PrimeraLinea(a.Descripcion)));
                }
            }
            catch (Exception ex)
            {
                AnomaliaLogica.RegistrarError("Integridad.CerrarAnomaliasSuperadas", ex, usuario);
            }
        }

        // ---------- Línea base (primera vez) ----------

        // Se llama al iniciar el sistema. Si es la primera vez que se controla una tabla, calcula los dígitos
        // de lo que ya hay (se toma como correcto) y lo anota en la bitácora.
        public static void InicializarLineaBase()
        {
            try
            {
                PrepararEsquema();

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
            bool completa = false;

            try
            {
                PrepararEsquema();

                foreach (string tabla in DatosIntegridad.TablasControladas)
                {
                    if (!datos.ExisteTabla(tabla))
                    {
                        res.Agregar(AnomaliaLogica.EXTERNA, "Crítica", tabla, null,
                            "[" + COD_TABLA + "] La tabla " + tabla + " no existe: fue eliminada por fuera del sistema.");
                        continue;
                    }

                    res.TablasVerificadas++;
                    Dictionary<int, FilaIntegridad> filas = datos.LeerFilas(tabla);
                    Dictionary<int, long> control = datos.LeerControl(tabla);
                    Dictionary<int, string> copias = datos.LeerSnapshots(tabla);
                    res.RegistrosVerificados += filas.Count;

                    // 1) Filas que tenían dígito y ya no están en la tabla: eliminadas por fuera.
                    foreach (KeyValuePair<int, long> c in control)
                    {
                        if (filas.ContainsKey(c.Key)) continue;

                        string copia;
                        List<KeyValuePair<string, string>> antes = null;
                        if (copias.TryGetValue(c.Key, out copia)) antes = Deserializar(copia);

                        res.Agregar(AnomaliaLogica.EXTERNA, "Alta", tabla, c.Key, DescribirEliminado(tabla, c.Key, antes));
                    }

                    // 2) Filas sin dígito (agregadas por fuera) o con dígito distinto (modificadas por fuera).
                    foreach (KeyValuePair<int, FilaIntegridad> f in filas)
                    {
                        long esperado;
                        string copia;
                        copias.TryGetValue(f.Key, out copia);

                        if (!control.TryGetValue(f.Key, out esperado))
                        {
                            res.Agregar(AnomaliaLogica.EXTERNA, "Alta", tabla, f.Key,
                                DescribirAgregado(tabla, f.Key, f.Value.Campos));
                        }
                        else if (DigitoVerificador.CalcularHorizontal(f.Value.Texto) != esperado)
                        {
                            List<KeyValuePair<string, string>> antes = copia != null ? Deserializar(copia) : null;
                            res.Agregar(AnomaliaLogica.EXTERNA, "Alta", tabla, f.Key,
                                DescribirModificado(tabla, f.Key, antes, f.Value.Campos));
                        }
                        else if (copia == null)
                        {
                            // Fila correcta que todavía no tenía copia (base anterior a esta mejora): se guarda ahora.
                            try { datos.GuardarSnapshot(tabla, f.Key, Serializar(f.Value.Campos)); }
                            catch (Exception ex) { AnomaliaLogica.RegistrarError("Integridad.Copia (" + tabla + ")", ex, quien); }
                        }
                    }

                    // 3) Dígito vertical de la tabla.
                    long? guardado = datos.LeerDVV(tabla);
                    long calculado = DigitoVerificador.CalcularVertical(control.Values);
                    if (!guardado.HasValue || guardado.Value != calculado)
                        res.Agregar(AnomaliaLogica.EXTERNA, "Crítica", tabla, null,
                            "[" + COD_VERTICAL + "] El dígito verificador vertical de " + tabla + " no coincide: se alteró el control de integridad o hubo altas/bajas no autorizadas.");
                }

                completa = true;
            }
            catch (Exception ex)
            {
                AnomaliaLogica.RegistrarError("Integridad.Verificar", ex, quien);
                res.Agregar(AnomaliaLogica.INTERNA, "Media", null, null,
                    "No se pudo completar la verificación de integridad: " + ex.Message);
            }

            RegistrarResultado(res, quien, manual);
            if (completa) CerrarAnomaliasSuperadas(res, quien);
            return res;
        }

        private static void RegistrarResultado(ResultadoIntegridad res, string usuario, bool manual)
        {
            int enBitacora = 0;
            int externas = 0;
            int yaRegistradas = 0;
            SortedDictionary<string, int> porCodigo = new SortedDictionary<string, int>();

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
                    BitacoraLogica.Registrar(usuario, "Anomalía de integridad", "Integridad", Recortar(h.Descripcion));
                    enBitacora++;
                }
            }

            if (externas > 0)
            {
                StringBuilder det = new StringBuilder();
                det.Append("Se detectaron " + externas + " anomalía(s) por modificaciones fuera del sistema (" + ListarCodigos(porCodigo) + ")" +
                    (yaRegistradas > 0 ? ", " + yaRegistradas + " ya registrada(s) antes y sin resolver" : "") + ". " +
                    "Tablas verificadas: " + res.TablasVerificadas + ", registros: " + res.RegistrosVerificados + ".");
                det.AppendLine();
                det.AppendLine();
                det.Append("DETALLE DE LO DETECTADO");

                int n = 0;
                foreach (Hallazgo h in res.Hallazgos)
                {
                    if (h.Tipo != AnomaliaLogica.EXTERNA) continue;
                    n++;
                    det.AppendLine();
                    det.AppendLine();
                    det.Append(n + ") " + h.Descripcion);
                }

                det.AppendLine();
                det.AppendLine();
                det.Append(AyudaResolucion());

                BitacoraLogica.Registrar(usuario, "Verificación de integridad", "Integridad", Recortar(det.ToString()));
            }
            else if (manual)
            {
                BitacoraLogica.Registrar(usuario, "Verificación de integridad", "Integridad",
                    "Verificación correcta. Tablas verificadas: " + res.TablasVerificadas +
                    ", registros: " + res.RegistrosVerificados + ".");
            }
        }

        private static string ListarCodigos(SortedDictionary<string, int> porCodigo)
        {
            List<string> partes = new List<string>();
            foreach (KeyValuePair<string, int> kv in porCodigo)
                partes.Add(kv.Key + " x" + kv.Value);
            return string.Join(", ", partes.ToArray());
        }

        private static string AyudaResolucion()
        {
            string nl = Environment.NewLine;
            return "CÓMO RESOLVERLO:" + nl +
                "  - Si el cambio fue un error: corríjalo desde el sistema (modificar el producto o usuario, o cargar stock). " +
                "Al guardarlo, la anomalía se resuelve sola y el aviso de inicio deja de aparecer." + nl +
                "  - Si se eliminó un producto o usuario: vuelva a crearlo desde el sistema con el mismo código o nombre " +
                "(aunque los demás datos sean distintos)." + nl +
                "  - Si los datos actuales son correctos: un administrador puede aceptarlos con el botón \"Aceptar cambios\" de la Bitácora.";
        }

        // ---------- Textos del detalle (qué había antes y qué hay ahora) ----------

        private static string DescribirModificado(string tabla, int id, List<KeyValuePair<string, string>> antes, List<KeyValuePair<string, string>> ahora)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[" + COD_MODIFICADO + "] " + NombreRegistro(tabla, id, ahora) + " fue MODIFICADO por fuera del sistema.");

            if (antes == null || antes.Count == 0)
            {
                sb.AppendLine();
                sb.Append("No se guardó una copia de los valores anteriores, por eso no se puede indicar qué cambió.");
                sb.AppendLine();
                sb.Append("Valores actuales:");
                sb.AppendLine();
                sb.Append(CamposEnLineas(ahora));
                return sb.ToString();
            }

            sb.AppendLine();
            sb.Append("Qué cambió:");

            int cambios = 0;
            foreach (KeyValuePair<string, string> a in ahora)
            {
                if (EsId(a.Key)) continue;
                string valorAntes = Valor(antes, a.Key);
                if (valorAntes == a.Value) continue;

                cambios++;
                sb.AppendLine();
                if (a.Key == "Contrasena")
                    sb.Append("  - Contraseña: fue cambiada (por seguridad no se muestran los valores).");
                else
                    sb.Append("  - " + Etiqueta(a.Key) + ": antes " + ValorTexto(a.Key, valorAntes) + "  →  ahora " + ValorTexto(a.Key, a.Value));
            }

            if (cambios == 0)
            {
                sb.AppendLine();
                sb.Append("  - Los datos coinciden con la última copia conocida: lo alterado fue el dígito verificador guardado.");
            }

            return sb.ToString();
        }

        private static string DescribirEliminado(string tabla, int id, List<KeyValuePair<string, string>> antes)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[" + COD_ELIMINADO + "] " + NombreRegistro(tabla, id, antes) + " fue ELIMINADO por fuera del sistema.");

            if (antes == null || antes.Count == 0)
            {
                sb.AppendLine();
                sb.Append("No se guardó una copia de sus datos anteriores.");
            }
            else
            {
                sb.AppendLine();
                sb.Append("Antes (último dato guardado por el sistema):");
                sb.AppendLine();
                sb.Append(CamposEnLineas(antes));
            }

            sb.AppendLine();
            sb.Append("Ahora: el registro ya no existe en la base.");
            return sb.ToString();
        }

        private static string DescribirAgregado(string tabla, int id, List<KeyValuePair<string, string>> ahora)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[" + COD_AGREGADO + "] " + NombreRegistro(tabla, id, ahora) + " fue AGREGADO por fuera del sistema (no tiene dígito verificador).");
            sb.AppendLine();
            sb.Append("Antes: no existía.");
            sb.AppendLine();
            sb.Append("Ahora:");
            sb.AppendLine();
            sb.Append(CamposEnLineas(ahora));
            return sb.ToString();
        }

        private static string NombreRegistro(string tabla, int id, List<KeyValuePair<string, string>> campos)
        {
            if (tabla == "Productos")
            {
                string desc = Valor(campos, "Descripcion");
                string cod = Valor(campos, "Codigo");
                return "Producto" + (desc != "" ? " \"" + desc + "\"" : "") +
                    " (Id " + id + (cod != "" ? ", código " + cod : "") + ")";
            }
            if (tabla == "Usuarios")
            {
                string nombre = (Valor(campos, "Nombre") + " " + Valor(campos, "Apellido")).Trim();
                return "Usuario" + (nombre != "" ? " \"" + nombre + "\"" : "") + " (Id " + id + ")";
            }
            return "Registro Id " + id + " de " + tabla;
        }

        private static string CamposEnLineas(List<KeyValuePair<string, string>> campos)
        {
            StringBuilder sb = new StringBuilder();
            if (campos == null) return "";
            foreach (KeyValuePair<string, string> c in campos)
            {
                if (EsId(c.Key) || c.Key == "Contrasena") continue;
                if (sb.Length > 0) sb.AppendLine();
                sb.Append("  - " + Etiqueta(c.Key) + ": " + ValorTexto(c.Key, c.Value));
            }
            return sb.ToString();
        }

        private static bool EsId(string campo)
        {
            return campo == "Id" || campo == "idUsuario";
        }

        private static string Etiqueta(string campo)
        {
            switch (campo)
            {
                case "Codigo": return "Código";
                case "Descripcion": return "Descripción";
                case "StockMinimo": return "Stock mínimo";
                case "StockMaximo": return "Stock máximo";
                case "Contrasena": return "Contraseña";
                default: return campo;
            }
        }

        private static string ValorTexto(string campo, string valor)
        {
            if (string.IsNullOrEmpty(valor)) return "(vacío)";
            if (campo == "Precio") return "$" + valor;
            return valor;
        }

        private static string PrimeraLinea(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            int i = texto.IndexOfAny(new char[] { '\r', '\n' });
            return i < 0 ? texto : texto.Substring(0, i);
        }

        // ---------- Copias: guardar y leer los campos de una fila ----------

        private static string Serializar(List<KeyValuePair<string, string>> campos)
        {
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> c in campos)
            {
                if (sb.Length > 0) sb.Append(SEP_CAMPO);
                sb.Append(c.Key);
                sb.Append(SEP_VALOR);
                sb.Append(c.Value);
            }
            return sb.ToString();
        }

        private static List<KeyValuePair<string, string>> Deserializar(string contenido)
        {
            List<KeyValuePair<string, string>> lista = new List<KeyValuePair<string, string>>();
            if (string.IsNullOrEmpty(contenido)) return lista;

            foreach (string par in contenido.Split(SEP_CAMPO))
            {
                int i = par.IndexOf(SEP_VALOR);
                if (i < 0) continue;
                lista.Add(new KeyValuePair<string, string>(par.Substring(0, i), par.Substring(i + 1)));
            }
            return lista;
        }

        private static string Valor(List<KeyValuePair<string, string>> campos, string nombre)
        {
            if (campos == null) return "";
            foreach (KeyValuePair<string, string> c in campos)
            {
                if (string.Equals(c.Key, nombre, StringComparison.OrdinalIgnoreCase))
                    return c.Value ?? "";
            }
            return "";
        }

        // ---------- Restablecer (reconocer cambios hechos por fuera) ----------

        // Vuelve a calcular todos los dígitos con lo que hay hoy en la base (se acepta como correcto)
        // y da por resueltas las anomalías externas abiertas. Solo para administradores.
        public static void Restablecer(string usuario, string rol)
        {
            if (rol != "Administrador" && rol != "Desarrollador")
                throw new Exception("No cuenta con los permisos necesarios para realizar esta operación.");

            PrepararEsquema();

            foreach (string tabla in DatosIntegridad.TablasControladas)
            {
                if (!datos.ExisteTabla(tabla)) continue;
                FirmarTodo(tabla);
                BitacoraLogica.Registrar(usuario, "Línea base", "Integridad",
                    "Línea base restablecida para la tabla " + tabla + " (se aceptaron los datos actuales).");
            }

            int resueltas = 0;
            foreach (Anomalia a in AnomaliaLogica.Listar(AnomaliaLogica.EXTERNA, "Abierta"))
            {
                AnomaliaLogica.Resolver(a.Id, usuario);
                resueltas++;
            }

            BitacoraLogica.Registrar(usuario, "Anomalía resuelta", "Integridad",
                "Se aceptaron los datos actuales como correctos. Anomalías externas resueltas: " + resueltas + ".");
        }
    }
}