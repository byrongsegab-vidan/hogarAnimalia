using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace hogarAnimalia.Presentacion.Controles
{
    /// <summary>
    /// UserControl reutilizable para formularios CRUD con diseño uniforme
    /// Cumple con Requisito 8: Diseño uniforme con dos botones (Agregar/Eliminar)
    /// y botón Seleccionar que cambia a modo Editar
    /// </summary>
    public partial class FormularioCRUD : UserControl
    {
        // Propiedades públicas para configurar el CRUD
        public string Titulo { get; set; } = "Gestión";
        public int RegistroSeleccionado { get; private set; } = -1;
        public bool ModoEdicion { get; private set; } = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Configurar título
                lblTitulo.Text = Titulo;
                
                // Ocultar botón Editar inicialmente
                btnEditar.CssClass += " hidden";
                
                // Cargar datos
                CargarDatos();
            }
        }

        /// <summary>
        /// Evento del botón Agregar
        /// </summary>
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos antes de agregar
                if (ValidarFormulario())
                {
                    // Llamar al método virtual para agregar
                    AgregarRegistro();
                    
                    // Mostrar mensaje de éxito
                    MostrarMensajeExito("Registro agregado exitosamente.");
                    
                    // Limpiar formulario
                    LimpiarFormulario();
                    
                    // Recargar datos
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                MostrarMensajeError($"Error al agregar: {ex.Message}");
            }
        }

        /// <summary>
        /// Evento del botón Editar
        /// </summary>
        protected void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (RegistroSeleccionado <= 0)
                {
                    MostrarMensajeError("Debe seleccionar un registro para editar.");
                    return;
                }

                // Validar campos antes de editar
                if (ValidarFormulario())
                {
                    // Llamar al método virtual para editar
                    EditarRegistro(RegistroSeleccionado);
                    
                    // Mostrar mensaje de éxito
                    MostrarMensajeExito("Registro actualizado exitosamente.");
                    
                    // Cambiar a modo Agregar
                    CambiarModoAgregar();
                    
                    // Limpiar formulario
                    LimpiarFormulario();
                    
                    // Recargar datos
                    CargarDatos();
                    
                    // Resetear selección
                    RegistroSeleccionado = -1;
                }
            }
            catch (Exception ex)
            {
                MostrarMensajeError($"Error al editar: {ex.Message}");
            }
        }

        /// <summary>
        /// Evento del botón Eliminar
        /// </summary>
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (RegistroSeleccionado <= 0)
                {
                    MostrarMensajeError("Debe seleccionar un registro para eliminar.");
                    return;
                }

                // Confirmar eliminación (se puede mejorar con JavaScript confirm)
                // Por ahora, eliminar directamente
                EliminarRegistro(RegistroSeleccionado);
                
                // Mostrar mensaje de éxito
                MostrarMensajeExito("Registro eliminado exitosamente.");
                
                // Cambiar a modo Agregar
                CambiarModoAgregar();
                
                // Limpiar formulario
                LimpiarFormulario();
                
                // Recargar datos
                CargarDatos();
                
                // Resetear selección
                RegistroSeleccionado = -1;
            }
            catch (Exception ex)
            {
                MostrarMensajeError($"Error al eliminar: {ex.Message}");
            }
        }

        /// <summary>
        /// Evento cuando se hace clic en el botón Seleccionar del GridView
        /// </summary>
        protected void gvDatos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                GridViewRow fila = gvDatos.Rows[indice];
                
                // Obtener el ID del registro (ajustar según la columna que contenga el ID)
                int idRegistro = Convert.ToInt32(gvDatos.DataKeys[indice].Value);
                RegistroSeleccionado = idRegistro;
                
                // Cargar datos del registro en el formulario
                CargarDatosRegistro(idRegistro);
                
                // Cambiar a modo Edición
                CambiarModoEdicion();
                
                // Ejecutar JavaScript para cambiar botones
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CambiarModoEditar", "cambiarModoEditar();", true);
            }
        }

        /// <summary>
        /// Evento de paginación del GridView
        /// </summary>
        protected void gvDatos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDatos.PageIndex = e.NewPageIndex;
            CargarDatos();
        }

        #region Métodos Virtuales (para sobrescribir en clases derivadas o configurar desde páginas)

        /// <summary>
        /// Método virtual para cargar datos en el GridView
        /// Debe ser implementado o configurado desde la página que usa el UserControl
        /// </summary>
        protected virtual void CargarDatos()
        {
            // Este método debe ser sobrescrito o configurado desde la página
            // Por ejemplo, mediante eventos o configuración de propiedades
        }

        /// <summary>
        /// Método virtual para agregar un nuevo registro
        /// Debe ser implementado o configurado desde la página que usa el UserControl
        /// </summary>
        protected virtual void AgregarRegistro()
        {
            throw new NotImplementedException("Debe implementar el método AgregarRegistro en la página que usa este UserControl.");
        }

        /// <summary>
        /// Método virtual para editar un registro existente
        /// </summary>
        protected virtual void EditarRegistro(int idRegistro)
        {
            throw new NotImplementedException("Debe implementar el método EditarRegistro en la página que usa este UserControl.");
        }

        /// <summary>
        /// Método virtual para eliminar un registro
        /// </summary>
        protected virtual void EliminarRegistro(int idRegistro)
        {
            throw new NotImplementedException("Debe implementar el método EliminarRegistro en la página que usa este UserControl.");
        }

        /// <summary>
        /// Método virtual para cargar datos de un registro en el formulario
        /// </summary>
        protected virtual void CargarDatosRegistro(int idRegistro)
        {
            // Este método debe ser sobrescrito para cargar los datos del registro seleccionado
        }

        /// <summary>
        /// Método virtual para validar el formulario
        /// </summary>
        protected virtual bool ValidarFormulario()
        {
            // Validación básica por defecto (siempre válido)
            // Debe ser sobrescrito para validaciones específicas
            return true;
        }

        #endregion

        #region Métodos Helper

        /// <summary>
        /// Cambia a modo Edición
        /// </summary>
        private void CambiarModoEdicion()
        {
            ModoEdicion = true;
        }

        /// <summary>
        /// Cambia a modo Agregar
        /// </summary>
        private void CambiarModoAgregar()
        {
            ModoEdicion = false;
            RegistroSeleccionado = -1;
        }

        /// <summary>
        /// Limpia todos los campos del formulario
        /// </summary>
        private void LimpiarFormulario()
        {
            // Limpiar todos los controles dentro del PlaceHolder de campos
            foreach (Control control in phCampos.Controls)
            {
                LimpiarControl(control);
            }
        }

        /// <summary>
        /// Limpia un control recursivamente
        /// </summary>
        private void LimpiarControl(Control control)
        {
            if (control is TextBox)
            {
                ((TextBox)control).Text = string.Empty;
            }
            else if (control is DropDownList)
            {
                ((DropDownList)control).SelectedIndex = 0;
            }
            else if (control is CheckBox)
            {
                ((CheckBox)control).Checked = false;
            }
            else if (control is RadioButtonList)
            {
                ((RadioButtonList)control).SelectedIndex = -1;
            }
            else if (control.HasControls())
            {
                foreach (Control child in control.Controls)
                {
                    LimpiarControl(child);
                }
            }
        }

        /// <summary>
        /// Muestra un mensaje de error
        /// </summary>
        public void MostrarMensajeError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = "mensaje-error";
            lblMensaje.Visible = true;
            lblExito.Visible = false;
        }

        /// <summary>
        /// Muestra un mensaje de éxito
        /// </summary>
        public void MostrarMensajeExito(string mensaje)
        {
            lblExito.Text = mensaje;
            lblExito.CssClass = "mensaje-exito";
            lblExito.Visible = true;
            lblMensaje.Visible = false;
        }

        #endregion

        #region Propiedades Públicas para Acceso desde Páginas

        /// <summary>
        /// Obtiene o establece el PlaceHolder donde se agregan los campos del formulario
        /// </summary>
        public PlaceHolder CamposPlaceHolder
        {
            get { return phCampos; }
        }

        /// <summary>
        /// Obtiene el GridView para configurar columnas y datos
        /// </summary>
        public GridView GridViewDatos
        {
            get { return gvDatos; }
        }

        /// <summary>
        /// Obtiene el botón Agregar para personalización
        /// </summary>
        public Button BotonAgregar
        {
            get { return btnAgregar; }
        }

        /// <summary>
        /// Obtiene el botón Editar para personalización
        /// </summary>
        public Button BotonEditar
        {
            get { return btnEditar; }
        }

        /// <summary>
        /// Obtiene el botón Eliminar para personalización
        /// </summary>
        public Button BotonEliminar
        {
            get { return btnEliminar; }
        }

        #endregion
    }
}
