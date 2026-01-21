using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using hogarAnimalia.Negocio;
using hogarAnimalia.Presentacion.Controles;
using UsuarioNegocio = hogarAnimalia.Negocio.Usuario;
using MenuNegocio = hogarAnimalia.Negocio.Menu;

namespace hogarAnimalia.Presentacion
{
    public partial class Administrador : System.Web.UI.Page
    {
        private UsuarioBO usuarioBO = new UsuarioBO();
        private MenuBO menuBO = new MenuBO();
        private RolBO rolBO;
        private EstadoMascotaBO estadoMascotaBO;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar que exista sesión de usuario
            if (Session["Usuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Inicializar BOs aquí para evitar errores de compilación en tiempo de ejecución
            if (rolBO == null) rolBO = new RolBO();
            if (estadoMascotaBO == null) estadoMascotaBO = new EstadoMascotaBO();

            if (!IsPostBack)
            {
                CargarFotoPerfil();
                ConfigurarCRUDUsuario();
                ConfigurarCRUDRol();
                ConfigurarCRUDEstadoMascota();
                ConfigurarCRUDMenu();
            }
        }

        /// <summary>
        /// Carga la foto de perfil del usuario logueado
        /// </summary>
        private void CargarFotoPerfil()
        {
            try
            {
                UsuarioNegocio user = (UsuarioNegocio)Session["Usuario"];
                
                if (user != null && !string.IsNullOrEmpty(user.fotoPerfil))
                {
                    imgFotoPerfil.ImageUrl = user.fotoPerfil;
                }
                else
                {
                    imgFotoPerfil.ImageUrl = "~/Imagenes/img/logo.png";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar foto de perfil: {ex.Message}");
                imgFotoPerfil.ImageUrl = "~/Imagenes/img/logo.png";
            }
        }

        #region Configuración CRUD Usuario

        private void ConfigurarCRUDUsuario()
        {
            // Configurar GridView
            var gv = crudUsuario.GridViewDatos;
            gv.DataKeyNames = new string[] { "idUsuario" };
            gv.Columns.Clear();

            // Columnas del GridView
            gv.Columns.Add(new BoundField { DataField = "idUsuario", HeaderText = "ID", Visible = false });
            gv.Columns.Add(new BoundField { DataField = "nombre", HeaderText = "Nombre" });
            gv.Columns.Add(new BoundField { DataField = "apellido", HeaderText = "Apellido" });
            gv.Columns.Add(new BoundField { DataField = "correo", HeaderText = "Correo" });
            gv.Columns.Add(new BoundField 
            { 
                DataField = "activo", 
                HeaderText = "Activo",
                DataFormatString = "{0}",
                ItemStyle-HorizontalAlign = HorizontalAlign.Center
            });
            
            // Botón Seleccionar
            var btnSeleccionar = new ButtonField
            {
                ButtonType = ButtonType.Button,
                Text = "Seleccionar",
                CommandName = "Seleccionar",
                ControlStyle-CssClass = "btn-seleccionar"
            };
            gv.Columns.Add(btnSeleccionar);

            // Configurar eventos del GridView
            gv.RowCommand += GvUsuario_RowCommand;
            gv.PageIndexChanging += GvUsuario_PageIndexChanging;

            // Configurar formulario
            ConfigurarFormularioUsuario();

            // Cargar datos
            CargarDatosUsuario();
        }

        private void ConfigurarFormularioUsuario()
        {
            var ph = crudUsuario.CamposPlaceHolder;
            ph.Controls.Clear();

            // Crear campos del formulario
            var divRow1 = new Panel { CssClass = "form-row" };
            
            // Nombre
            var divNombre = new Panel { CssClass = "form-group" };
            divNombre.Controls.Add(new Label { Text = "Nombre:", CssClass = "form-group label" });
            var txtNombre = new TextBox { ID = "txtNombreUsuario", CssClass = "form-control" };
            divNombre.Controls.Add(txtNombre);
            divRow1.Controls.Add(divNombre);

            // Apellido
            var divApellido = new Panel { CssClass = "form-group" };
            divApellido.Controls.Add(new Label { Text = "Apellido:", CssClass = "form-group label" });
            var txtApellido = new TextBox { ID = "txtApellidoUsuario", CssClass = "form-control" };
            divApellido.Controls.Add(txtApellido);
            divRow1.Controls.Add(divApellido);

            ph.Controls.Add(divRow1);

            var divRow2 = new Panel { CssClass = "form-row" };
            
            // Correo
            var divCorreo = new Panel { CssClass = "form-group" };
            divCorreo.Controls.Add(new Label { Text = "Correo:", CssClass = "form-group label" });
            var txtCorreo = new TextBox { ID = "txtCorreoUsuario", CssClass = "form-control", TextMode = TextBoxMode.Email };
            divCorreo.Controls.Add(txtCorreo);
            divRow2.Controls.Add(divCorreo);

            // Activo
            var divActivo = new Panel { CssClass = "form-group" };
            divActivo.Controls.Add(new Label { Text = "Activo:", CssClass = "form-group label" });
            var chkActivo = new CheckBox { ID = "chkActivoUsuario", CssClass = "form-check-input", Checked = true };
            chkActivo.Attributes.Add("style", "margin-top: 5px; width: 20px; height: 20px;");
            divActivo.Controls.Add(chkActivo);
            divRow2.Controls.Add(divActivo);

            ph.Controls.Add(divRow2);

            // Configurar eventos de botones
            crudUsuario.BotonAgregar.Click += BtnAgregarUsuario_Click;
            crudUsuario.BotonEditar.Click += BtnEditarUsuario_Click;
            crudUsuario.BotonEliminar.Click += BtnEliminarUsuario_Click;
        }

        private void CargarDatosUsuario()
        {
            try
            {
                var usuarios = usuarioBO.ListarTodos();
                crudUsuario.GridViewDatos.DataSource = usuarios;
                crudUsuario.GridViewDatos.DataBind();
            }
            catch (Exception ex)
            {
                crudUsuario.MostrarMensajeError($"Error al cargar usuarios: {ex.Message}");
            }
        }

        private void GvUsuario_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                var gv = crudUsuario.GridViewDatos;
                int idUsuario = Convert.ToInt32(gv.DataKeys[indice].Value);
                
                CargarDatosUsuarioEnFormulario(idUsuario);
                
                // Cambiar a modo edición
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CambiarModoEditarUsuario", "cambiarModoEditar();", true);
            }
        }

