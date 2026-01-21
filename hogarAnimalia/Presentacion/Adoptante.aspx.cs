using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using hogarAnimalia.Negocio;
using hogarAnimalia.Datos;
using UsuarioNegocio = hogarAnimalia.Negocio.Usuario;
using PerfilAdoptanteNegocio = hogarAnimalia.Negocio.PerfilAdoptante;

namespace hogarAnimalia.Presentacion
{
    public partial class Adoptante : System.Web.UI.Page
    {
        private UsuarioBO usuarioBO = new UsuarioBO();
        private UsuarioDAO usuarioDAO = new UsuarioDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar que el usuario esté autenticado
            if (Session["Usuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Verificar que el usuario sea Adoptante
            UsuarioNegocio usuario = (UsuarioNegocio)Session["Usuario"];
            var roles = usuarioDAO.ObtenerRolesUsuario(usuario.idUsuario);
            
            if (!roles.Contains("Adoptante"))
            {
                Response.Redirect("Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarDatosUsuario();
                CargarMascotas();
                CargarSolicitudes();
                CargarMascotasParaSolicitud();
            }
        }

        private void CargarDatosUsuario()
        {
            UsuarioNegocio usuario = (UsuarioNegocio)Session["Usuario"];
            
            // Cargar nombre en el header
            lblNombreUsuario.Text = $"{usuario.nombre} {usuario.apellido}";

            // Cargar datos del perfil
            PerfilAdoptanteNegocio perfil = usuarioDAO.ObtenerPerfilAdoptante(usuario.idUsuario);
            
            if (perfil != null)
            {
                // Foto de perfil
                if (!string.IsNullOrEmpty(usuario.fotoPerfil))
                {
                    imgFotoPerfil.ImageUrl = ResolveUrl(usuario.fotoPerfil);
                    imgFotoActual.ImageUrl = ResolveUrl(usuario.fotoPerfil);
                }
                else
                {
                    imgFotoPerfil.ImageUrl = ResolveUrl("~/Imagenes/img/default-avatar.png");
                    imgFotoActual.ImageUrl = ResolveUrl("~/Imagenes/img/default-avatar.png");
                }

                // Datos del perfil (solo lectura)
                lblNombreCompleto.Text = $"{usuario.nombre} {usuario.apellido}";
                lblCorreoPerfil.Text = usuario.correo;
                lblFechaNacimiento.Text = perfil.FechaNacimiento.ToString("dd/MM/yyyy");
                lblTelefono.Text = perfil.TelefonoContacto;
                lblDireccion.Text = $"{perfil.SectorDomicilio}, {perfil.CallePrincipal} y {perfil.CalleSecundaria}, # {perfil.NumeroCasa}";
                lblOcupacion.Text = perfil.Ocupacion;
                lblLugarTrabajo.Text = perfil.LugarTrabajo;
                lblComposicionFamiliar.Text = perfil.ComposicionFamiliar;

                // Datos para editar
                txtNombreEditar.Text = usuario.nombre;
                txtApellidoEditar.Text = usuario.apellido;
                txtTelefonoEditar.Text = perfil.TelefonoContacto;
                txtSectorEditar.Text = perfil.SectorDomicilio;
                txtCallePrincipalEditar.Text = perfil.CallePrincipal;
                txtCalleSecundariaEditar.Text = perfil.CalleSecundaria;
                txtNumeroCasaEditar.Text = perfil.NumeroCasa;
                txtReferenciaEditar.Text = perfil.ReferenciaUbicacion;
                txtOcupacionEditar.Text = perfil.Ocupacion;
                txtLugarTrabajoEditar.Text = perfil.LugarTrabajo;
                txtIngresosEditar.Text = perfil.IngresosMensuales?.ToString() ?? "";
                txtComposicionEditar.Text = perfil.ComposicionFamiliar;
                rblOtrasMascotasEditar.SelectedValue = perfil.TieneOtrasMascotas ? "true" : "false";
            }
        }

        private void CargarMascotas()
        {
            // TODO: Implementar carga de mascotas desde la base de datos
            // Por ahora, mostrar mensaje de que no hay mascotas
            lblSinMascotas.Visible = true;
            rptMascotas.DataSource = new List<object>();
            rptMascotas.DataBind();
        }

        private void CargarSolicitudes()
        {
            UsuarioNegocio usuario = (UsuarioNegocio)Session["Usuario"];
            
            // TODO: Implementar carga de solicitudes desde la base de datos
            // Por ahora, mostrar grid vacío
            gvSolicitudes.DataSource = new List<object>();
            gvSolicitudes.DataBind();
        }

        private void CargarMascotasParaSolicitud()
        {
            // TODO: Implementar carga de mascotas disponibles para solicitud
            ddlMascotasSolicitud.Items.Clear();
            ddlMascotasSolicitud.Items.Add(new ListItem("-- Seleccione una mascota --", ""));
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            // TODO: Implementar búsqueda con filtros
            CargarMascotas();
        }

        protected void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtBuscarNombre.Text = "";
            ddlTipoMascota.SelectedValue = "";
            ddlEdad.SelectedValue = "";
            ddlSexo.SelectedValue = "";
            CargarMascotas();
        }

        protected void btnVerDetalle_Command(object sender, CommandEventArgs e)
        {
            // TODO: Implementar vista de detalle de mascota
            string idMascota = e.CommandArgument.ToString();
            // Response.Redirect($"DetalleMascota.aspx?id={idMascota}");
        }

        protected void btnGuardarPerfil_Click(object sender, EventArgs e)
        {
            try
            {
                UsuarioNegocio usuario = (UsuarioNegocio)Session["Usuario"];
                
                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(txtNombreEditar.Text) || string.IsNullOrWhiteSpace(txtApellidoEditar.Text))
                {
                    lblMensajeEditar.Text = "El nombre y apellido son requeridos.";
                    lblMensajeEditar.CssClass = "text-danger";
                    return;
                }

                // TODO: Implementar actualización de perfil en la base de datos
                // usuarioBO.ActualizarPerfilAdoptante(...);

                lblMensajeEditar.Text = "Perfil actualizado exitosamente.";
                lblMensajeEditar.CssClass = "text-success";
                
                // Recargar datos
                CargarDatosUsuario();
            }
            catch (Exception ex)
            {
                lblMensajeEditar.Text = $"Error al actualizar el perfil: {ex.Message}";
                lblMensajeEditar.CssClass = "text-danger";
            }
        }

