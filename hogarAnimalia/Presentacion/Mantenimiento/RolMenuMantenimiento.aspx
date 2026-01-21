<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="RolMenuMantenimiento.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.Mantenimiento.RolMenuMantenimiento"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row">
            <div class="col-12">
                <div class="crud-container">
                    <div class="crud-header">
                        <h3>Asignación de Menús por Rol</h3>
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
                                <label for="ddlRol">Rol *</label>
                                <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRol_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvRol" runat="server"
                                    ControlToValidate="ddlRol"
                                    InitialValue=""
                                    ErrorMessage="Seleccione un rol."
                                    CssClass="text-danger"
                                    Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="form-group">
                                <label for="ddlMenu">Menú *</label>
                                <asp:DropDownList ID="ddlMenu" runat="server" CssClass="form-control"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvMenu" runat="server"
                                    ControlToValidate="ddlMenu"
                                    InitialValue=""
                                    ErrorMessage="Seleccione un menú."
                                    CssClass="text-danger"
                                    Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>

                    <div class="gridview-container">
                        <asp:GridView ID="gvRolMenus" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-striped"
                            OnRowCommand="gvRolMenus_RowCommand"
                            DataKeyNames="IdMenu"
                            AllowPaging="true"
                            PageSize="10"
                            OnPageIndexChanging="gvRolMenus_PageIndexChanging"
                            EmptyDataText="No hay menús asignados al rol.">
                            <Columns>
                                <asp:BoundField DataField="IdMenu" HeaderText="ID" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                                <asp:BoundField DataField="Url" HeaderText="URL" />
                                <asp:BoundField DataField="Orden" HeaderText="Orden" ItemStyle-Width="80px" />
                                <asp:CheckBoxField DataField="Activo" HeaderText="Activo" ItemStyle-Width="80px" />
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