        private void GvUsuario_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            crudUsuario.GridViewDatos.PageIndex = e.NewPageIndex;
            CargarDatosUsuario();
        }

        private void CargarDatosUsuarioEnFormulario(int idUsuario)
        {
            try
            {
                var usuario = usuarioBO.BuscarPorId(idUsuario);
                if (usuario != null)
                {
                    var txtNombre = crudUsuario.CamposPlaceHolder.FindControl("txtNombreUsuario") as TextBox;
                    var txtApellido = crudUsuario.CamposPlaceHolder.FindControl("txtApellidoUsuario") as TextBox;
                    var txtCorreo = crudUsuario.CamposPlaceHolder.FindControl("txtCorreoUsuario") as TextBox;
                    var chkActivo = crudUsuario.CamposPlaceHolder.FindControl("chkActivoUsuario") as CheckBox;

                    if (txtNombre != null) txtNombre.Text = usuario.nombre;
                    if (txtApellido != null) txtApellido.Text = usuario.apellido;
                    if (txtCorreo != null) txtCorreo.Text = usuario.correo;
                    if (chkActivo != null) chkActivo.Checked = usuario.activo;

                    // Guardar ID en ViewState para edición
                    ViewState["IdUsuarioEdicion"] = idUsuario;
                }
            }
            catch (Exception ex)
            {
                crudUsuario.MostrarMensajeError($"Error al cargar usuario: {ex.Message}");
            }
        }

        private void BtnAgregarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                var txtNombre = crudUsuario.CamposPlaceHolder.FindControl("txtNombreUsuario") as TextBox;
                var txtApellido = crudUsuario.CamposPlaceHolder.FindControl("txtApellidoUsuario") as TextBox;
                var txtCorreo = crudUsuario.CamposPlaceHolder.FindControl("txtCorreoUsuario") as TextBox;
                var chkActivo = crudUsuario.CamposPlaceHolder.FindControl("chkActivoUsuario") as CheckBox;

                // Validaciones
                if (string.IsNullOrWhiteSpace(txtNombre?.Text) || string.IsNullOrWhiteSpace(txtApellido?.Text) || 
                    string.IsNullOrWhiteSpace(txtCorreo?.Text))
                {
                    crudUsuario.MostrarMensajeError("Todos los campos son obligatorios.");
                    return;
                }

                // Crear usuario (sin contraseña inicial, se puede agregar después)
                usuarioBO.CrearUsuario(
                    txtNombre.Text.Trim(),
                    txtApellido.Text.Trim(),
                    txtCorreo.Text.Trim(),
                    "Temp123!" + DateTime.Now.Ticks, // Contraseña temporal
                    chkActivo?.Checked ?? true
                );

