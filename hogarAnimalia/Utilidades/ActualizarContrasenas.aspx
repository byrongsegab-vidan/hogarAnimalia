<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="ActualizarContrasenas.aspx.cs"
    Inherits="hogarAnimalia.Utilidades.ActualizarContrasenas" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <div class="row justify-content-center">
        <div class="col-md-8">
            <div class="card">
                <div class="card-header bg-warning text-dark">
                    <h3 class="mb-0">⚠️ Actualizar Contraseñas (Herramienta de Desarrollo)</h3>
                </div>
                <div class="card-body">
                    <p class="text-muted">
                        <strong>Esta página es solo para desarrollo.</strong> 
                        Úsala para actualizar las contraseñas existentes en la BD con el formato AES correcto.
                    </p>

                    <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger"></asp:Label>
                    <asp:Label ID="lblExito" runat="server" CssClass="text-success"></asp:Label>

                    <div class="mb-3">
                        <label for="txtCorreo" class="form-label">Correo del Usuario</label>
                        <asp:TextBox ID="txtCorreo" runat="server"
                            CssClass="form-control"
                            Placeholder="correo@ejemplo.com"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label for="txtNuevaPassword" class="form-label">Nueva Contraseña (en texto plano)</label>
                        <asp:TextBox ID="txtNuevaPassword" runat="server"
                            TextMode="Password"
                            CssClass="form-control"
                            Placeholder="Ingrese la nueva contraseña"></asp:TextBox>
                        <small class="text-muted">La contraseña será cifrada automáticamente con AES</small>
                    </div>

                    <div class="mb-3">
                        <asp:Button ID="btnActualizar" runat="server"
                            Text="Actualizar Contraseña"
                            CssClass="btn btn-warning"
                            OnClick="btnActualizar_Click" />
                    </div>

                    <hr />

                    <h5>Usuarios en la Base de Datos:</h5>
                    <asp:GridView ID="gvUsuarios" runat="server"
                        CssClass="table table-striped"
                        AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField DataField="idUsuario" HeaderText="ID" />
                            <asp:BoundField DataField="correo" HeaderText="Correo" />
                            <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                            <asp:BoundField DataField="apellido" HeaderText="Apellido" />
                            <asp:TemplateField HeaderText="Longitud Contraseña">
                                <ItemTemplate>
                                    <%# GetContrasenaLength(Eval("contrasena")) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="activo" HeaderText="Activo" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
