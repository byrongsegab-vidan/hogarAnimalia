using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using hogarAnimalia.Negocio;

namespace hogarAnimalia.Presentacion.Mantenimiento
{
    public partial class MascotaMantenimiento : System.Web.UI.Page
    {
        private MascotaBO mascotaBO = new MascotaBO();
        private EstadoMascotaBO estadoBO = new EstadoMascotaBO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/Presentacion/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                crudMascota.Titulo = "Gestion de Mascotas";
                ConfigurarCRUDMascota();
            }
        }

        private void ConfigurarCRUDMascota()
        {
            var gv = crudMascota.GridViewDatos;
            gv.DataKeyNames = new string[] { "IdMascota" };
            gv.Columns.Clear();

            gv.Columns.Add(new BoundField { DataField = "IdMascota", HeaderText = "ID", Visible = false });
            gv.Columns.Add(new BoundField { DataField = "Nombre", HeaderText = "Nombre" });
            gv.Columns.Add(new BoundField { DataField = "Especie", HeaderText = "Especie" });
            gv.Columns.Add(new BoundField { DataField = "Raza", HeaderText = "Raza" });
            gv.Columns.Add(new BoundField { DataField = "Sexo", HeaderText = "Sexo" });
            gv.Columns.Add(new BoundField { DataField = "Procedencia", HeaderText = "Procedencia" });
            gv.Columns.Add(new BoundField { DataField = "IdEstado", HeaderText = "Estado" });

            var btnSeleccionar = new ButtonField
            {
                ButtonType = ButtonType.Button,
                Text = "Seleccionar",
                CommandName = "Seleccionar",
                ControlStyle = { CssClass = "btn-seleccionar" }
            };
            gv.Columns.Add(btnSeleccionar);

            gv.RowCommand += GvMascota_RowCommand;
            gv.PageIndexChanging += GvMascota_PageIndexChanging;

            ConfigurarFormularioMascota();
            CargarDatosMascota();
        }

        private void ConfigurarFormularioMascota()
        {
            var ph = crudMascota.CamposPlaceHolder;
            ph.Controls.Clear();

            var row1 = new Panel { CssClass = "form-row" };
            row1.Controls.Add(CrearCampoTexto("Nombre", "txtNombreMascota"));
            row1.Controls.Add(CrearCampoTexto("Especie", "txtEspecieMascota"));
            ph.Controls.Add(row1);

            var row2 = new Panel { CssClass = "form-row" };
            row2.Controls.Add(CrearCampoTexto("Raza", "txtRazaMascota"));
            row2.Controls.Add(CrearCampoTexto("Sexo", "txtSexoMascota"));
            ph.Controls.Add(row2);

            var row3 = new Panel { CssClass = "form-row" };
            row3.Controls.Add(CrearCampoTexto("Procedencia", "txtProcedenciaMascota"));
            row3.Controls.Add(CrearCampoFecha("Fecha Ingreso", "txtFechaIngresoMascota"));
            ph.Controls.Add(row3);

            var row4 = new Panel { CssClass = "form-row" };
            row4.Controls.Add(CrearCampoEstado());
            row4.Controls.Add(CrearCampoCheck("Caso Sensible", "chkCasoSensibleMascota"));
            ph.Controls.Add(row4);

            crudMascota.BotonAgregar.Click += BtnAgregarMascota_Click;
            crudMascota.BotonEditar.Click += BtnEditarMascota_Click;
            crudMascota.BotonEliminar.Click += BtnEliminarMascota_Click;
        }

        private Panel CrearCampoTexto(string labelText, string id)
        {
            var panel = new Panel { CssClass = "form-group" };
            panel.Controls.Add(new Label { Text = labelText + ":", CssClass = "form-group label" });
            panel.Controls.Add(new TextBox { ID = id, CssClass = "form-control" });
            return panel;
        }

        private Panel CrearCampoFecha(string labelText, string id)
        {
            var panel = new Panel { CssClass = "form-group" };
            panel.Controls.Add(new Label { Text = labelText + ":", CssClass = "form-group label" });
            panel.Controls.Add(new TextBox { ID = id, CssClass = "form-control", TextMode = TextBoxMode.Date });
            return panel;
        }

        private Panel CrearCampoCheck(string labelText, string id)
        {
            var panel = new Panel { CssClass = "form-group" };
            panel.Controls.Add(new Label { Text = labelText + ":", CssClass = "form-group label" });
            var chk = new CheckBox { ID = id, CssClass = "form-check-input" };
            chk.Attributes.Add("style", "margin-top: 5px; width: 20px; height: 20px;");
            panel.Controls.Add(chk);
            return panel;
        }

        private Panel CrearCampoEstado()
        {
            var panel = new Panel { CssClass = "form-group" };
            panel.Controls.Add(new Label { Text = "Estado:", CssClass = "form-group label" });
            var ddl = new DropDownList { ID = "ddlEstadoMascota", CssClass = "form-control" };
            CargarEstadosMascota(ddl);
            panel.Controls.Add(ddl);
            return panel;
        }

        private void CargarEstadosMascota(DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("-- Seleccione --", ""));
            var estados = estadoBO.ListarTodos();
            foreach (var estado in estados)
            {
                ddl.Items.Add(new ListItem(estado.Nombre, estado.IdEstado.ToString()));
            }
        }

        private void CargarDatosMascota()
        {
            try
            {
                var mascotas = mascotaBO.ListarTodos();
                crudMascota.GridViewDatos.DataSource = mascotas;
                crudMascota.GridViewDatos.DataBind();
            }
            catch (Exception ex)
            {
                crudMascota.MostrarMensajeError($"Error al cargar mascotas: {ex.Message}");
            }
        }

        private void GvMascota_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                int idMascota = Convert.ToInt32(crudMascota.GridViewDatos.DataKeys[indice].Value);
                ViewState["IdMascotaEdicion"] = idMascota;
                CargarDatosMascotaEnFormulario(idMascota);

                ClientScript.RegisterStartupScript(this.GetType(), "CambiarModoEditarMascota", "cambiarModoEditar();", true);
            }
        }

        private void GvMascota_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            crudMascota.GridViewDatos.PageIndex = e.NewPageIndex;
            CargarDatosMascota();
        }

        private void CargarDatosMascotaEnFormulario(int idMascota)
        {
            try
            {
                var mascota = mascotaBO.BuscarPorId(idMascota);
                if (mascota == null)
                {
                    crudMascota.MostrarMensajeError("Mascota no encontrada.");
                    return;
                }

                SetText("txtNombreMascota", mascota.Nombre);
                SetText("txtEspecieMascota", mascota.Especie);
                SetText("txtRazaMascota", mascota.Raza);
                SetText("txtSexoMascota", mascota.Sexo);
                SetText("txtProcedenciaMascota", mascota.Procedencia);
                SetText("txtFechaIngresoMascota", mascota.FechaIngreso?.ToString("yyyy-MM-dd"));

                var ddlEstado = crudMascota.CamposPlaceHolder.FindControl("ddlEstadoMascota") as DropDownList;
                if (ddlEstado != null)
                {
                    ddlEstado.SelectedValue = mascota.IdEstado?.ToString() ?? "";
                }

                var chkCaso = crudMascota.CamposPlaceHolder.FindControl("chkCasoSensibleMascota") as CheckBox;
                if (chkCaso != null)
                {
                    chkCaso.Checked = mascota.EsCasoSensible ?? false;
                }
            }
            catch (Exception ex)
            {
                crudMascota.MostrarMensajeError($"Error al cargar mascota: {ex.Message}");
            }
        }

        private void BtnAgregarMascota_Click(object sender, EventArgs e)
        {
            try
            {
                var mascota = ObtenerMascotaDesdeFormulario();
                if (mascota == null)
                {
                    return;
                }

                mascotaBO.CrearMascota(mascota);
                crudMascota.MostrarMensajeExito("Mascota agregada exitosamente.");
                LimpiarFormulario();
                CargarDatosMascota();
            }
            catch (Exception ex)
            {
                crudMascota.MostrarMensajeError(ex.Message);
            }
        }

        private void BtnEditarMascota_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["IdMascotaEdicion"] == null)
                {
                    crudMascota.MostrarMensajeError("Seleccione una mascota para editar.");
                    return;
                }

                var mascota = ObtenerMascotaDesdeFormulario();
                if (mascota == null)
                {
                    return;
                }

                mascota.IdMascota = (int)ViewState["IdMascotaEdicion"];
                mascotaBO.ActualizarMascota(mascota);

                crudMascota.MostrarMensajeExito("Mascota actualizada exitosamente.");
                LimpiarFormulario();
                ViewState["IdMascotaEdicion"] = null;
                ClientScript.RegisterStartupScript(this.GetType(), "CambiarModoAgregarMascota", "cambiarModoAgregar();", true);
                CargarDatosMascota();
            }
            catch (Exception ex)
            {
                crudMascota.MostrarMensajeError(ex.Message);
            }
        }

        private void BtnEliminarMascota_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["IdMascotaEdicion"] == null)
                {
                    crudMascota.MostrarMensajeError("Seleccione una mascota para eliminar.");
                    return;
                }

                int idMascota = (int)ViewState["IdMascotaEdicion"];
                mascotaBO.EliminarMascota(idMascota);

                crudMascota.MostrarMensajeExito("Mascota eliminada exitosamente.");
                LimpiarFormulario();
                ViewState["IdMascotaEdicion"] = null;
                ClientScript.RegisterStartupScript(this.GetType(), "CambiarModoAgregarMascota", "cambiarModoAgregar();", true);
                CargarDatosMascota();
            }
            catch (Exception ex)
            {
                crudMascota.MostrarMensajeError(ex.Message);
            }
        }

        private Mascota ObtenerMascotaDesdeFormulario()
        {
            string nombre = GetText("txtNombreMascota");
            string especie = GetText("txtEspecieMascota");
            string raza = GetText("txtRazaMascota");
            string sexo = GetText("txtSexoMascota");
            string procedencia = GetText("txtProcedenciaMascota");
            string fechaIngresoTexto = GetText("txtFechaIngresoMascota");

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(especie) || string.IsNullOrWhiteSpace(sexo))
            {
                crudMascota.MostrarMensajeError("Nombre, especie y sexo son obligatorios.");
                return null;
            }

            DateTime? fechaIngreso = null;
            if (!string.IsNullOrWhiteSpace(fechaIngresoTexto) && DateTime.TryParse(fechaIngresoTexto, out DateTime fechaTmp))
            {
                fechaIngreso = fechaTmp;
            }

            var ddlEstado = crudMascota.CamposPlaceHolder.FindControl("ddlEstadoMascota") as DropDownList;
            int? idEstado = null;
            if (ddlEstado != null && !string.IsNullOrWhiteSpace(ddlEstado.SelectedValue))
            {
                idEstado = int.Parse(ddlEstado.SelectedValue);
            }

            var chkCaso = crudMascota.CamposPlaceHolder.FindControl("chkCasoSensibleMascota") as CheckBox;
            bool? casoSensible = chkCaso != null ? (bool?)chkCaso.Checked : null;

            return new Mascota
            {
                Nombre = nombre,
                Especie = especie,
                Raza = raza,
                Sexo = sexo,
                Procedencia = procedencia,
                FechaIngreso = fechaIngreso,
                IdEstado = idEstado,
                EsCasoSensible = casoSensible
            };
        }

        private void LimpiarFormulario()
        {
            SetText("txtNombreMascota", string.Empty);
            SetText("txtEspecieMascota", string.Empty);
            SetText("txtRazaMascota", string.Empty);
            SetText("txtSexoMascota", string.Empty);
            SetText("txtProcedenciaMascota", string.Empty);
            SetText("txtFechaIngresoMascota", string.Empty);

            var ddlEstado = crudMascota.CamposPlaceHolder.FindControl("ddlEstadoMascota") as DropDownList;
            if (ddlEstado != null)
            {
                ddlEstado.SelectedIndex = 0;
            }

            var chkCaso = crudMascota.CamposPlaceHolder.FindControl("chkCasoSensibleMascota") as CheckBox;
            if (chkCaso != null)
            {
                chkCaso.Checked = false;
            }
        }

        private string GetText(string controlId)
        {
            var txt = crudMascota.CamposPlaceHolder.FindControl(controlId) as TextBox;
            return txt != null ? txt.Text.Trim() : string.Empty;
        }

        private void SetText(string controlId, string value)
        {
            var txt = crudMascota.CamposPlaceHolder.FindControl(controlId) as TextBox;
            if (txt != null)
            {
                txt.Text = value ?? string.Empty;
            }
        }
    }
}
