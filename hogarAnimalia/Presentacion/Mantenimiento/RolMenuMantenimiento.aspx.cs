using System;
using System.Linq;
using System.Web.UI.WebControls;
using hogarAnimalia.Negocio;

namespace hogarAnimalia.Presentacion.Mantenimiento
{
    public partial class RolMenuMantenimiento : System.Web.UI.Page
    {
        private RolBO rolBO = new RolBO();
        private MenuBO menuBO = new MenuBO();

        private int IdMenuSeleccionado
        {
            get => ViewState["IdMenuSeleccionado"] != null ? (int)ViewState["IdMenuSeleccionado"] : -1;
            set => ViewState["IdMenuSeleccionado"] = value;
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
                CargarRoles();
                CargarMenus();
                CargarAsignaciones();
                OcultarMensajes();
                CambiarModoAgregar();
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

        private void CargarMenus()
        {
            var menus = menuBO.ListarTodosLosMenus();
            ddlMenu.Items.Clear();
            ddlMenu.Items.Add(new ListItem("-- Seleccione --", ""));
            foreach (var menu in menus)
            {
                ddlMenu.Items.Add(new ListItem(menu.Nombre, menu.IdMenu.ToString()));
            }
        }

        private void CargarAsignaciones()
        {
            if (string.IsNullOrWhiteSpace(ddlRol.SelectedValue))
            {
                gvRolMenus.DataSource = null;
                gvRolMenus.DataBind();
                return;
            }

            int idRol = int.Parse(ddlRol.SelectedValue);
            var menus = menuBO.ObtenerMenusPorRol(idRol);

            gvRolMenus.DataSource = menus;
            gvRolMenus.DataBind();
        }

        protected void ddlRol_SelectedIndexChanged(object sender, EventArgs e)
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

                int idRol = int.Parse(ddlRol.SelectedValue);
                int idMenu = int.Parse(ddlMenu.SelectedValue);

                if (IdMenuSeleccionado > 0)
                {
                    if (IdMenuSeleccionado == idMenu)
                    {
                        MostrarError("No hay cambios en la asignación.");
                        return;
                    }

                    menuBO.QuitarMenuDeRol(idRol, IdMenuSeleccionado);
                    menuBO.AsignarMenuARol(idRol, idMenu);
                    MostrarExito("Asignación actualizada exitosamente.");
                }
                else
                {
                    menuBO.AsignarMenuARol(idRol, idMenu);
                    MostrarExito("Menú asignado exitosamente.");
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

                if (IdMenuSeleccionado <= 0 || string.IsNullOrWhiteSpace(ddlRol.SelectedValue))
                {
                    MostrarError("Debe seleccionar una asignación para eliminar.");
                    return;
                }

                int idRol = int.Parse(ddlRol.SelectedValue);
                menuBO.QuitarMenuDeRol(idRol, IdMenuSeleccionado);

                MostrarExito("Asignación eliminada exitosamente.");
                CambiarModoAgregar();
                CargarAsignaciones();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void gvRolMenus_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                IdMenuSeleccionado = Convert.ToInt32(gvRolMenus.DataKeys[indice].Value);
                ddlMenu.SelectedValue = IdMenuSeleccionado.ToString();
                CambiarModoEdicion();
            }
        }

        protected void gvRolMenus_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvRolMenus.PageIndex = e.NewPageIndex;
            CargarAsignaciones();
        }

        private void CambiarModoEdicion()
        {
            btnAgregar.Text = "Editar";
        }

        private void CambiarModoAgregar()
        {
            btnAgregar.Text = "Asignar";
            IdMenuSeleccionado = -1;
            ddlMenu.SelectedValue = "";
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
