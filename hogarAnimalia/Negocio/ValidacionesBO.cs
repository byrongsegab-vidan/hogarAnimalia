using System;
using System.Text.RegularExpressions;
using System.Linq;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Validaciones reutilizables para todo el sistema
    /// </summary>
    public static class ValidacionesBO
    {
        /// <summary>
        /// Valida formato de correo electrónico
        /// </summary>
        public static bool ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string patron = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email.Trim(), patron);
        }

        /// <summary>
        /// Valida que la contraseña cumpla con los requisitos mínimos
        /// </summary>
        /// <param name="password">Contraseña a validar</param>
        /// <param name="minLength">Longitud mínima (default: 6)</param>
        /// <returns>True si es válida, False si no</returns>
        public static bool ValidarPassword(string password, int minLength = 6)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            return password.Length >= minLength;
        }

        /// <summary>
        /// Valida formato de teléfono (acepta números, espacios, guiones y paréntesis)
        /// </summary>
        public static bool ValidarTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return false;

            // Remover espacios, guiones y paréntesis para validar
            string telefonoLimpio = Regex.Replace(telefono, @"[\s\-\(\)]", "");
            
            // Debe tener entre 7 y 15 dígitos
            return Regex.IsMatch(telefonoLimpio, @"^\d{7,15}$");
        }

        /// <summary>
        /// Valida que una fecha sea válida y no sea futura
        /// </summary>
        public static bool ValidarFechaNacimiento(DateTime fecha)
        {
            if (fecha == default(DateTime))
                return false;

            // No puede ser futura
            if (fecha > DateTime.Now)
                return false;

            // Debe ser mayor de 18 años (opcional, ajustar según necesidad)
            int edad = DateTime.Now.Year - fecha.Year;
            if (DateTime.Now.DayOfYear < fecha.DayOfYear)
                edad--;

            // Para registro de adoptantes, mínimo 18 años
            return edad >= 18;
        }

        /// <summary>
        /// Valida que un texto no esté vacío y tenga una longitud mínima
        /// </summary>
        public static bool ValidarTextoRequerido(string texto, int minLength = 1, int maxLength = 0)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            texto = texto.Trim();

            if (texto.Length < minLength)
                return false;

            if (maxLength > 0 && texto.Length > maxLength)
                return false;

            return true;
        }

        /// <summary>
        /// Valida que un número esté en un rango específico
        /// </summary>
        public static bool ValidarRango(decimal valor, decimal min, decimal max)
        {
            return valor >= min && valor <= max;
        }

        /// <summary>
        /// Valida formato de cédula o documento de identidad (ecuador)
        /// </summary>
        public static bool ValidarCedula(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                return false;

            // Remover guiones y espacios
            cedula = Regex.Replace(cedula, @"[\s\-]", "");

            // Cédula ecuatoriana debe tener 10 dígitos
            if (cedula.Length != 10)
                return false;

            // Debe ser solo números
            if (!Regex.IsMatch(cedula, @"^\d+$"))
                return false;

            // Validar algoritmo de dígito verificador (cédula ecuatoriana)
            int[] coeficientes = { 2, 1, 2, 1, 2, 1, 2, 1, 2 };
            int suma = 0;

            for (int i = 0; i < 9; i++)
            {
                int digito = int.Parse(cedula[i].ToString());
                int producto = digito * coeficientes[i];
                
                if (producto >= 10)
                    producto -= 9;
                
                suma += producto;
            }

            int residuo = suma % 10;
            int digitoVerificador = residuo == 0 ? 0 : 10 - residuo;

            return digitoVerificador == int.Parse(cedula[9].ToString());
        }

        /// <summary>
        /// Valida que un archivo sea una imagen válida
        /// </summary>
        public static bool ValidarArchivoImagen(string nombreArchivo, long tamanioBytes, long maxTamanioBytes = 5242880)
        {
            if (string.IsNullOrWhiteSpace(nombreArchivo))
                return false;

            // Validar extensión
            string[] extensionesPermitidas = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
            string extension = System.IO.Path.GetExtension(nombreArchivo).ToLower();

            if (!extensionesPermitidas.Contains(extension))
                return false;

            // Validar tamaño
            if (tamanioBytes > maxTamanioBytes)
                return false;

            if (tamanioBytes <= 0)
                return false;

            return true;
        }

        /// <summary>
        /// Valida que dos contraseñas coincidan
        /// </summary>
        public static bool ValidarPasswordsCoinciden(string password1, string password2)
        {
            if (string.IsNullOrWhiteSpace(password1) || string.IsNullOrWhiteSpace(password2))
                return false;

            return password1 == password2;
        }

        /// <summary>
        /// Valida formato de URL
        /// </summary>
        public static bool ValidarURL(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return Uri.TryCreate(url, UriKind.Absolute, out Uri result) &&
                   (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>
        /// Valida que una fecha esté en un rango válido
        /// </summary>
        public static bool ValidarFechaRango(DateTime fecha, DateTime fechaMinima, DateTime fechaMaxima)
        {
            return fecha >= fechaMinima && fecha <= fechaMaxima;
        }

        /// <summary>
        /// Limpia y normaliza un texto (remueve espacios extras)
        /// </summary>
        public static string LimpiarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            return Regex.Replace(texto.Trim(), @"\s+", " ");
        }

        /// <summary>
        /// Valida formato de código postal
        /// </summary>
        public static bool ValidarCodigoPostal(string codigoPostal)
        {
            if (string.IsNullOrWhiteSpace(codigoPostal))
                return false;

            // Código postal ecuatoriano tiene 6 dígitos
            return Regex.IsMatch(codigoPostal.Trim(), @"^\d{6}$");
        }

        /// <summary>
        /// Obtiene mensaje de error para validación de email
        /// </summary>
        public static string MensajeErrorEmail => "Ingrese un correo electrónico válido.";

        /// <summary>
        /// Obtiene mensaje de error para validación de password
        /// </summary>
        public static string MensajeErrorPassword(int minLength = 6) => 
            $"La contraseña debe tener al menos {minLength} caracteres.";

        /// <summary>
        /// Obtiene mensaje de error para validación de teléfono
        /// </summary>
        public static string MensajeErrorTelefono => "Ingrese un número de teléfono válido (7-15 dígitos).";

        /// <summary>
        /// Obtiene mensaje de error para validación de fecha de nacimiento
        /// </summary>
        public static string MensajeErrorFechaNacimiento => "Debe ser mayor de 18 años.";

        /// <summary>
        /// Obtiene mensaje de error para validación de campo requerido
        /// </summary>
        public static string MensajeErrorRequerido(string campo) => 
            $"El campo {campo} es requerido.";

        /// <summary>
        /// Obtiene mensaje de error para validación de archivo imagen
        /// </summary>
        public static string MensajeErrorImagen(long maxTamanioMB = 5) => 
            $"El archivo debe ser una imagen válida (JPG, JPEG, PNG, GIF) y no exceder {maxTamanioMB}MB.";
    }
}
