using System;
using hogarAnimalia.Negocio;
using static hogarAnimalia.Negocio.ValidacionesBO;

namespace hogarAnimalia.Presentacion
{
    public partial class Login : System.Web.UI.Page
    {
        private UsuarioBO bo = new UsuarioBO();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Si ya está autenticado, redirigir al inicio
            if (Session["Usuario"] != null)
            {
                Response.Redirect("Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Limpiar mensajes anteriores
            lblMensaje.Text = "";
            btnRecuperar.Visible = false;

            try
            {
                // Validar que los campos no estén vacíos (validación adicional)
                if (string.IsNullOrWhiteSpace(txtCorreo.Text) || 
                    string.IsNullOrWhiteSpace(txtClave.Text))
                {
                    lblMensaje.Text = "Por favor, complete todos los campos.";
                    return;
                }

                // Validaciones adicionales usando ValidacionesBO
                if (!ValidacionesBO.ValidarEmail(txtCorreo.Text.Trim()))
                {
                    lblMensaje.Text = ValidacionesBO.MensajeErrorEmail;
                    return;
                }

                if (!ValidacionesBO.ValidarPassword(txtClave.Text, 6))
                {
                    lblMensaje.Text = ValidacionesBO.MensajeErrorPassword(6);
                    return;
                }

                // Llamar a la capa de negocio (MODELO CASCADA) usando correo
                Usuario user = bo.ValidarLogin(txtCorreo.Text.Trim(), txtClave.Text);

                // Si llegamos aquí, el login fue exitoso
                Session["Usuario"] = user;

                // Obtener roles del usuario para redirigir según su rol
                Datos.UsuarioDAO usuarioDAO = new Datos.UsuarioDAO();
                var roles = usuarioDAO.ObtenerRolesUsuario(user.idUsuario);
                
                // Redirigir según el rol principal
                // Prioridad: Administrador > Veterinario > Inspector > Voluntario > Adoptante
                if (roles.Contains("Administrador"))
                {
                    Response.Redirect("Administrador.aspx");
                }
                else if (roles.Contains("Veterinario") || roles.Contains("Inspector"))
                {
                    // Por ahora, redirigir a Default.aspx (se pueden crear páginas específicas después)
                    Response.Redirect("Default.aspx");
                }
                else if (roles.Contains("Voluntario"))
                {
                    Response.Redirect("Default.aspx");
                }
                else if (roles.Contains("Adoptante"))
                {
                    // Adoptante va a su panel específico
                    Response.Redirect("Adoptante.aspx");
                }
                else
                {
                    // Si no tiene roles definidos, ir a Default
                    Response.Redirect("Default.aspx");
                }
            }
            catch (Exception ex)
            {
                // Log completo del error para depuración
                System.Diagnostics.Debug.WriteLine($"Error en Login: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                
                // Manejo de excepciones según el tipo de error
                string mensajeError = ex.Message;
                
                // También verificar si es una ArgumentException (que no tiene el mensaje esperado)
                if (ex is ArgumentException)
                {
                    mensajeError = ex.Message;
                }
                
                switch (mensajeError)
                {
                    case "CUENTA_BLOQUEADA":
                        lblMensaje.Text = "3 intentos fallidos. Cuenta bloqueada por 15 minutos. Use la opción 'Recuperar cuenta'.";
                        btnRecuperar.Visible = true;
                        break;

                    case "USUARIO_NO_EXISTE":
                    case "CORREO_NO_EXISTE":
                        lblMensaje.Text = "Correo electrónico no encontrado. Verifique sus credenciales.";
                        break;

                    case "USUARIO_INACTIVO":
                        lblMensaje.Text = "Su cuenta está inactiva. Contacte al administrador.";
                        break;

                    case "CREDENCIALES_INVALIDAS":
                        lblMensaje.Text = "Correo electrónico o contraseña incorrectos.";
                        break;

                    default:
                        // Mostrar el mensaje de error real para depuración
                        lblMensaje.Text = $"Error al iniciar sesión: {mensajeError}";
                        if (ex.InnerException != null)
                        {
                            lblMensaje.Text += $" | {ex.InnerException.Message}";
                        }
                        break;
                }
            }
        }

        protected void btnRecuperar_Click(object sender, EventArgs e)
        {
            // Redirigir a la página de recuperación de contraseña
            Response.Redirect("RecuperarPassword.aspx");
        }
    }
}
