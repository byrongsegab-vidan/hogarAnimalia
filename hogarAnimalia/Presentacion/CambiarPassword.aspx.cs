using System;
using hogarAnimalia.Negocio;
using static hogarAnimalia.Negocio.ValidacionesBO;

namespace hogarAnimalia.Presentacion
{
    public partial class CambiarPassword : System.Web.UI.Page
    {
        private RecuperarPasswordBO bo = new RecuperarPasswordBO();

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

            // Si viene un token por query string, cargarlo en el campo
            if (!IsPostBack)
            {
                string tokenQuery = Request.QueryString["token"];
                if (!string.IsNullOrEmpty(tokenQuery))
                {
                    txtToken.Text = tokenQuery;
                }

                // También verificar si hay token en sesión
                if (Session["TokenRecuperacion"] != null)
                {
                    txtToken.Text = Session["TokenRecuperacion"].ToString();
                }
            }
        }

        protected void btnCambiarPassword_Click(object sender, EventArgs e)
        {
            // Limpiar mensajes anteriores
            lblMensaje.Text = "";
            lblExito.Text = "";

            try
            {
                // Validar que todos los campos estén completos
                if (string.IsNullOrWhiteSpace(txtToken.Text))
                {
                    lblMensaje.Text = "Ingrese el token de recuperación.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNuevaPassword.Text))
                {
                    lblMensaje.Text = "Ingrese la nueva contraseña.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtConfirmarPassword.Text))
                {
                    lblMensaje.Text = "Confirme la nueva contraseña.";
                    return;
                }

                // Validar contraseña usando ValidacionesBO
                if (!ValidarPassword(txtNuevaPassword.Text, 6))
                {
                    lblMensaje.Text = MensajeErrorPassword(6);
                    return;
                }

                // Validar que las contraseñas coincidan usando ValidacionesBO
                if (!ValidarPasswordsCoinciden(txtNuevaPassword.Text, txtConfirmarPassword.Text))
                {
                    lblMensaje.Text = "Las contraseñas no coinciden.";
                    return;
                }

                // Cambiar la contraseña usando el token
                bo.CambiarPasswordConToken(txtToken.Text.Trim().ToUpper(), txtNuevaPassword.Text);

                // Éxito - mostrar mensaje y redirigir después de 3 segundos
                lblExito.Text = "Contraseña cambiada exitosamente. Redirigiendo al login...";
                lblMensaje.Text = "";

                // Limpiar sesión
                Session.Remove("TokenRecuperacion");

                // Ocultar formulario
                txtToken.Enabled = false;
                txtNuevaPassword.Enabled = false;
                txtConfirmarPassword.Enabled = false;
                btnCambiarPassword.Enabled = false;

                // Redirigir después de 3 segundos
                Response.AddHeader("Refresh", "3;url=Login.aspx");
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                switch (ex.Message)
                {
                    case "TOKEN_INVALIDO":
                        lblMensaje.Text = "El token ingresado es inválido o ha expirado. Solicite un nuevo token.";
                        break;

                    default:
                        lblMensaje.Text = "Error al cambiar la contraseña: " + ex.Message;
                        System.Diagnostics.Debug.WriteLine($"Error en CambiarPassword: {ex.Message}");
                        break;
                }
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
