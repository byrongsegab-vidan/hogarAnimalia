<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="MenuMantenimiento.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.Mantenimiento.MenuMantenimiento"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row">
            <div class="col-12">
                <div class="crud-container">
                    <div class="crud-header">
                        <h3>Gestión de Menús</h3>
                        <div class="crud-buttons">
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-agregar" OnClick="btnAgregar_Click" />
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-eliminar" CausesValidation="false" OnClick="btnEliminar_Click" />
                        </div>
                    </div>

                    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-error hidden"></asp:Label>
                    <asp:Label ID="lblExito" runat="server" CssClass="mensaje-exito hidden"></asp:Label>

                    <div class="crud-form">
                        <div class="form-row">
                            <div class="form-group">
                                <label for="txtNombre">Nombre *</label>
                                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvNombre" runat="server"
                                    ControlToValidate="txtNombre"
                                    ErrorMessage="El nombre del menú es requerido."
                                    CssClass="text-danger"
                                    Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="form-group">
                                <label for="txtUrl">URL *</label>
                                <asp:TextBox ID="txtUrl" runat="server" CssClass="form-control" MaxLength="255"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvUrl" runat="server"
                                    ControlToValidate="txtUrl"
                                    ErrorMessage="La URL del menú es requerida."
                                    CssClass="text-danger"
                                    Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="form-row">
                            <div class="form-group">
                                <label for="txtIcono">Icono (Bootstrap Icons)</label>
                                <asp:TextBox ID="txtIcono" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label for="txtOrden">Orden</label>
                                <asp:TextBox ID="txtOrden" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                                <asp:RangeValidator ID="rvOrden" runat="server"
                                    ControlToValidate="txtOrden"
                                    MinimumValue="0"
                                    MaximumValue="999"
                                    Type="Integer"
                                    ErrorMessage="El orden debe estar entre 0 y 999."
                                    CssClass="text-danger"
                                    Display="Dynamic"></asp:RangeValidator>
                            </div>
                            <div class="form-group">
                                <label for="ddlMenuPadre">Menú Padre</label>
                                <asp:DropDownList ID="ddlMenuPadre" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="form-row">
                            <div class="form-group" style="flex: 2;">
                                <label for="txtDescripcion">Descripción</label>
                                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" MaxLength="255"></asp:TextBox>
                            </div>
                            <div class="form-group" style="display: flex; align-items: center;">
                                <asp:CheckBox ID="chkActivo" runat="server" Text="Activo" />
                            </div>
                        </div>
                    </div>

                    <div class="gridview-container">
                        <asp:GridView ID="gvMenus" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-striped"
                            OnRowCommand="gvMenus_RowCommand"
                            DataKeyNames="IdMenu"
                            AllowPaging="true"
                            PageSize="10"
                            OnPageIndexChanging="gvMenus_PageIndexChanging"
                            EmptyDataText="No hay menús registrados.">
                            <Columns>
                                <asp:BoundField DataField="IdMenu" HeaderText="ID" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                                <asp:BoundField DataField="Url" HeaderText="URL" />
                                <asp:BoundField DataField="Orden" HeaderText="Orden" ItemStyle-Width="80px" />
                                <asp:CheckBoxField DataField="Activo" HeaderText="Activo" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="MenuPadre" HeaderText="Menú Padre" />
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
