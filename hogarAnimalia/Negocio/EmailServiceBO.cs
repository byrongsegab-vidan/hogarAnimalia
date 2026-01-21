using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Servicio para envío de correos electrónicos
    /// </summary>
    public class EmailServiceBO
    {
        private string smtpServer;
        private int smtpPort;
        private bool enableSsl;
        private string smtpUser;
        private string smtpPassword;
        private string fromEmail;
        private string fromName;

        public EmailServiceBO()
        {
            // Obtener configuración desde Web.config
            smtpServer = ConfigurationManager.AppSettings["SmtpServer"] ?? "smtp.gmail.com";
            smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"] ?? "587");
            enableSsl = bool.Parse(ConfigurationManager.AppSettings["SmtpEnableSsl"] ?? "true");
            smtpUser = ConfigurationManager.AppSettings["SmtpUser"] ?? "";
            
            // Quitar espacios de la contraseña de aplicación (Gmail las genera con espacios)
            string passwordRaw = ConfigurationManager.AppSettings["SmtpPassword"] ?? "";
            smtpPassword = passwordRaw.Replace(" ", "").Trim(); // Quitar todos los espacios y espacios al inicio/final
            
            fromEmail = ConfigurationManager.AppSettings["SmtpFromEmail"] ?? "";
            fromName = ConfigurationManager.AppSettings["SmtpFromName"] ?? "Hogar Animalia";
            
            // Verificar configuración
            if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPassword))
            {
                throw new Exception($"Configuración SMTP incompleta. User: '{(string.IsNullOrWhiteSpace(smtpUser) ? "VACÍO" : smtpUser)}', Password: '{(string.IsNullOrWhiteSpace(smtpPassword) ? "VACÍO" : "CONFIGURADO")}'");
            }
        }

        /// <summary>
        /// Envía un correo electrónico
        /// </summary>
        /// <param name="to">Destinatario</param>
        /// <param name="subject">Asunto</param>
        /// <param name="body">Cuerpo del mensaje (HTML o texto plano)</param>
        /// <param name="isHtml">Indica si el cuerpo es HTML</param>
        /// <exception cref="Exception">Lanza excepciones si hay algún error</exception>
        public void EnviarCorreo(string to, string subject, string body, bool isHtml = true)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(to))
                {
                    throw new ArgumentException("El destinatario no puede estar vacío.");
                }

                if (string.IsNullOrWhiteSpace(smtpServer) || string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPassword))
                {
                    System.Diagnostics.Debug.WriteLine("=== CONFIGURACIÓN SMTP ===");
                    System.Diagnostics.Debug.WriteLine($"Server: {smtpServer}");
                    System.Diagnostics.Debug.WriteLine($"Port: {smtpPort}");
                    System.Diagnostics.Debug.WriteLine($"SSL: {enableSsl}");
                    System.Diagnostics.Debug.WriteLine($"User: {smtpUser}");
                    System.Diagnostics.Debug.WriteLine($"Password (length): {smtpPassword?.Length ?? 0}");
                    System.Diagnostics.Debug.WriteLine($"FromEmail: {fromEmail}");
                    throw new Exception("La configuración SMTP no está completa. Verifique Web.config.");
                }
                
                // Log de configuración (sin mostrar la contraseña completa por seguridad)
                System.Diagnostics.Debug.WriteLine("=== INTENTANDO ENVIAR CORREO ===");
                System.Diagnostics.Debug.WriteLine($"Server: {smtpServer}:{smtpPort}");
                System.Diagnostics.Debug.WriteLine($"User: {smtpUser}");
                System.Diagnostics.Debug.WriteLine($"Password length: {smtpPassword.Length} caracteres");
                System.Diagnostics.Debug.WriteLine($"From: {fromEmail} ({fromName})");
                System.Diagnostics.Debug.WriteLine($"To: {to}");

                // Crear mensaje
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromEmail, fromName, Encoding.UTF8);
                    mail.To.Add(new MailAddress(to));
                    mail.Subject = subject;
                    mail.SubjectEncoding = Encoding.UTF8;
                    mail.Body = body;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.IsBodyHtml = isHtml;
                    mail.Priority = MailPriority.Normal;

                    // Configurar cliente SMTP
                    using (SmtpClient client = new SmtpClient())
                    {
                        client.Host = smtpServer;
                        client.Port = smtpPort;
                        client.EnableSsl = enableSsl;
                        client.UseDefaultCredentials = false;
                        
                        // Validar que la contraseña no esté vacía después de quitar espacios
                        if (string.IsNullOrWhiteSpace(smtpPassword))
                        {
                            throw new Exception("La contraseña SMTP está vacía después de procesarla. Verifica que la contraseña de aplicación esté correctamente configurada en Web.config.");
                        }
                        
                        client.Credentials = new NetworkCredential(smtpUser, smtpPassword);
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        client.Timeout = 60000; // 60 segundos de timeout (aumentado)

                        System.Diagnostics.Debug.WriteLine("Intentando conectar al servidor SMTP...");
                        
                        try
                        {
                            // Enviar correo
                            client.Send(mail);
                            System.Diagnostics.Debug.WriteLine("✅ Correo enviado exitosamente");
                        }
                        catch (SmtpFailedRecipientsException smtpEx)
                        {
                            // Error específico de destinatario
                            throw new SmtpException($"Error al enviar al destinatario: {smtpEx.Message}", smtpEx);
                        }
                        catch (SmtpException ex)
                        {
                            // Re-lanzar con más información
                            throw;
                        }
                    }
                }
            }
            catch (SmtpException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error SMTP: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StatusCode: {ex.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException.Message}");
                    System.Diagnostics.Debug.WriteLine($"InnerException StackTrace: {ex.InnerException.StackTrace}");
                }
                
                // Mensaje más descriptivo según el código de error
                string mensajeError = "Error al enviar el correo electrónico. ";
                
                // Errores de autenticación comunes de Gmail
                if (ex.Message.Contains("5.7.0") || ex.Message.Contains("535") || 
                    ex.Message.Contains("Authentication failed") || ex.Message.Contains("authentication"))
                {
                    mensajeError += $"Error de autenticación (5.7.0). Verifica: 1) La contraseña de aplicación es correcta (sin espacios), 2) La verificación en dos pasos está activada, 3) Generaste una nueva contraseña si la anterior no funcionó. Error específico: {ex.Message}";
                }
                else if (ex.Message.Contains("5.7.1"))
                {
                    mensajeError += $"Gmail bloqueó el acceso. Puede necesitar permitir 'Acceso de aplicaciones menos seguras' o verificar la contraseña de aplicación. Error: {ex.Message}";
                }
                else if (ex.Message.Contains("timeout") || ex.Message.Contains("connection") || ex.Message.Contains("Unable to connect"))
                {
                    mensajeError += $"Error de conexión al servidor SMTP. Verifica: 1) Conexión a internet, 2) Firewall permite puerto 587, 3) Antivirus no bloquea. Error: {ex.Message}";
                }
                else
                {
                    mensajeError += $"Error SMTP: {ex.Message}";
                }
                
                throw new Exception(mensajeError, ex);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error genérico en EmailServiceBO: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException.Message}");
                    System.Diagnostics.Debug.WriteLine($"InnerException StackTrace: {ex.InnerException.StackTrace}");
                }
                
                // Incluir el mensaje de InnerException en el mensaje principal si existe
                string mensajeCompleto = ex.Message;
                if (ex.InnerException != null)
                {
                    mensajeCompleto += $" | Detalle: {ex.InnerException.Message}";
                }
                
                throw new Exception(mensajeCompleto, ex);
            }
        }

        /// <summary>
        /// Envía el token de recuperación de contraseña por correo
        /// </summary>
        /// <param name="correoUsuario">Correo del usuario</param>
        /// <param name="nombreUsuario">Nombre del usuario</param>
        /// <param name="token">Token de recuperación</param>
        public void EnviarTokenRecuperacion(string correoUsuario, string nombreUsuario, string token)
        {
            string subject = "Recuperación de Contraseña - Hogar Animalia";
            
            // URL para cambiar la contraseña (construir dinámicamente)
            string baseUrl = System.Web.HttpContext.Current?.Request?.Url?.GetLeftPart(System.UriPartial.Authority) ?? "http://localhost";
            string cambiarPasswordUrl = $"{baseUrl}/Presentacion/CambiarPassword.aspx?token={token}";

            StringBuilder body = new StringBuilder();
            body.AppendLine("<!DOCTYPE html>");
            body.AppendLine("<html>");
            body.AppendLine("<head>");
            body.AppendLine("<meta charset='UTF-8'>");
            body.AppendLine("<style>");
            body.AppendLine("body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; }");
            body.AppendLine(".container { max-width: 600px; margin: 0 auto; padding: 20px; }");
            body.AppendLine(".header { background-color: #18d26e; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }");
            body.AppendLine(".content { background-color: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }");
            body.AppendLine(".token-box { background-color: #fff; border: 2px solid #18d26e; padding: 15px; margin: 20px 0; text-align: center; border-radius: 5px; }");
            body.AppendLine(".token { font-size: 24px; font-weight: bold; color: #18d26e; letter-spacing: 2px; }");
            body.AppendLine(".button { display: inline-block; background-color: #18d26e; color: white; padding: 12px 30px; text-decoration: none; border-radius: 5px; margin: 20px 0; }");
            body.AppendLine(".button:hover { background-color: #15b85a; }");
            body.AppendLine(".footer { margin-top: 30px; padding-top: 20px; border-top: 1px solid #ddd; font-size: 12px; color: #666; }");
            body.AppendLine(".warning { background-color: #fff3cd; border-left: 4px solid #ffc107; padding: 10px; margin: 15px 0; }");
            body.AppendLine("</style>");
            body.AppendLine("</head>");
            body.AppendLine("<body>");
            body.AppendLine("<div class='container'>");
            body.AppendLine("<div class='header'>");
            body.AppendLine("<h1>Hogar Animalia</h1>");
            body.AppendLine("<h2>Recuperación de Contraseña</h2>");
            body.AppendLine("</div>");
            body.AppendLine("<div class='content'>");
            body.AppendLine($"<p>Hola <strong>{nombreUsuario}</strong>,</p>");
            body.AppendLine("<p>Has solicitado recuperar tu contraseña. A continuación encontrarás tu token de recuperación:</p>");
            body.AppendLine("<div class='token-box'>");
            body.AppendLine($"<div class='token'>{token}</div>");
            body.AppendLine("</div>");
            body.AppendLine("<p style='text-align: center;'>");
            body.AppendLine($"<a href='{cambiarPasswordUrl}' class='button'>Cambiar Contraseña</a>");
            body.AppendLine("</p>");
            body.AppendLine("<p>O copia y pega el token en la página de recuperación de contraseña.</p>");
            body.AppendLine("<div class='warning'>");
            body.AppendLine("<strong>⚠️ Importante:</strong> Este token expirará en <strong>30 minutos</strong>. Si no solicitaste este cambio, ignora este correo.");
            body.AppendLine("</div>");
            body.AppendLine("<div class='footer'>");
            body.AppendLine("<p>Este es un correo automático, por favor no respondas a este mensaje.</p>");
            body.AppendLine("<p>© 2024 Hogar Animalia. Todos los derechos reservados.</p>");
            body.AppendLine("</div>");
            body.AppendLine("</div>");
            body.AppendLine("</div>");
            body.AppendLine("</body>");
            body.AppendLine("</html>");

            EnviarCorreo(correoUsuario, subject, body.ToString(), true);
        }
    }
}
