using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace AviGestion_.Seguridad
{
    // Dígito verificador de integridad.
    //
    // - Calcular / Validar: el dígito simple del código de producto (se mantiene como estaba).
    // - CalcularHorizontal (DVH): un número por REGISTRO. Se calcula con todos los datos importantes de la fila.
    //   Si alguien modifica la fila directamente en la base de datos, el número ya no coincide.
    // - CalcularVertical (DVV): un número por TABLA. Es la suma de los DVH de todos sus registros.
    //   Si alguien agrega o elimina filas por fuera del sistema, la suma ya no coincide.
    //
    // El cálculo usa una clave secreta que vive en la aplicación (no en la base de datos), así que
    // quien edite la base con SQL no puede recalcular los dígitos "a mano".
    public static class DigitoVerificador
    {
        private const string CLAVE_SECRETA = "AviGestion#DigitoVerificador#2026";

        public static int Calcular(string codigo)
        {
            if (string.IsNullOrEmpty(codigo)) return 0;

            int suma = 0;
            for (int i = 0; i < codigo.Length; i++)
            {
                suma += (i + 1) * (int)codigo[i];
            }
            return suma % 10;
        }

        public static bool Validar(string codigo, int digitoAlmacenado)
        {
            return Calcular(codigo) == digitoAlmacenado;
        }

        // DVH: dígito verificador horizontal (de una fila).
        public static long CalcularHorizontal(string registro)
        {
            using (HMACSHA256 hmac = new HMACSHA256(Encoding.UTF8.GetBytes(CLAVE_SECRETA)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registro ?? ""));
                return System.BitConverter.ToInt64(hash, 0) & long.MaxValue;
            }
        }

        // DVV: dígito verificador vertical (de una tabla) = suma de los DVH de sus filas.
        public static long CalcularVertical(IEnumerable<long> digitosHorizontales)
        {
            long suma = 0;
            unchecked
            {
                foreach (long dvh in digitosHorizontales)
                    suma += dvh;
            }
            return suma & long.MaxValue;
        }
    }
}