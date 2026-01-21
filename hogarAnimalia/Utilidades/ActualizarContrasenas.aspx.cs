using System;
using System.Linq;
using hogarAnimalia.Negocio;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Utilidades
{
    public partial class ActualizarContrasenas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarUsuarios();
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            lblExito.Text = "";

            try
            {
                if (string.IsNullOrWhiteSpace(txtCorreo.Text))
                {
                    lblMensaje.Text = "Ingrese un correo.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNuevaPassword.Text))
                {
                    lblMensaje.Text = "Ingrese una contraseña.";
                    return;
                }

                // Obtener el usuario
                UsuarioDAO dao = new UsuarioDAO();
                Negocio.Usuario user = dao.BuscarPorEmail(txtCorreo.Text.Trim());

                if (user == null)
                {
                    lblMensaje.Text = "Usuario no encontrado.";
                    return;
                }

                // Cifrar la nueva contraseña
                byte[] passwordCifrada = SeguridadBO.CifrarAES(txtNuevaPassword.Text);

                // Actualizar en la BD
                dao.ActualizarContrasena(user.idUsuario, passwordCifrada);

                lblExito.Text = $"Contraseña actualizada exitosamente para {user.correo}. " +
                               $"Longitud cifrada: {passwordCifrada.Length} bytes.";

                // Limpiar campos
                txtNuevaPassword.Text = "";

                // Recargar lista
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void CargarUsuarios()
        {
            try
            {
                using (var dc = Conexion.ObtenerDataContext())
                {
                    var usuarios = (from u in dc.Usuario
                                  select new
                                  {
                                      idUsuario = u.IdUsuario,
                                      correo = u.Correo ?? "",
                                      nombre = u.Nombre ?? "",
                                      apellido = u.Apellido ?? "",
                                      contrasena = u.Contrasena,
                                      activo = u.Activo ?? false
                                  }).ToList();

                    gvUsuarios.DataSource = usuarios;
                    gvUsuarios.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar usuarios: " + ex.Message;
            }
        }

        protected string GetContrasenaLength(object contrasena)
        {
            if (contrasena == null)
                return "0 bytes";

            if (contrasena is System.Data.Linq.Binary binary)
            {
                return $"{binary.Length} bytes";
            }

            if (contrasena is byte[] bytes)
            {
                return $"{bytes.Length} bytes";
            }

            return "N/A";
        }
    }
}
