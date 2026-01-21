using System;
using System.Linq;
using System.Web.UI.WebControls;
using hogarAnimalia.Negocio;

namespace hogarAnimalia.Presentacion.Mantenimiento
{
    public partial class UsuarioRolMantenimiento : System.Web.UI.Page
    {
        private UsuarioBO usuarioBO = new UsuarioBO();
        private RolBO rolBO = new RolBO();

        private int IdRolSeleccionado
        {
            get => ViewState["IdRolSeleccionado"] != null ? (int)ViewState["IdRolSeleccionado"] : -1;
            set => ViewState["IdRolSeleccionado"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/Presentacion/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarUsuarios();
                CargarRoles();
                CargarAsignaciones();
                OcultarMensajes();
                CambiarModoAgregar();
            }
        }

        private void CargarUsuarios()
        {
            var usuarios = usuarioBO.ListarTodos();
            ddlUsuario.Items.Clear();
            ddlUsuario.Items.Add(new ListItem("-- Seleccione --", ""));
            foreach (var usuario in usuarios)
            {
                string display = $"{usuario.nombre} {usuario.apellido} ({usuario.correo})";
                ddlUsuario.Items.Add(new ListItem(display, usuario.idUsuario.ToString()));
            }
        }

        private void CargarRoles()
        {
            var roles = rolBO.ListarTodos();
            ddlRol.Items.Clear();
            ddlRol.Items.Add(new ListItem("-- Seleccione --", ""));
            foreach (var rol in roles)
            {
                ddlRol.Items.Add(new ListItem(rol.Nombre, rol.IdRol.ToString()));
            }
        }

        private void CargarAsignaciones()
        {
            if (string.IsNullOrWhiteSpace(ddlUsuario.SelectedValue))
            {
                gvUsuarioRoles.DataSource = null;
                gvUsuarioRoles.DataBind();
                return;
            }

            int idUsuario = int.Parse(ddlUsuario.SelectedValue);
            var roles = usuarioBO.ObtenerRolesUsuarioDetalle(idUsuario);
            gvUsuarioRoles.DataSource = roles;
            gvUsuarioRoles.DataBind();
        }

        protected void ddlUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            CambiarModoAgregar();
            CargarAsignaciones();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                OcultarMensajes();

                if (!Page.IsValid)
                {
                    return;
                }

                int idUsuario = int.Parse(ddlUsuario.SelectedValue);
                int idRol = int.Parse(ddlRol.SelectedValue);

                if (IdRolSeleccionado > 0)
                {
                    if (IdRolSeleccionado == idRol)
                    {
                        MostrarError("No hay cambios en la asignación.");
                        return;
                    }

                    usuarioBO.QuitarRolUsuario(idUsuario, IdRolSeleccionado);
                    usuarioBO.AsignarRolUsuario(idUsuario, idRol);
                    MostrarExito("Asignación actualizada exitosamente.");
                }
                else
                {
                    usuarioBO.AsignarRolUsuario(idUsuario, idRol);
                    MostrarExito("Rol asignado exitosamente.");
                }

                CambiarModoAgregar();
                CargarAsignaciones();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                OcultarMensajes();

                if (IdRolSeleccionado <= 0 || string.IsNullOrWhiteSpace(ddlUsuario.SelectedValue))
                {
                    MostrarError("Debe seleccionar una asignación para eliminar.");
                    return;
                }

                int idUsuario = int.Parse(ddlUsuario.SelectedValue);
                usuarioBO.QuitarRolUsuario(idUsuario, IdRolSeleccionado);

                MostrarExito("Asignación eliminada exitosamente.");
                CambiarModoAgregar();
                CargarAsignaciones();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void gvUsuarioRoles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                IdRolSeleccionado = Convert.ToInt32(gvUsuarioRoles.DataKeys[indice].Value);
                ddlRol.SelectedValue = IdRolSeleccionado.ToString();
                CambiarModoEdicion();
            }
        }

        protected void gvUsuarioRoles_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUsuarioRoles.PageIndex = e.NewPageIndex;
            CargarAsignaciones();
        }

        private void CambiarModoEdicion()
        {
            btnAgregar.Text = "Editar";
        }

        private void CambiarModoAgregar()
        {
            btnAgregar.Text = "Asignar";
            IdRolSeleccionado = -1;
            ddlRol.SelectedValue = "";
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = "mensaje-error";
            lblMensaje.Visible = true;
            lblExito.Visible = false;
        }

        private void MostrarExito(string mensaje)
        {
            lblExito.Text = mensaje;
            lblExito.CssClass = "mensaje-exito";
            lblExito.Visible = true;
            lblMensaje.Visible = false;
        }

        private void OcultarMensajes()
        {
            lblMensaje.Visible = false;
            lblExito.Visible = false;
        }
    }
}
