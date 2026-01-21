using System;
using hogarAnimalia.Negocio;
using static hogarAnimalia.Negocio.ValidacionesBO;

namespace hogarAnimalia.Presentacion
{
    public partial class RecuperarPassword : System.Web.UI.Page
    {
        private RecuperarPasswordBO bo = new RecuperarPasswordBO();
        private string tokenGenerado = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Si ya está autenticado, redirigir al inicio
            if (Session["Usuario"] != null)
            {
                Response.Redirect("Default.aspx");
            }

            // Limpiar mensajes
            lblMensaje.Text = "";
            lblExito.Text = "";
            pnlExito.Visible = false;
        }

        protected void btnGenerarToken_Click(object sender, EventArgs e)
        {
            // Limpiar mensajes anteriores
            lblMensaje.Text = "";
            lblExito.Text = "";
            pnlExito.Visible = false;

            try
            {
                // Validar que el correo no esté vacío
                if (string.IsNullOrWhiteSpace(txtCorreo.Text))
                {
                    lblMensaje.Text = "Por favor, ingrese su correo electrónico.";
                    return;
                }

                string correoIngresado = txtCorreo.Text.Trim();

                // Validar formato de correo usando ValidacionesBO
                if (!ValidarEmail(correoIngresado))
                {
                    lblMensaje.Text = MensajeErrorEmail;
                    return;
                }

                // Generar token y enviar por correo
                tokenGenerado = bo.GenerarTokenRecuperacion(correoIngresado);

                // Guardar token en sesión para poder usarlo después
                Session["TokenRecuperacion"] = tokenGenerado;

                // Mostrar mensaje de éxito
                lblCorreoEnviado.Text = correoIngresado;
                pnlExito.Visible = true;
                lblExito.Text = "Token generado y enviado exitosamente. Revisa tu correo electrónico.";
            }
            catch (Exception ex)
            {
                // Log completo del error
                System.Diagnostics.Debug.WriteLine($"❌ Error en RecuperarPassword: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException.Message}");
                    System.Diagnostics.Debug.WriteLine($"InnerException StackTrace: {ex.InnerException.StackTrace}");
                }
                
                // Manejo de excepciones
                string mensajeError = ex.Message;
                if (ex.InnerException != null)
                {
                    mensajeError += $" | Detalle: {ex.InnerException.Message}";
                }
                
                switch (ex.Message)
                {
                    case "CORREO_NO_EXISTE":
                        lblMensaje.Text = "El correo electrónico no está registrado en el sistema.";
                        break;

                    case "USUARIO_INACTIVO":
                        lblMensaje.Text = "Su cuenta está inactiva. Contacte al administrador.";
                        break;

                    default:
                        // Si el mensaje contiene información sobre el correo, mostrarlo
                        // Mostrar el error completo para diagnóstico
                        lblMensaje.Text = $"❌ Error al generar el token:<br/><br/>{mensajeError}";
                        lblMensaje.Style.Add("white-space", "pre-wrap"); // Permitir saltos de línea
                        System.Diagnostics.Debug.WriteLine($"Error completo: {mensajeError}");
                        break;
                }
            }
        }

        protected void btnIrACambiar_Click(object sender, EventArgs e)
        {
            // Redirigir a la página de cambiar contraseña con el token
            if (Session["TokenRecuperacion"] != null)
            {
                Response.Redirect($"CambiarPassword.aspx?token={Session["TokenRecuperacion"]}");
            }
            else if (!string.IsNullOrEmpty(tokenGenerado))
            {
                Response.Redirect($"CambiarPassword.aspx?token={tokenGenerado}");
            }
            else
            {
                lblMensaje.Text = "Debe generar un token primero.";
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            // Limpiar sesión
            Session.Remove("TokenRecuperacion");
            Response.Redirect("Login.aspx");
        }
    }
}
