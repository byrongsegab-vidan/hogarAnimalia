using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using hogarAnimalia.Negocio;

namespace hogarAnimalia.Presentacion.Mantenimiento
{
    public partial class RolMantenimiento : System.Web.UI.Page
    {
        private RolBO bo = new RolBO();

        private int IdRolSeleccionado
        {
            get => ViewState["IdRolSeleccionado"] != null ? (int)ViewState["IdRolSeleccionado"] : -1;
            set => ViewState["IdRolSeleccionado"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar autenticación
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/Presentacion/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarRoles();
                OcultarMensajes();
                CambiarModoAgregar();
            }
        }

        /// <summary>
        /// Carga los roles en el GridView
        /// </summary>
        private void CargarRoles()
        {
            try
            {
                var roles = bo.ListarTodos();
                gvRoles.DataSource = roles;
                gvRoles.DataBind();
            }
            catch (Exception ex)
            {
                MostrarError($"Error al cargar roles: {ex.Message}");
            }
        }

        /// <summary>
        /// Evento del botón Agregar
        /// </summary>
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                OcultarMensajes();

                // Validar
                if (!Page.IsValid)
                {
                    return;
                }

                string nombre = txtNombre.Text.Trim();

                if (IdRolSeleccionado > 0)
                {
                    // Actualizar rol
                    var rol = new Rol
                    {
                        IdRol = IdRolSeleccionado,
                        Nombre = nombre
                    };
                    bo.ActualizarRol(rol);
                    MostrarExito("Rol actualizado exitosamente.");
                }
                else
                {
                    // Crear rol
                    bo.CrearRol(nombre);
                    MostrarExito("Rol agregado exitosamente.");
                }

                CambiarModoAgregar();
                CargarRoles();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        /// <summary>
        /// Evento del botón Eliminar
        /// </summary>
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                OcultarMensajes();

                if (IdRolSeleccionado <= 0)
                {
                    MostrarError("Debe seleccionar un rol para eliminar.");
                    return;
                }

                // Confirmar eliminación
                string confirmScript = $"return confirm('¿Está seguro de eliminar este rol?');";
                if (!ClientScript.IsStartupScriptRegistered("ConfirmEliminar"))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "ConfirmEliminar", confirmScript, true);
                }

                // Eliminar rol
                bo.EliminarRol(IdRolSeleccionado);

                MostrarExito("Rol eliminado exitosamente.");
                CambiarModoAgregar();
                CargarRoles();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        /// <summary>
        /// Evento cuando se hace clic en Seleccionar
        /// </summary>
        protected void gvRoles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                IdRolSeleccionado = Convert.ToInt32(gvRoles.DataKeys[indice].Value);

                // Cargar datos del rol seleccionado
                CargarDatosRol(IdRolSeleccionado);

                // Cambiar a modo Edición
                CambiarModoEdicion();
            }
        }

        /// <summary>
        /// Carga los datos de un rol en el formulario
        /// </summary>
        private void CargarDatosRol(int idRol)
        {
            try
            {
                var rol = bo.BuscarPorId(idRol);
                if (rol != null)
                {
                    txtNombre.Text = rol.Nombre;
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error al cargar datos del rol: {ex.Message}");
            }
        }

        /// <summary>
        /// Evento de paginación
        /// </summary>
        protected void gvRoles_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvRoles.PageIndex = e.NewPageIndex;
            CargarRoles();
        }

        /// <summary>
        /// Cambia a modo Edición
        /// </summary>
        private void CambiarModoEdicion()
        {
            btnAgregar.Text = "Editar";
            ClientScript.RegisterStartupScript(this.GetType(), "CambiarModoEditar", "cambiarModoEditar();", true);
        }

        /// <summary>
        /// Cambia a modo Agregar
        /// </summary>
        private void CambiarModoAgregar()
        {
            btnAgregar.Text = "Agregar";
            IdRolSeleccionado = -1;
            LimpiarFormulario();
            ClientScript.RegisterStartupScript(this.GetType(), "CambiarModoAgregar", "cambiarModoAgregar();", true);
        }

        /// <summary>
        /// Limpia el formulario
        /// </summary>
        private void LimpiarFormulario()
        {
            txtNombre.Text = string.Empty;
        }

        /// <summary>
        /// Muestra mensaje de error
        /// </summary>
        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = "mensaje-error";
            lblMensaje.Visible = true;
            lblExito.Visible = false;
        }

        /// <summary>
        /// Muestra mensaje de éxito
        /// </summary>
        private void MostrarExito(string mensaje)
        {
            lblExito.Text = mensaje;
            lblExito.CssClass = "mensaje-exito";
            lblExito.Visible = true;
            lblMensaje.Visible = false;
        }

        /// <summary>
        /// Oculta todos los mensajes
        /// </summary>
        private void OcultarMensajes()
        {
            lblMensaje.Visible = false;
            lblExito.Visible = false;
        }
    }
}
