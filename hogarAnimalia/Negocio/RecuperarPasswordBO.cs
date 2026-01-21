using System;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Lógica de negocio para recuperación de contraseña
    /// MODELO CASCADA: Esta capa se comunica con la capa de Datos (DAO)
    /// </summary>
    public class RecuperarPasswordBO
    {
        private UsuarioDAO dao = new UsuarioDAO();
        private EmailServiceBO emailService = new EmailServiceBO();
        
        /// <summary>
        /// Genera un token de recuperación de contraseña para el usuario
        /// </summary>
        /// <param name="correo">Correo electrónico del usuario</param>
        /// <returns>Token generado</returns>
        /// <exception cref="Exception">Lanza excepciones con mensajes específicos</exception>
        public string GenerarTokenRecuperacion(string correo)
        {
            // Validación de entrada
            if (string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("El correo electrónico no puede estar vacío.");
            }

            // Validar formato de correo básico
            if (!correo.Contains("@") || !correo.Contains("."))
            {
                throw new ArgumentException("Ingrese un correo electrónico válido.");
            }

            // Buscar usuario por correo
            Usuario user = dao.BuscarPorEmail(correo);

            if (user == null)
            {
                throw new Exception("CORREO_NO_EXISTE");
            }

            // Validar que el usuario esté activo
            if (!user.activo)
            {
                throw new Exception("USUARIO_INACTIVO");
            }

            // Generar token único (GUID)
            string token = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 16).ToUpper();
            
            // Establecer expiración (30 minutos)
            DateTime expiracion = DateTime.Now.AddMinutes(30);

            // Guardar token en la base de datos
            dao.GuardarTokenRecuperacion(user.idUsuario, token, expiracion);

            // Enviar token por correo electrónico
            try
            {
                string nombreUsuario = $"{user.nombre} {user.apellido}".Trim();
                if (string.IsNullOrWhiteSpace(nombreUsuario))
                {
                    nombreUsuario = user.correo; // Si no hay nombre, usar el correo
                }
                
                emailService.EnviarTokenRecuperacion(user.correo, nombreUsuario, token);
            }
            catch (Exception ex)
            {
                // Si falla el envío del correo, registrar el error pero no fallar la operación
                // El token ya se guardó en la BD, así que el usuario puede solicitarlo manualmente
                System.Diagnostics.Debug.WriteLine($"❌ Error al enviar correo: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException.Message}");
                    System.Diagnostics.Debug.WriteLine($"InnerException StackTrace: {ex.InnerException.StackTrace}");
                }
                
                // Incluir detalles del error interno si existe
                string mensajeError = ex.Message;
                if (ex.InnerException != null)
                {
                    mensajeError = $"{mensajeError} | Detalle: {ex.InnerException.Message}";
                }
                
                throw new Exception($"Token generado exitosamente, pero hubo un problema al enviar el correo: {mensajeError}. Contacte al administrador.");
            }

            return token;
        }

        /// <summary>
        /// Valida un token de recuperación de contraseña
        /// </summary>
        /// <param name="token">Token a validar</param>
        /// <returns>Usuario si el token es válido</returns>
        /// <exception cref="Exception">Lanza excepciones si el token no es válido</exception>
        public Usuario ValidarToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("El token no puede estar vacío.");
            }

            Usuario user = dao.ValidarTokenRecuperacion(token);

            if (user == null)
            {
                throw new Exception("TOKEN_INVALIDO");
            }

            return user;
        }

        /// <summary>
        /// Cambia la contraseña de un usuario usando un token válido
        /// </summary>
        /// <param name="token">Token de recuperación</param>
        /// <param name="nuevaPassword">Nueva contraseña en texto plano</param>
        /// <exception cref="Exception">Lanza excepciones si hay algún error</exception>
        public void CambiarPasswordConToken(string token, string nuevaPassword)
        {
            // Validar token
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("El token no puede estar vacío.");
            }

            // Validar nueva contraseña
            if (string.IsNullOrWhiteSpace(nuevaPassword))
            {
                throw new ArgumentException("La contraseña no puede estar vacía.");
            }

            if (nuevaPassword.Length < 6)
            {
                throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");
            }

            // Validar que el token sea válido
            Usuario user = ValidarToken(token);

            // Cifrar la nueva contraseña
            byte[] passwordCifrada = SeguridadBO.CifrarAES(nuevaPassword);

            // Actualizar la contraseña
            dao.ActualizarContrasena(user.idUsuario, passwordCifrada);

            // El método ActualizarContrasena ya limpia el token y resetea los intentos
        }
    }
}
