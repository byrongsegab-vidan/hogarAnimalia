<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="RolMantenimiento.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.Mantenimiento.RolMantenimiento"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row">
            <div class="col-12">
                <div class="crud-container">
                    <!-- Encabezado con título y botones -->
                    <div class="crud-header">
                        <h3>Gestión de Roles</h3>
                        <div class="crud-buttons">
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-agregar" OnClick="btnAgregar_Click" />
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-eliminar" CausesValidation="false" OnClick="btnEliminar_Click" />
                        </div>
                    </div>

                    <!-- Mensajes -->
                    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-error hidden"></asp:Label>
                    <asp:Label ID="lblExito" runat="server" CssClass="mensaje-exito hidden"></asp:Label>

                    <!-- Formulario -->
                    <div class="crud-form">
                        <div class="form-row">
                            <div class="form-group">
                                <label for="txtNombre">Nombre del Rol *</label>
                                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvNombre" runat="server"
                                    ControlToValidate="txtNombre"
                                    ErrorMessage="El nombre del rol es requerido."
                                    CssClass="text-danger"
                                    Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>

                    <!-- GridView -->
                    <div class="gridview-container">
                        <asp:GridView ID="gvRoles" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-striped"
                            OnRowCommand="gvRoles_RowCommand"
                            DataKeyNames="IdRol"
                            AllowPaging="true"
                            PageSize="10"
                            OnPageIndexChanging="gvRoles_PageIndexChanging"
                            EmptyDataText="No hay roles registrados.">
                            <Columns>
                                <asp:BoundField DataField="IdRol" HeaderText="ID" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                                <asp:TemplateField HeaderText="Acciones" ItemStyle-Width="120px">
                                    <ItemTemplate>
                                        <asp:Button ID="btnSeleccionar" runat="server"
                                            Text="Seleccionar"
                                            CssClass="btn-seleccionar"
                                            CausesValidation="false"
                                            CommandName="Seleccionar"
                                            CommandArgument='<%# Container.DataItemIndex %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <PagerStyle CssClass="pagination" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        // Función para cambiar de modo Agregar a Editar
        function cambiarModoEditar() {
            var btnAgregar = document.getElementById('<%= btnAgregar.ClientID %>');
            
            if (btnAgregar) {
                btnAgregar.value = 'Editar';
            }
        }

        // Función para cambiar de modo Editar a Agregar
        function cambiarModoAgregar() {
            var btnAgregar = document.getElementById('<%= btnAgregar.ClientID %>');
            
            if (btnAgregar) {
                btnAgregar.value = 'Agregar';
            }
            
            // Limpiar campos del formulario
            limpiarFormulario();
        }

        // Función para limpiar todos los campos del formulario
        function limpiarFormulario() {
            var txtNombre = document.getElementById('<%= txtNombre.ClientID %>');
            if (txtNombre) {
                txtNombre.value = '';
            }
        }

        // Exponer funciones globalmente
        window.cambiarModoEditar = cambiarModoEditar;
        window.cambiarModoAgregar = cambiarModoAgregar;
        window.limpiarFormulario = limpiarFormulario;
    </script>
</asp:Content>