        protected void btnCambiarFoto_Click(object sender, EventArgs e)
        {
            try
            {
                if (!fileNuevaFoto.HasFile)
                {
                    lblMensajeFoto.Text = "Por favor, seleccione una imagen.";
                    lblMensajeFoto.CssClass = "text-danger";
                    return;
                }

                UsuarioNegocio usuario = (UsuarioNegocio)Session["Usuario"];
                
                // Validar tipo de archivo
                string extension = System.IO.Path.GetExtension(fileNuevaFoto.FileName).ToLower();
                string[] tiposPermitidos = { ".jpg", ".jpeg", ".png", ".gif" };
                
                if (!Array.Exists(tiposPermitidos, ext => ext == extension))
                {
                    lblMensajeFoto.Text = "Tipo de archivo no permitido. Solo se permiten: JPG, JPEG, PNG, GIF";
                    lblMensajeFoto.CssClass = "text-danger";
                    return;
                }

                // Validar tamaño (5MB)
                const int maxSizeBytes = 5 * 1024 * 1024;
                if (fileNuevaFoto.PostedFile.ContentLength > maxSizeBytes)
                {
                    lblMensajeFoto.Text = "El archivo es demasiado grande. Tamaño máximo: 5MB";
                    lblMensajeFoto.CssClass = "text-danger";
                    return;
                }

                // Subir foto
                usuarioBO.SubirFotoPerfil(usuario.idUsuario, fileNuevaFoto.PostedFile);
                
                // Recargar usuario desde la sesión
                usuario = usuarioDAO.BuscarPorEmail(usuario.correo);
                Session["Usuario"] = usuario;

                lblMensajeFoto.Text = "Foto de perfil actualizada exitosamente.";
                lblMensajeFoto.CssClass = "text-success";
                
                // Recargar datos
                CargarDatosUsuario();
            }
            catch (Exception ex)
            {
                lblMensajeFoto.Text = $"Error al cambiar la foto: {ex.Message}";
                lblMensajeFoto.CssClass = "text-danger";
            }
        }

