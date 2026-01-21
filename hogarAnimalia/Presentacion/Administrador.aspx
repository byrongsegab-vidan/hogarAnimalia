<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Administrador.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.Administrador"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<%@ Register Src="~/Presentacion/Controles/FormularioCRUD.ascx" 
             TagPrefix="uc" 
             TagName="FormularioCRUD" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row">
            <div class="col-md-12">
                <div class="d-flex justify-content-between align-items-center mb-4">
                    <h2>Panel de Administrador</h2>
                    <div class="d-flex align-items-center gap-3">
                        <!-- Foto de perfil -->
                        <asp:Image ID="imgFotoPerfil" runat="server" 
                            CssClass="rounded-circle" 
                            Style="width: 50px; height: 50px; object-fit: cover;"
                            ImageUrl="~/Imagenes/img/logo.png" 
                            AlternateText="Foto de perfil" />
                        <!-- Enlace a perfil -->
                        <asp:HyperLink ID="hlPerfil" runat="server" 
                            NavigateUrl="~/Presentacion/PerfilUsuario.aspx"
                            CssClass="btn btn-outline-primary btn-sm">
                            Mi Perfil
                        </asp:HyperLink>
                    </div>
                </div>

                <!-- Tabs de navegación -->
                <ul class="nav nav-tabs mb-4" id="adminTabs" role="tablist">
                    <li class="nav-item" role="presentation">
                        <button class="nav-link active" id="usuarios-tab" data-bs-toggle="tab" data-bs-target="#usuarios" type="button" role="tab" aria-controls="usuarios" aria-selected="true">
                            <i class="bi bi-people"></i> Usuarios
                        </button>
                    </li>
                    <li class="nav-item" role="presentation">
                        <button class="nav-link" id="roles-tab" data-bs-toggle="tab" data-bs-target="#roles" type="button" role="tab" aria-controls="roles" aria-selected="false">
                            <i class="bi bi-person-badge"></i> Roles
                        </button>
                    </li>
                    <li class="nav-item" role="presentation">
                        <button class="nav-link" id="estados-tab" data-bs-toggle="tab" data-bs-target="#estados" type="button" role="tab" aria-controls="estados" aria-selected="false">
                            <i class="bi bi-info-circle"></i> Estados Mascota
                        </button>
                    </li>
                    <li class="nav-item" role="presentation">
                        <button class="nav-link" id="menus-tab" data-bs-toggle="tab" data-bs-target="#menus" type="button" role="tab" aria-controls="menus" aria-selected="false">
                            <i class="bi bi-menu-button-wide"></i> Menús
                        </button>
                    </li>
                </ul>

                <!-- Contenido de los tabs -->
                <div class="tab-content" id="adminTabsContent">
                    <!-- Tab Usuarios -->
                    <div class="tab-pane fade show active" id="usuarios" role="tabpanel" aria-labelledby="usuarios-tab">
                        <uc:FormularioCRUD ID="crudUsuario" runat="server" Titulo="Gestión de Usuarios" />
                    </div>

                    <!-- Tab Roles -->
                    <div class="tab-pane fade" id="roles" role="tabpanel" aria-labelledby="roles-tab">
                        <uc:FormularioCRUD ID="crudRol" runat="server" Titulo="Gestión de Roles" />
                    </div>

                    <!-- Tab Estados Mascota -->
                    <div class="tab-pane fade" id="estados" role="tabpanel" aria-labelledby="estados-tab">
                        <uc:FormularioCRUD ID="crudEstadoMascota" runat="server" Titulo="Gestión de Estados de Mascota" />
                    </div>

                    <!-- Tab Menús -->
                    <div class="tab-pane fade" id="menus" role="tabpanel" aria-labelledby="menus-tab">
                        <uc:FormularioCRUD ID="crudMenu" runat="server" Titulo="Gestión de Menús" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <style>
        .nav-tabs .nav-link {
            color: #18d26e;
            border: 1px solid transparent;
            border-top-left-radius: 0.25rem;
            border-top-right-radius: 0.25rem;
        }

        .nav-tabs .nav-link:hover {
            border-color: #18d26e;
            color: #15b85a;
        }

        .nav-tabs .nav-link.active {
            color: #fff;
            background-color: #18d26e;
            border-color: #18d26e;
        }

        .tab-content {
            padding: 20px 0;
        }
    </style>
</asp:Content>

