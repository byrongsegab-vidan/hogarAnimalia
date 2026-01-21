<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="UsuarioRolMantenimiento.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.Mantenimiento.UsuarioRolMantenimiento"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row">
            <div class="col-12">
                <div class="crud-container">
                    <div class="crud-header">
                        <h3>Asignación de Roles por Usuario</h3>
                        <div class="crud-buttons">
                            <asp:Button ID="btnAgregar" runat="server" Text="Asignar" CssClass="btn btn-agregar" OnClick="btnAgregar_Click" />
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-eliminar" CausesValidation="false" OnClick="btnEliminar_Click" />
                        </div>
                    </div>

                    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-error hidden"></asp:Label>
                    <asp:Label ID="lblExito" runat="server" CssClass="mensaje-exito hidden"></asp:Label>

                    <div class="crud-form">
                        <div class="form-row">
                            <div class="form-group">
                                <label for="ddlUsuario">Usuario *</label>
                                <asp:DropDownList ID="ddlUsuario" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuario_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvUsuario" runat="server"
                                    ControlToValidate="ddlUsuario"
                                    InitialValue=""
                                    ErrorMessage="Seleccione un usuario."
                                    CssClass="text-danger"
                                    Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="form-group">
                                <label for="ddlRol">Rol *</label>
                                <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-control"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvRol" runat="server"
                                    ControlToValidate="ddlRol"
                                    InitialValue=""
                                    ErrorMessage="Seleccione un rol."
                                    CssClass="text-danger"
                                    Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>

                    <div class="gridview-container">
                        <asp:GridView ID="gvUsuarioRoles" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-striped"
                            OnRowCommand="gvUsuarioRoles_RowCommand"
                            DataKeyNames="IdRol"
                            AllowPaging="true"
                            PageSize="10"
                            OnPageIndexChanging="gvUsuarioRoles_PageIndexChanging"
                            EmptyDataText="No hay roles asignados al usuario.">
                            <Columns>
                                <asp:BoundField DataField="IdRol" HeaderText="ID" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="Nombre" HeaderText="Rol" />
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
</asp:Content>