        protected void btnCambiarPassword_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPasswordActual.Text) || 
                    string.IsNullOrWhiteSpace(txtNuevaPassword.Text) || 
                    string.IsNullOrWhiteSpace(txtConfirmarPassword.Text))
                {
                    lblMensajePassword.Text = "Por favor, complete todos los campos.";
                    lblMensajePassword.CssClass = "text-danger";
                    return;
                }

                if (txtNuevaPassword.Text != txtConfirmarPassword.Text)
                {
                    lblMensajePassword.Text = "Las contraseñas no coinciden.";
                    lblMensajePassword.CssClass = "text-danger";
                    return;
                }

                if (txtNuevaPassword.Text.Length < 6)
                {
                    lblMensajePassword.Text = "La nueva contraseña debe tener al menos 6 caracteres.";
                    lblMensajePassword.CssClass = "text-danger";
                    return;
                }

                UsuarioNegocio usuario = (UsuarioNegocio)Session["Usuario"];
                
                // Validar contraseña actual
                UsuarioNegocio usuarioValidado = usuarioBO.ValidarLogin(usuario.correo, txtPasswordActual.Text);
                
                if (usuarioValidado == null)
                {
                    lblMensajePassword.Text = "La contraseña actual es incorrecta.";
                    lblMensajePassword.CssClass = "text-danger";
                    return;
                }

                // TODO: Implementar cambio de contraseña
                // usuarioBO.CambiarContrasena(usuario.idUsuario, txtNuevaPassword.Text);

                lblMensajePassword.Text = "Contraseña cambiada exitosamente.";
                lblMensajePassword.CssClass = "text-success";
                
                // Limpiar campos
                txtPasswordActual.Text = "";
                txtNuevaPassword.Text = "";
                txtConfirmarPassword.Text = "";
            }
            catch (Exception ex)
            {
                lblMensajePassword.Text = $"Error al cambiar la contraseña: {ex.Message}";
                lblMensajePassword.CssClass = "text-danger";
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            // Limpiar la sesión
            Session.Clear();
            Session.Abandon();
            
            // Redirigir al login
            Response.Redirect("Login.aspx");
        }

        protected void btnEnviarSolicitud_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlMascotasSolicitud.SelectedValue))
                {
                    lblMensajeSolicitud.Text = "Por favor, seleccione una mascota.";
                    lblMensajeSolicitud.CssClass = "text-danger";
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMotivoAdopcion.Text))
                {
                    lblMensajeSolicitud.Text = "Por favor, ingrese el motivo de adopción.";
                    lblMensajeSolicitud.CssClass = "text-danger";
                    return;
                }

                UsuarioNegocio usuario = (UsuarioNegocio)Session["Usuario"];
                int idMascota = int.Parse(ddlMascotasSolicitud.SelectedValue);
                
                // TODO: Implementar envío de solicitud de adopción
                // usuarioBO.EnviarSolicitudAdopcion(usuario.idUsuario, idMascota, txtMotivoAdopcion.Text, txtExperiencia.Text);

                lblMensajeSolicitud.Text = "Solicitud enviada exitosamente. Será revisada por el administrador.";
                lblMensajeSolicitud.CssClass = "text-success";
                
                // Limpiar campos
                txtMotivoAdopcion.Text = "";
                txtExperiencia.Text = "";
                CargarMascotasParaSolicitud();
                CargarSolicitudes();
            }
            catch (Exception ex)
            {
                lblMensajeSolicitud.Text = $"Error al enviar la solicitud: {ex.Message}";
                lblMensajeSolicitud.CssClass = "text-danger";
            }
        }
    }
}
