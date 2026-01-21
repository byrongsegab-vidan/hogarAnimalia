using System;
using System.IO;
using System.Web;
using hogarAnimalia.Negocio;

namespace hogarAnimalia.Presentacion
{
    public partial class PerfilUsuario : System.Web.UI.Page
    {
        private UsuarioBO bo = new UsuarioBO();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar que el usuario esté autenticado
            if (Session["Usuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarFotoPerfil();
            }
        }

        /// <summary>
        /// Carga la foto de perfil del usuario actual
        /// </summary>
        private void CargarFotoPerfil()
        {
            try
            {
                Usuario user = (Usuario)Session["Usuario"];
                
                if (user != null && !string.IsNullOrEmpty(user.fotoPerfil))
                {
                    imgFotoPerfil.ImageUrl = user.fotoPerfil;
                    imgFotoPerfil.Visible = true;
                }
                else
                {
                    // Mostrar imagen por defecto
                    imgFotoPerfil.ImageUrl = "~/Imagenes/img/logo.png";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar foto de perfil: {ex.Message}");
                imgFotoPerfil.ImageUrl = "~/Imagenes/img/logo.png";
            }
        }

        protected void btnSubirFoto_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            lblExito.Text = "";

            try
            {
                // Verificar que el usuario esté autenticado
                if (Session["Usuario"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                Usuario user = (Usuario)Session["Usuario"];

                // Verificar que se haya seleccionado un archivo
                if (!fileUploadFoto.HasFile)
                {
                    lblMensaje.Text = "Por favor, seleccione un archivo.";
                    return;
                }

                // Validar tipo de archivo
                string extension = Path.GetExtension(fileUploadFoto.FileName).ToLower();
                string[] tiposPermitidos = { ".jpg", ".jpeg", ".png", ".gif" };

                if (!tiposPermitidos.Contains(extension))
                {
                    lblMensaje.Text = "Tipo de archivo no permitido. Solo se permiten: JPG, JPEG, PNG, GIF";
                    return;
                }

                // Validar tamaño (máximo 5MB)
                const int maxSizeBytes = 5 * 1024 * 1024; // 5MB
                if (fileUploadFoto.PostedFile.ContentLength > maxSizeBytes)
                {
                    lblMensaje.Text = "El archivo es demasiado grande. Tamaño máximo: 5MB";
                    return;
                }

                // Subir la foto usando la capa de negocio
                string rutaFoto = bo.SubirFotoPerfil(user.idUsuario, fileUploadFoto.PostedFile);

                // Actualizar el objeto de sesión con la nueva ruta
                user.fotoPerfil = rutaFoto;
                Session["Usuario"] = user;

                // Recargar la foto
                CargarFotoPerfil();

                lblExito.Text = "Foto de perfil actualizada exitosamente.";
                fileUploadFoto.Attributes["value"] = ""; // Limpiar el FileUpload

            }
            catch (ArgumentException ex)
            {
                lblMensaje.Text = ex.Message;
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al subir la foto: " + ex.Message;
                System.Diagnostics.Debug.WriteLine($"Error en btnSubirFoto_Click: {ex.Message}\n{ex.StackTrace}");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Administrador.aspx");
        }

        protected void cvArchivo_ServerValidate(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            // Validación adicional en el servidor
            if (!fileUploadFoto.HasFile)
            {
                args.IsValid = false;
                return;
            }

            string extension = Path.GetExtension(fileUploadFoto.FileName).ToLower();
            string[] tiposPermitidos = { ".jpg", ".jpeg", ".png", ".gif" };

            if (!tiposPermitidos.Contains(extension))
            {
                args.IsValid = false;
                return;
            }

            args.IsValid = true;
        }
    }
}