                crudUsuario.MostrarMensajeExito("Usuario agregado exitosamente.");
                LimpiarFormularioUsuario();
                CargarDatosUsuario();
            }
            catch (Exception ex)
            {
                crudUsuario.MostrarMensajeError($"Error al agregar usuario: {ex.Message}");
            }
        }

        private void BtnEditarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                int? idUsuario = ViewState["IdUsuarioEdicion"] as int?;
                if (idUsuario == null || idUsuario <= 0)
                {
                    crudUsuario.MostrarMensajeError("Debe seleccionar un usuario para editar.");
                    return;
                }

                var txtNombre = crudUsuario.CamposPlaceHolder.FindControl("txtNombreUsuario") as TextBox;
                var txtApellido = crudUsuario.CamposPlaceHolder.FindControl("txtApellidoUsuario") as TextBox;
                var txtCorreo = crudUsuario.CamposPlaceHolder.FindControl("txtCorreoUsuario") as TextBox;
                var chkActivo = crudUsuario.CamposPlaceHolder.FindControl("chkActivoUsuario") as CheckBox;

                if (string.IsNullOrWhiteSpace(txtNombre?.Text) || string.IsNullOrWhiteSpace(txtApellido?.Text) || 
                    string.IsNullOrWhiteSpace(txtCorreo?.Text))
                {
                    crudUsuario.MostrarMensajeError("Todos los campos son obligatorios.");
                    return;
                }

                var usuario = usuarioBO.BuscarPorId(idUsuario.Value);
                if (usuario == null)
                {
                    crudUsuario.MostrarMensajeError("El usuario no existe.");
                    return;
                }

                usuario.nombre = txtNombre.Text.Trim();
                usuario.apellido = txtApellido.Text.Trim();
                usuario.correo = txtCorreo.Text.Trim();
                usuario.activo = chkActivo?.Checked ?? true;

                usuarioBO.ActualizarUsuario(usuario, false);

                crudUsuario.MostrarMensajeExito("Usuario actualizado exitosamente.");
                LimpiarFormularioUsuario();
                ViewState["IdUsuarioEdicion"] = null;
                CargarDatosUsuario();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CambiarModoAgregarUsuario", "cambiarModoAgregar();", true);
            }
            catch (Exception ex)
            {
                crudUsuario.MostrarMensajeError($"Error al editar usuario: {ex.Message}");
            }
        }

        private void BtnEliminarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                int? idUsuario = ViewState["IdUsuarioEdicion"] as int?;
                if (idUsuario == null || idUsuario <= 0)
                {
                    crudUsuario.MostrarMensajeError("Debe seleccionar un usuario para eliminar.");
                    return;
                }

                usuarioBO.EliminarUsuario(idUsuario.Value);

                crudUsuario.MostrarMensajeExito("Usuario eliminado exitosamente.");
                LimpiarFormularioUsuario();
                ViewState["IdUsuarioEdicion"] = null;
                CargarDatosUsuario();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CambiarModoAgregarUsuario", "cambiarModoAgregar();", true);
            }
            catch (Exception ex)
            {
                crudUsuario.MostrarMensajeError($"Error al eliminar usuario: {ex.Message}");
            }
        }

        private void LimpiarFormularioUsuario()
        {
            var txtNombre = crudUsuario.CamposPlaceHolder.FindControl("txtNombreUsuario") as TextBox;
            var txtApellido = crudUsuario.CamposPlaceHolder.FindControl("txtApellidoUsuario") as TextBox;
            var txtCorreo = crudUsuario.CamposPlaceHolder.FindControl("txtCorreoUsuario") as TextBox;
            var chkActivo = crudUsuario.CamposPlaceHolder.FindControl("chkActivoUsuario") as CheckBox;

            if (txtNombre != null) txtNombre.Text = "";
            if (txtApellido != null) txtApellido.Text = "";
            if (txtCorreo != null) txtCorreo.Text = "";
            if (chkActivo != null) chkActivo.Checked = true;
        }

        #endregion

        #region Configuración CRUD Menu

        private void ConfigurarCRUDMenu()
        {
            // Configurar GridView
            var gv = crudMenu.GridViewDatos;
            gv.DataKeyNames = new string[] { "IdMenu" };
            gv.Columns.Clear();

            // Columnas del GridView
            gv.Columns.Add(new BoundField { DataField = "IdMenu", HeaderText = "ID", Visible = false });
            gv.Columns.Add(new BoundField { DataField = "Nombre", HeaderText = "Nombre" });
            gv.Columns.Add(new BoundField { DataField = "Url", HeaderText = "URL" });
            gv.Columns.Add(new BoundField { DataField = "Icono", HeaderText = "Icono" });
            gv.Columns.Add(new BoundField { DataField = "Orden", HeaderText = "Orden" });
            
            // Botón Seleccionar
            var btnSeleccionar = new ButtonField
            {
                ButtonType = ButtonType.Button,
                Text = "Seleccionar",
                CommandName = "Seleccionar",
                ControlStyle-CssClass = "btn-seleccionar"
            };
            gv.Columns.Add(btnSeleccionar);

            // Configurar eventos
            gv.RowCommand += GvMenu_RowCommand;
            gv.PageIndexChanging += GvMenu_PageIndexChanging;

            // Configurar formulario
            ConfigurarFormularioMenu();

            // Cargar datos
            CargarDatosMenu();
        }

        private void ConfigurarFormularioMenu()
        {
            var ph = crudMenu.CamposPlaceHolder;
            ph.Controls.Clear();

            // Nombre
            var divNombre = new Panel { CssClass = "form-group" };
            divNombre.Controls.Add(new Label { Text = "Nombre:", CssClass = "form-group label" });
            var txtNombre = new TextBox { ID = "txtNombreMenu", CssClass = "form-control" };
            divNombre.Controls.Add(txtNombre);
            ph.Controls.Add(divNombre);

            // URL
            var divUrl = new Panel { CssClass = "form-group" };
            divUrl.Controls.Add(new Label { Text = "URL:", CssClass = "form-group label" });
            var txtUrl = new TextBox { ID = "txtUrlMenu", CssClass = "form-control" };
            divUrl.Controls.Add(txtUrl);
            ph.Controls.Add(divUrl);

            // Icono y Orden en la misma fila
            var divRow = new Panel { CssClass = "form-row" };
            
            var divIcono = new Panel { CssClass = "form-group" };
            divIcono.Controls.Add(new Label { Text = "Icono:", CssClass = "form-group label" });
            var txtIcono = new TextBox { ID = "txtIconoMenu", CssClass = "form-control", placeholder = "bi bi-house" };
            divIcono.Controls.Add(txtIcono);
            divRow.Controls.Add(divIcono);

            var divOrden = new Panel { CssClass = "form-group" };
            divOrden.Controls.Add(new Label { Text = "Orden:", CssClass = "form-group label" });
            var txtOrden = new TextBox { ID = "txtOrdenMenu", CssClass = "form-control", TextMode = TextBoxMode.Number, Text = "0" };
            divOrden.Controls.Add(txtOrden);
            divRow.Controls.Add(divOrden);

            ph.Controls.Add(divRow);

            // Configurar eventos de botones
            crudMenu.BotonAgregar.Click += BtnAgregarMenu_Click;
            crudMenu.BotonEditar.Click += BtnEditarMenu_Click;
            crudMenu.BotonEliminar.Click += BtnEliminarMenu_Click;
        }

        private void CargarDatosMenu()
        {
            try
            {
                var menus = menuBO.ListarTodosLosMenus();
                crudMenu.GridViewDatos.DataSource = menus;
                crudMenu.GridViewDatos.DataBind();
            }
            catch (Exception ex)
            {
                crudMenu.MostrarMensajeError($"Error al cargar menús: {ex.Message}");
            }
        }

        private void GvMenu_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                var gv = crudMenu.GridViewDatos;
                int idMenu = Convert.ToInt32(gv.DataKeys[indice].Value);
                
                CargarDatosMenuEnFormulario(idMenu);
                
                ClientScript.RegisterStartupScript(this.GetType(), "CambiarModoEditarMenu", "cambiarModoEditar();", true);
            }
        }

        private void GvMenu_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            crudMenu.GridViewDatos.PageIndex = e.NewPageIndex;
            CargarDatosMenu();
        }

        private void CargarDatosMenuEnFormulario(int idMenu)
        {
            try
            {
                var menu = menuBO.BuscarMenuPorId(idMenu);
                if (menu != null)
                {
                    var txtNombre = crudMenu.CamposPlaceHolder.FindControl("txtNombreMenu") as TextBox;
                    var txtUrl = crudMenu.CamposPlaceHolder.FindControl("txtUrlMenu") as TextBox;
                    var txtIcono = crudMenu.CamposPlaceHolder.FindControl("txtIconoMenu") as TextBox;
                    var txtOrden = crudMenu.CamposPlaceHolder.FindControl("txtOrdenMenu") as TextBox;

                    if (txtNombre != null) txtNombre.Text = menu.Nombre;
                    if (txtUrl != null) txtUrl.Text = menu.Url;
                    if (txtIcono != null) txtIcono.Text = menu.Icono ?? "";
                    if (txtOrden != null) txtOrden.Text = menu.Orden.ToString();

                    ViewState["IdMenuEdicion"] = idMenu;
                }
            }
            catch (Exception ex)
            {
                crudMenu.MostrarMensajeError($"Error al cargar menú: {ex.Message}");
            }
        }

        private void BtnAgregarMenu_Click(object sender, EventArgs e)
        {
            try
            {
                var txtNombre = crudMenu.CamposPlaceHolder.FindControl("txtNombreMenu") as TextBox;
                var txtUrl = crudMenu.CamposPlaceHolder.FindControl("txtUrlMenu") as TextBox;
                var txtIcono = crudMenu.CamposPlaceHolder.FindControl("txtIconoMenu") as TextBox;
                var txtOrden = crudMenu.CamposPlaceHolder.FindControl("txtOrdenMenu") as TextBox;

                if (string.IsNullOrWhiteSpace(txtNombre?.Text) || string.IsNullOrWhiteSpace(txtUrl?.Text))
                {
                    crudMenu.MostrarMensajeError("Nombre y URL son obligatorios.");
                    return;
                }

                int orden = 0;
                int.TryParse(txtOrden?.Text, out orden);

                menuBO.CrearMenu(
                    txtNombre.Text.Trim(),
                    txtUrl.Text.Trim(),
                    txtIcono?.Text?.Trim() ?? "",
                    orden,
                    "",
                    null
                );

                crudMenu.MostrarMensajeExito("Menú agregado exitosamente.");
                LimpiarFormularioMenu();
                CargarDatosMenu();
            }
            catch (Exception ex)
            {
                crudMenu.MostrarMensajeError($"Error al agregar menú: {ex.Message}");
            }
        }

        private void BtnEditarMenu_Click(object sender, EventArgs e)
        {
            try
            {
                int? idMenu = ViewState["IdMenuEdicion"] as int?;
                if (idMenu == null || idMenu <= 0)
                {
                    crudMenu.MostrarMensajeError("Debe seleccionar un menú para editar.");
                    return;
                }

                var txtNombre = crudMenu.CamposPlaceHolder.FindControl("txtNombreMenu") as TextBox;
                var txtUrl = crudMenu.CamposPlaceHolder.FindControl("txtUrlMenu") as TextBox;
                var txtIcono = crudMenu.CamposPlaceHolder.FindControl("txtIconoMenu") as TextBox;
                var txtOrden = crudMenu.CamposPlaceHolder.FindControl("txtOrdenMenu") as TextBox;

                if (string.IsNullOrWhiteSpace(txtNombre?.Text) || string.IsNullOrWhiteSpace(txtUrl?.Text))
                {
                    crudMenu.MostrarMensajeError("Nombre y URL son obligatorios.");
                    return;
                }

                var menu = menuBO.BuscarMenuPorId(idMenu.Value);
                if (menu == null)
                {
                    crudMenu.MostrarMensajeError("El menú no existe.");
                    return;
                }

                int orden = 0;
                int.TryParse(txtOrden?.Text, out orden);

                menu.Nombre = txtNombre.Text.Trim();
                menu.Url = txtUrl.Text.Trim();
                menu.Icono = txtIcono?.Text?.Trim() ?? "";
                menu.Orden = orden;

                menuBO.ActualizarMenu(menu);

                crudMenu.MostrarMensajeExito("Menú actualizado exitosamente.");
                LimpiarFormularioMenu();
                ViewState["IdMenuEdicion"] = null;
                CargarDatosMenu();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CambiarModoAgregarMenu", "cambiarModoAgregar();", true);
            }
            catch (Exception ex)
            {
                crudMenu.MostrarMensajeError($"Error al editar menú: {ex.Message}");
            }
        }

        private void BtnEliminarMenu_Click(object sender, EventArgs e)
        {
            try
            {
                int? idMenu = ViewState["IdMenuEdicion"] as int?;
                if (idMenu == null || idMenu <= 0)
                {
                    crudMenu.MostrarMensajeError("Debe seleccionar un menú para eliminar.");
                    return;
                }

                menuBO.EliminarMenu(idMenu.Value);

                crudMenu.MostrarMensajeExito("Menú eliminado exitosamente.");
                LimpiarFormularioMenu();
                ViewState["IdMenuEdicion"] = null;
                CargarDatosMenu();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CambiarModoAgregarMenu", "cambiarModoAgregar();", true);
            }
            catch (Exception ex)
            {
                crudMenu.MostrarMensajeError($"Error al eliminar menú: {ex.Message}");
            }
        }

        private void LimpiarFormularioMenu()
        {
            var txtNombre = crudMenu.CamposPlaceHolder.FindControl("txtNombreMenu") as TextBox;
            var txtUrl = crudMenu.CamposPlaceHolder.FindControl("txtUrlMenu") as TextBox;
            var txtIcono = crudMenu.CamposPlaceHolder.FindControl("txtIconoMenu") as TextBox;
            var txtOrden = crudMenu.CamposPlaceHolder.FindControl("txtOrdenMenu") as TextBox;

            if (txtNombre != null) txtNombre.Text = "";
            if (txtUrl != null) txtUrl.Text = "";
            if (txtIcono != null) txtIcono.Text = "";
            if (txtOrden != null) txtOrden.Text = "0";
        }

        #endregion

        #region Configuración CRUD Rol

        private void ConfigurarCRUDRol()
        {
            // Configurar GridView
            var gv = crudRol.GridViewDatos;
            gv.DataKeyNames = new string[] { "IdRol" };
            gv.Columns.Clear();

            // Columnas del GridView
            gv.Columns.Add(new BoundField { DataField = "IdRol", HeaderText = "ID", Visible = false });
            gv.Columns.Add(new BoundField { DataField = "Nombre", HeaderText = "Nombre" });
            
            // Botón Seleccionar
            var btnSeleccionar = new ButtonField
            {
                ButtonType = ButtonType.Button,
                Text = "Seleccionar",
                CommandName = "Seleccionar",
                ControlStyle-CssClass = "btn-seleccionar"
            };
            gv.Columns.Add(btnSeleccionar);

            // Configurar eventos
            gv.RowCommand += GvRol_RowCommand;
            gv.PageIndexChanging += GvRol_PageIndexChanging;

            // Configurar formulario
            ConfigurarFormularioRol();

            // Cargar datos
            CargarDatosRol();
        }

        private void ConfigurarFormularioRol()
        {
            var ph = crudRol.CamposPlaceHolder;
            ph.Controls.Clear();

            // Nombre
            var divNombre = new Panel { CssClass = "form-group" };
            divNombre.Controls.Add(new Label { Text = "Nombre:", CssClass = "form-group label" });
            var txtNombre = new TextBox { ID = "txtNombreRol", CssClass = "form-control" };
            divNombre.Controls.Add(txtNombre);
            ph.Controls.Add(divNombre);

            // Configurar eventos de botones
            crudRol.BotonAgregar.Click += BtnAgregarRol_Click;
            crudRol.BotonEditar.Click += BtnEditarRol_Click;
            crudRol.BotonEliminar.Click += BtnEliminarRol_Click;
        }

        private void CargarDatosRol()
        {
            try
            {
                var roles = rolBO.ListarTodos();
                crudRol.GridViewDatos.DataSource = roles;
                crudRol.GridViewDatos.DataBind();
            }
            catch (Exception ex)
            {
                crudRol.MostrarMensajeError($"Error al cargar roles: {ex.Message}");
            }
        }

        private void GvRol_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                var gv = crudRol.GridViewDatos;
                int idRol = Convert.ToInt32(gv.DataKeys[indice].Value);
                
                CargarDatosRolEnFormulario(idRol);
                
                ClientScript.RegisterStartupScript(this.GetType(), "CambiarModoEditarRol", "cambiarModoEditar();", true);
            }
        }

        private void GvRol_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            crudRol.GridViewDatos.PageIndex = e.NewPageIndex;
            CargarDatosRol();
        }

        private void CargarDatosRolEnFormulario(int idRol)
        {
            try
            {
                var rol = rolBO.BuscarPorId(idRol);
                if (rol != null)
                {
                    var txtNombre = crudRol.CamposPlaceHolder.FindControl("txtNombreRol") as TextBox;

                    if (txtNombre != null) txtNombre.Text = rol.Nombre;

                    ViewState["IdRolEdicion"] = idRol;
                }
            }
            catch (Exception ex)
            {
                crudRol.MostrarMensajeError($"Error al cargar rol: {ex.Message}");
            }
        }

        private void BtnAgregarRol_Click(object sender, EventArgs e)
        {
            try
            {
                var txtNombre = crudRol.CamposPlaceHolder.FindControl("txtNombreRol") as TextBox;
                var txtDescripcion = crudRol.CamposPlaceHolder.FindControl("txtDescripcionRol") as TextBox;
                var chkActivo = crudRol.CamposPlaceHolder.FindControl("chkActivoRol") as CheckBox;

                if (string.IsNullOrWhiteSpace(txtNombre?.Text))
                {
                    crudRol.MostrarMensajeError("El nombre es obligatorio.");
                    return;
                }

                rolBO.CrearRol(txtNombre.Text.Trim());

                crudRol.MostrarMensajeExito("Rol agregado exitosamente.");
                LimpiarFormularioRol();
                CargarDatosRol();
            }
            catch (Exception ex)
            {
                crudRol.MostrarMensajeError($"Error al agregar rol: {ex.Message}");
            }
        }

        private void BtnEditarRol_Click(object sender, EventArgs e)
        {
            try
            {
                int? idRol = ViewState["IdRolEdicion"] as int?;
                if (idRol == null || idRol <= 0)
                {
                    crudRol.MostrarMensajeError("Debe seleccionar un rol para editar.");
                    return;
                }

                var txtNombre = crudRol.CamposPlaceHolder.FindControl("txtNombreRol") as TextBox;

                if (string.IsNullOrWhiteSpace(txtNombre?.Text))
                {
                    crudRol.MostrarMensajeError("El nombre es obligatorio.");
                    return;
                }

                var rol = rolBO.BuscarPorId(idRol.Value);
                if (rol == null)
                {
                    crudRol.MostrarMensajeError("El rol no existe.");
                    return;
                }

                rol.Nombre = txtNombre.Text.Trim();

                rolBO.ActualizarRol(rol);

                crudRol.MostrarMensajeExito("Rol actualizado exitosamente.");
                LimpiarFormularioRol();
                ViewState["IdRolEdicion"] = null;
                CargarDatosRol();
                ClientScript.RegisterStartupScript(this.GetType(), "CambiarModoAgregarRol", "cambiarModoAgregar();", true);
            }
            catch (Exception ex)
            {
                crudRol.MostrarMensajeError($"Error al editar rol: {ex.Message}");
            }
        }

        private void BtnEliminarRol_Click(object sender, EventArgs e)
        {
            try
            {
                int? idRol = ViewState["IdRolEdicion"] as int?;
                if (idRol == null || idRol <= 0)
                {
                    crudRol.MostrarMensajeError("Debe seleccionar un rol para eliminar.");
                    return;
                }

                rolBO.EliminarRol(idRol.Value);

                crudRol.MostrarMensajeExito("Rol eliminado exitosamente.");
                LimpiarFormularioRol();
                ViewState["IdRolEdicion"] = null;
                CargarDatosRol();
                ClientScript.RegisterStartupScript(this.GetType(), "CambiarModoAgregarRol", "cambiarModoAgregar();", true);
            }
            catch (Exception ex)
            {
                crudRol.MostrarMensajeError($"Error al eliminar rol: {ex.Message}");
            }
        }

        private void LimpiarFormularioRol()
        {
            var txtNombre = crudRol.CamposPlaceHolder.FindControl("txtNombreRol") as TextBox;

            if (txtNombre != null) txtNombre.Text = "";
        }

        #endregion

        #region Configuración CRUD EstadoMascota

        private void ConfigurarCRUDEstadoMascota()
        {
            // Configurar GridView
            var gv = crudEstadoMascota.GridViewDatos;
            gv.DataKeyNames = new string[] { "IdEstado" };
            gv.Columns.Clear();

            // Columnas del GridView
            gv.Columns.Add(new BoundField { DataField = "IdEstado", HeaderText = "ID", Visible = false });
            gv.Columns.Add(new BoundField { DataField = "Nombre", HeaderText = "Nombre" });
            
            // Botón Seleccionar
            var btnSeleccionar = new ButtonField
            {
                ButtonType = ButtonType.Button,
                Text = "Seleccionar",
                CommandName = "Seleccionar",
                ControlStyle-CssClass = "btn-seleccionar"
            };
            gv.Columns.Add(btnSeleccionar);

            // Configurar eventos
            gv.RowCommand += GvEstadoMascota_RowCommand;
            gv.PageIndexChanging += GvEstadoMascota_PageIndexChanging;

            // Configurar formulario
            ConfigurarFormularioEstadoMascota();

            // Cargar datos
            CargarDatosEstadoMascota();
        }

        private void ConfigurarFormularioEstadoMascota()
        {
            var ph = crudEstadoMascota.CamposPlaceHolder;
            ph.Controls.Clear();

            // Nombre
            var divNombre = new Panel { CssClass = "form-group" };
            divNombre.Controls.Add(new Label { Text = "Nombre:", CssClass = "form-group label" });
            var txtNombre = new TextBox { ID = "txtNombreEstado", CssClass = "form-control" };
            divNombre.Controls.Add(txtNombre);
            ph.Controls.Add(divNombre);

            // Configurar eventos de botones
            crudEstadoMascota.BotonAgregar.Click += BtnAgregarEstadoMascota_Click;
            crudEstadoMascota.BotonEditar.Click += BtnEditarEstadoMascota_Click;
            crudEstadoMascota.BotonEliminar.Click += BtnEliminarEstadoMascota_Click;
        }

        private void CargarDatosEstadoMascota()
        {
            try
            {
                var estados = estadoMascotaBO.ListarTodos();
                crudEstadoMascota.GridViewDatos.DataSource = estados;
                crudEstadoMascota.GridViewDatos.DataBind();
            }
            catch (Exception ex)
            {
                crudEstadoMascota.MostrarMensajeError($"Error al cargar estados: {ex.Message}");
            }
        }

        private void GvEstadoMascota_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                var gv = crudEstadoMascota.GridViewDatos;
                int idEstado = Convert.ToInt32(gv.DataKeys[indice].Value);
                
                CargarDatosEstadoMascotaEnFormulario(idEstado);
                
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CambiarModoEditarEstado", "cambiarModoEditar();", true);
            }
        }

        private void GvEstadoMascota_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            crudEstadoMascota.GridViewDatos.PageIndex = e.NewPageIndex;
            CargarDatosEstadoMascota();
        }

        private void CargarDatosEstadoMascotaEnFormulario(int idEstado)
        {
            try
            {
                var estado = estadoMascotaBO.BuscarPorId(idEstado);
                if (estado != null)
                {
                    var txtNombre = crudEstadoMascota.CamposPlaceHolder.FindControl("txtNombreEstado") as TextBox;

                    if (txtNombre != null) txtNombre.Text = estado.Nombre;

                    ViewState["IdEstadoEdicion"] = idEstado;
                }
            }
            catch (Exception ex)
            {
                crudEstadoMascota.MostrarMensajeError($"Error al cargar estado: {ex.Message}");
            }
        }

        private void BtnAgregarEstadoMascota_Click(object sender, EventArgs e)
        {
            try
            {
                var txtNombre = crudEstadoMascota.CamposPlaceHolder.FindControl("txtNombreEstado") as TextBox;

                if (string.IsNullOrWhiteSpace(txtNombre?.Text))
                {
                    crudEstadoMascota.MostrarMensajeError("El nombre es obligatorio.");
                    return;
                }

                estadoMascotaBO.CrearEstadoMascota(txtNombre.Text.Trim());

                crudEstadoMascota.MostrarMensajeExito("Estado agregado exitosamente.");
                LimpiarFormularioEstadoMascota();
                CargarDatosEstadoMascota();
            }
            catch (Exception ex)
            {
                crudEstadoMascota.MostrarMensajeError($"Error al agregar estado: {ex.Message}");
            }
        }

        private void BtnEditarEstadoMascota_Click(object sender, EventArgs e)
        {
            try
            {
                int? idEstado = ViewState["IdEstadoEdicion"] as int?;
                if (idEstado == null || idEstado <= 0)
                {
                    crudEstadoMascota.MostrarMensajeError("Debe seleccionar un estado para editar.");
                    return;
                }

                var txtNombre = crudEstadoMascota.CamposPlaceHolder.FindControl("txtNombreEstado") as TextBox;

                if (string.IsNullOrWhiteSpace(txtNombre?.Text))
                {
                    crudEstadoMascota.MostrarMensajeError("El nombre es obligatorio.");
                    return;
                }

                var estado = estadoMascotaBO.BuscarPorId(idEstado.Value);
                if (estado == null)
                {
                    crudEstadoMascota.MostrarMensajeError("El estado no existe.");
                    return;
                }

                estado.Nombre = txtNombre.Text.Trim();

                estadoMascotaBO.ActualizarEstadoMascota(estado);

                crudEstadoMascota.MostrarMensajeExito("Estado actualizado exitosamente.");
                LimpiarFormularioEstadoMascota();
                ViewState["IdEstadoEdicion"] = null;
                CargarDatosEstadoMascota();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CambiarModoAgregarEstado", "cambiarModoAgregar();", true);
            }
            catch (Exception ex)
            {
                crudEstadoMascota.MostrarMensajeError($"Error al editar estado: {ex.Message}");
            }
        }

        private void BtnEliminarEstadoMascota_Click(object sender, EventArgs e)
        {
            try
            {
                int? idEstado = ViewState["IdEstadoEdicion"] as int?;
                if (idEstado == null || idEstado <= 0)
                {
                    crudEstadoMascota.MostrarMensajeError("Debe seleccionar un estado para eliminar.");
                    return;
                }

                estadoMascotaBO.EliminarEstadoMascota(idEstado.Value);

                crudEstadoMascota.MostrarMensajeExito("Estado eliminado exitosamente.");
                LimpiarFormularioEstadoMascota();
                ViewState["IdEstadoEdicion"] = null;
                CargarDatosEstadoMascota();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CambiarModoAgregarEstado", "cambiarModoAgregar();", true);
            }
            catch (Exception ex)
            {
                crudEstadoMascota.MostrarMensajeError($"Error al eliminar estado: {ex.Message}");
            }
        }

        private void LimpiarFormularioEstadoMascota()
        {
            var txtNombre = crudEstadoMascota.CamposPlaceHolder.FindControl("txtNombreEstado") as TextBox;

            if (txtNombre != null) txtNombre.Text = "";
        }

        #endregion
    }
}
