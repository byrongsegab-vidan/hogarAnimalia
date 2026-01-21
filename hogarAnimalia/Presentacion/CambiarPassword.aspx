<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="CambiarPassword.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.CambiarPassword"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <div class="row justify-content-center">
        <div class="col-md-6">
            <div class="card">
                <div class="card-header bg-success text-white">
                    <h3 class="mb-0">Cambiar Contrase&ntilde;a</h3>
                </div>
                <div class="card-body">
                    <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger"></asp:Label>
                    <asp:Label ID="lblExito" runat="server" CssClass="text-success"></asp:Label>

                    <div class="mb-3">
                        <label for="txtToken" class="form-label">Token de Recuperaci&oacute;n</label>
                        <asp:TextBox ID="txtToken" runat="server"
                            CssClass="form-control"
                            Placeholder="Ingrese el token recibido"
                            MaxLength="16"></asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvToken"
                            runat="server"
                            ControlToValidate="txtToken"
                            ErrorMessage="Ingrese el token de recuperaci&oacute;n"
                            CssClass="text-danger"
                            Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label for="txtNuevaPassword" class="form-label">Nueva Contrase&ntilde;a</label>
                        <asp:TextBox ID="txtNuevaPassword" runat="server"
                            TextMode="Password"
                            CssClass="form-control"
                            Placeholder="M&iacute;nimo 6 caracteres"></asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvNuevaPassword"
                            runat="server"
                            ControlToValidate="txtNuevaPassword"
                            ErrorMessage="Ingrese la nueva contrase&ntilde;a"
                            CssClass="text-danger"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="revNuevaPassword"
                            runat="server"
                            ControlToValidate="txtNuevaPassword"
                            ValidationExpression=".{6,}"
                            ErrorMessage="La contrase&ntilde;a debe tener al menos 6 caracteres"
                            CssClass="text-danger"
                            Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label for="txtConfirmarPassword" class="form-label">Confirmar Contrase&ntilde;a</label>
                        <asp:TextBox ID="txtConfirmarPassword" runat="server"
                            TextMode="Password"
                            CssClass="form-control"
                            Placeholder="Confirme su contrase&ntilde;a"></asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvConfirmarPassword"
                            runat="server"
                            ControlToValidate="txtConfirmarPassword"
                            ErrorMessage="Confirme la contrase&ntilde;a"
                            CssClass="text-danger"
                            Display="Dynamic" />

                        <asp:CompareValidator
                            ID="cvConfirmarPassword"
                            runat="server"
                            ControlToValidate="txtConfirmarPassword"
                            ControlToCompare="txtNuevaPassword"
                            Operator="Equal"
                            ErrorMessage="Las contrase&ntilde;as no coinciden"
                            CssClass="text-danger"
                            Display="Dynamic" />
                    </div>

                    <div class="d-grid gap-2">
                        <asp:Button ID="btnCambiarPassword" runat="server"
                            Text="Cambiar Contrase&ntilde;a"
                            CssClass="btn btn-success"
                            OnClick="btnCambiarPassword_Click" />
                        
                        <asp:Button ID="btnVolver" runat="server"
                            Text="Volver al Login"
                            CssClass="btn btn-secondary"
                            CausesValidation="false"
                            OnClick="btnVolver_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
