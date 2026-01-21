using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Lógica de seguridad y cifrado
    /// MODELO CASCADA: Proporciona servicios de seguridad a otras capas de negocio
    /// </summary>
    public class SeguridadBO
    {
        // Clave y vector de inicialización (en proyecto académico se dejan fijos)
        // AES-256 requiere clave de 32 bytes (256 bits)
        // IV requiere 16 bytes (128 bits)
        private static readonly string key = "HogarAnimaliaAES256Key32Bytes";
        private static readonly string iv = "AnimaliaVector16";

        /// <summary>
        /// Cifra un texto usando AES (Advanced Encryption Standard)
        /// </summary>
        /// <param name="texto">Texto en texto plano a cifrar</param>
        /// <returns>Array de bytes con el texto cifrado</returns>
        public static byte[] CifrarAES(string texto)
        {
            if (string.IsNullOrEmpty(texto))
            {
                throw new ArgumentException("El texto a cifrar no puede estar vacío.");
            }

            using (Aes aes = Aes.Create())
            {
                // Asegurar que la clave tenga exactamente 32 bytes (256 bits) para AES-256
                byte[] keyBytes = Encoding.UTF8.GetBytes(key);
                if (keyBytes.Length != 32)
                {
                    // Ajustar a 32 bytes: truncar o rellenar
                    Array.Resize(ref keyBytes, 32);
                }
                aes.Key = keyBytes;

                // Asegurar que el IV tenga exactamente 16 bytes (128 bits)
                byte[] ivBytes = Encoding.UTF8.GetBytes(iv);
                if (ivBytes.Length != 16)
                {
                    // Ajustar a 16 bytes: truncar o rellenar
                    Array.Resize(ref ivBytes, 16);
                }
                aes.IV = ivBytes;

                // Cifrar el texto
                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    byte[] data = Encoding.UTF8.GetBytes(texto);
                    cs.Write(data, 0, data.Length);
                    cs.FlushFinalBlock();
                    return ms.ToArray();
                }
            }
        }
    }
}
