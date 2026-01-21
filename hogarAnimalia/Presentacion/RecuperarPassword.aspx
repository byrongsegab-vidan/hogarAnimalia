<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="RecuperarPassword.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.RecuperarPassword"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <div class="row justify-content-center">
        <div class="col-md-6">
            <div class="card">
                <div class="card-header bg-primary text-white">
                    <h3 class="mb-0">Recuperar Contraseña</h3>
                </div>
                <div class="card-body">
                    <p class="text-muted">Ingrese su correo electr&oacute;nico para recibir un token de recuperaci&oacute;n.</p>

                    <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger" style="display: block; padding: 15px; background-color: #f8d7da; border: 1px solid #f5c6cb; border-radius: 5px; margin: 10px 0;"></asp:Label>
                    <asp:Label ID="lblExito" runat="server" CssClass="text-success"></asp:Label>

                    <div class="mb-3">
                        <label for="txtCorreo" class="form-label">Correo Electr&oacute;nico</label>
                        <asp:TextBox ID="txtCorreo" runat="server"
                            CssClass="form-control"
                            Placeholder="correo@ejemplo.com"
                            TextMode="Email"></asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvCorreo"
                            runat="server"
                            ControlToValidate="txtCorreo"
                            ErrorMessage="Ingrese su correo electr&oacute;nico"
                            CssClass="text-danger"
                            Display="Dynamic" />
                        
                        <asp:RegularExpressionValidator
                            ID="revCorreo"
                            runat="server"
                            ControlToValidate="txtCorreo"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                            ErrorMessage="Ingrese un correo electr&oacute;nico v&aacute;lido"
                            CssClass="text-danger"
                            Display="Dynamic" />
                    </div>

                    <asp:Panel ID="pnlExito" runat="server" Visible="false">
                        <div class="alert alert-success">
                            <h5><i class="bi bi-envelope-check-fill"></i> Correo Enviado</h5>
                            <p class="mb-2">Se ha enviado un correo electr&oacute;nico a <strong><asp:Label ID="lblCorreoEnviado" runat="server"></asp:Label></strong> con tu token de recuperaci&oacute;n.</p>
                            <p class="mb-2"><small>Por favor, revisa tu bandeja de entrada (y la carpeta de spam) para encontrar el correo con el token.</small></p>
                            <p class="mb-0"><small><strong>Importante:</strong> El token expirará en 30 minutos.</small></p>
                        </div>
                        <div class="mb-3">
                            <asp:Button ID="btnIrACambiar" runat="server"
                                Text="Ir a Cambiar Contraseña"
                                CssClass="btn btn-primary"
                                OnClick="btnIrACambiar_Click" />
                        </div>
                    </asp:Panel>

                    <div class="d-grid gap-2">
                        <asp:Button ID="btnGenerarToken" runat="server"
                            Text="Generar Token"
                            CssClass="btn btn-primary"
                            OnClick="btnGenerarToken_Click" />
                        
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
