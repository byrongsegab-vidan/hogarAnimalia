using System;
using System.Linq;
using System.Web.UI.WebControls;
using hogarAnimalia.Negocio;
using MenuNegocio = hogarAnimalia.Negocio.Menu;

namespace hogarAnimalia.Presentacion.Mantenimiento
{
    public partial class MenuMantenimiento : System.Web.UI.Page
    {
        private MenuBO bo = new MenuBO();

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
                chkActivo.Checked = true;
                CargarMenuPadre();
                CargarMenus();
                OcultarMensajes();
                CambiarModoAgregar();
            }
        }

        private void CargarMenuPadre()
        {
            var menus = bo.ListarTodosLosMenus();

            ddlMenuPadre.Items.Clear();
            ddlMenuPadre.Items.Add(new ListItem("-- Sin padre --", ""));

            foreach (var menu in menus)
            {
                ddlMenuPadre.Items.Add(new ListItem(menu.Nombre, menu.IdMenu.ToString()));
            }
        }

        private void CargarMenus()
        {
            var menus = bo.ListarTodosLosMenus();
            var lookup = menus.ToDictionary(m => m.IdMenu, m => m.Nombre);

            var data = menus.Select(m => new
            {
                m.IdMenu,
                m.Nombre,
                m.Url,
                m.Orden,
                m.Activo,
                MenuPadre = m.IdMenuPadre.HasValue && lookup.ContainsKey(m.IdMenuPadre.Value)
                    ? lookup[m.IdMenuPadre.Value]
                    : ""
            }).ToList();

            gvMenus.DataSource = data;
            gvMenus.DataBind();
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

                string nombre = txtNombre.Text.Trim();
                string url = txtUrl.Text.Trim();
                string icono = txtIcono.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                int orden = 0;
                if (!string.IsNullOrWhiteSpace(txtOrden.Text))
                {
                    int.TryParse(txtOrden.Text, out orden);
                }

                int? idMenuPadre = string.IsNullOrWhiteSpace(ddlMenuPadre.SelectedValue)
                    ? (int?)null
                    : int.Parse(ddlMenuPadre.SelectedValue);

                if (IdMenuSeleccionado > 0)
                {
                    var menu = new MenuNegocio
                    {
                        IdMenu = IdMenuSeleccionado,
                        Nombre = nombre,
                        Url = url,
                        Icono = icono,
                        Orden = orden,
                        Activo = chkActivo.Checked,
                        Descripcion = descripcion,
                        IdMenuPadre = idMenuPadre
                    };

                    bo.ActualizarMenu(menu);
                    MostrarExito("Menú actualizado exitosamente.");
                }
                else
                {
                    bo.CrearMenu(nombre, url, icono, orden, descripcion, idMenuPadre, chkActivo.Checked);
                    MostrarExito("Menú agregado exitosamente.");
                }

                CambiarModoAgregar();
                CargarMenuPadre();
                CargarMenus();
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

                if (IdMenuSeleccionado <= 0)
                {
                    MostrarError("Debe seleccionar un menú para eliminar.");
                    return;
                }

                bo.EliminarMenu(IdMenuSeleccionado);

                MostrarExito("Menú eliminado exitosamente.");
                CambiarModoAgregar();
                CargarMenuPadre();
                CargarMenus();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void gvMenus_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                IdMenuSeleccionado = Convert.ToInt32(gvMenus.DataKeys[indice].Value);

                CargarDatosMenu(IdMenuSeleccionado);
                CambiarModoEdicion();
            }
        }

        protected void gvMenus_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMenus.PageIndex = e.NewPageIndex;
            CargarMenus();
        }

        private void CargarDatosMenu(int idMenu)
        {
            var menu = bo.BuscarMenuPorId(idMenu);
            if (menu == null)
            {
                MostrarError("El menú no existe.");
                return;
            }

            txtNombre.Text = menu.Nombre;
            txtUrl.Text = menu.Url;
            txtIcono.Text = menu.Icono;
            txtOrden.Text = menu.Orden.ToString();
            txtDescripcion.Text = menu.Descripcion;
            chkActivo.Checked = menu.Activo;

            CargarMenuPadre();
            if (menu.IdMenuPadre.HasValue)
            {
                ddlMenuPadre.SelectedValue = menu.IdMenuPadre.Value.ToString();
            }
            else
            {
                ddlMenuPadre.SelectedValue = "";
            }
        }

        private void CambiarModoEdicion()
        {
            btnAgregar.Text = "Editar";
        }

        private void CambiarModoAgregar()
        {
            btnAgregar.Text = "Agregar";
            IdMenuSeleccionado = -1;
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtUrl.Text = "";
            txtIcono.Text = "";
            txtOrden.Text = "";
            txtDescripcion.Text = "";
            chkActivo.Checked = true;
            ddlMenuPadre.SelectedValue = "";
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
