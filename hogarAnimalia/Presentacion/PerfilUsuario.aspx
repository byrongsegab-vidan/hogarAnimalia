<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="PerfilUsuario.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.PerfilUsuario"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">
        <div class="row justify-content-center">
            <div class="col-md-8">
                <div class="card">
                    <div class="card-header bg-primary text-white">
                        <h3 class="mb-0">Mi Perfil - Foto de Perfil</h3>
                    </div>
                    <div class="card-body">
                        
                        <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger"></asp:Label>
                        <asp:Label ID="lblExito" runat="server" CssClass="text-success"></asp:Label>

                        <!-- Foto Actual -->
                        <div class="text-center mb-4">
                            <h5>Foto Actual</h5>
                            <asp:Image ID="imgFotoPerfil" runat="server" 
                                CssClass="img-thumbnail" 
                                Style="max-width: 200px; max-height: 200px;"
                                ImageUrl="~/Imagenes/img/logo.png" 
                                AlternateText="Foto de perfil" />
                            <br />
                            <small class="text-muted">Si no has subido una foto, se mostrará el logo por defecto.</small>
                        </div>

                        <hr />

                        <!-- Formulario para subir foto -->
                        <div class="mb-3">
                            <label for="fileUploadFoto" class="form-label">Seleccionar Nueva Foto</label>
                            <asp:FileUpload ID="fileUploadFoto" runat="server" 
                                CssClass="form-control" 
                                accept="image/jpeg,image/jpg,image/png,image/gif" />
                            
                            <small class="form-text text-muted">
                                Formatos permitidos: JPG, JPEG, PNG, GIF | Tamaño máximo: 5MB
                            </small>

                            <asp:CustomValidator ID="cvArchivo" runat="server"
                                ControlToValidate="fileUploadFoto"
                                ErrorMessage="Por favor, seleccione un archivo válido."
                                CssClass="text-danger"
                                Display="Dynamic"
                                OnServerValidate="cvArchivo_ServerValidate" />
                        </div>

                        <!-- Botones -->
                        <div class="d-flex gap-2">
                            <asp:Button ID="btnSubirFoto" runat="server"
                                Text="Subir Foto"
                                CssClass="btn btn-primary"
                                OnClick="btnSubirFoto_Click" />
                            
                            <asp:Button ID="btnCancelar" runat="server"
                                Text="Cancelar"
                                CssClass="btn btn-secondary"
                                CausesValidation="false"
                                OnClick="btnCancelar_Click" />
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
