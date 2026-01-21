<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Adoptante.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.Adoptante"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <style>
        .adoptante-container {
            padding: 40px 20px;
            min-height: calc(100vh - 80px);
            background: rgba(0, 0, 0, 0.6);
        }

        .adoptante-header {
            text-align: center;
            color: #ffffff;
            margin-bottom: 40px;
        }

        .adoptante-header h1 {
            font-size: 2.5rem;
            color: #18d26e;
            margin-bottom: 10px;
        }

        .adoptante-header p {
            font-size: 1.1rem;
            color: #cccccc;
        }

        .adoptante-layout {
            display: flex;
            gap: 30px;
            max-width: 1400px;
            margin: 0 auto;
        }

        /* Menú Lateral */
        .adoptante-sidebar {
            width: 280px;
            background: rgba(0, 0, 0, 0.8);
            border-radius: 10px;
            padding: 20px;
            height: fit-content;
            position: sticky;
            top: 100px;
        }

        .adoptante-sidebar .menu-item {
            display: block;
            padding: 15px 20px;
            color: #ffffff;
            text-decoration: none;
            border-radius: 5px;
            margin-bottom: 10px;
            transition: all 0.3s;
            cursor: pointer;
        }

        .adoptante-sidebar .menu-item:hover,
        .adoptante-sidebar .menu-item.active {
            background: #18d26e;
            color: #000000;
            transform: translateX(5px);
        }

        .adoptante-sidebar .menu-item i {
            margin-right: 10px;
            font-size: 1.2rem;
        }

        .cerrar-sesion-btn {
            background: #dc3545 !important;
            color: white !important;
            margin-top: 10px;
        }

        .cerrar-sesion-btn:hover {
            background: #c82333 !important;
            color: white !important;
            transform: translateX(5px);
        }

        /* Contenido Principal */
        .adoptante-content {
            flex: 1;
            background: rgba(0, 0, 0, 0.8);
            border-radius: 10px;
            padding: 30px;
            color: #ffffff;
        }

        .content-section {
            display: none;
        }

        .content-section.active {
            display: block;
        }

        .content-section h2 {
            color: #18d26e;
            font-size: 2rem;
            margin-bottom: 25px;
            padding-bottom: 15px;
            border-bottom: 2px solid #18d26e;
        }

        /* Cards de Mascotas */
        .mascotas-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
            gap: 25px;
            margin-top: 20px;
        }

        .mascota-card {
            background: rgba(255, 255, 255, 0.05);
            border-radius: 10px;
            overflow: hidden;
            transition: transform 0.3s, box-shadow 0.3s;
            border: 2px solid transparent;
        }

        .mascota-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 30px rgba(24, 210, 110, 0.3);
            border-color: #18d26e;
        }

        .mascota-card img {
            width: 100%;
            height: 250px;
            object-fit: cover;
        }

        .mascota-card-body {
            padding: 20px;
        }

        .mascota-card h3 {
            color: #18d26e;
            margin-bottom: 10px;
        }

        .mascota-card p {
            color: #cccccc;
            margin-bottom: 8px;
        }

        .mascota-card .btn-adoptar {
            width: 100%;
            background: #18d26e;
            color: #000000;
            border: none;
            padding: 12px;
            border-radius: 5px;
            font-weight: bold;
            cursor: pointer;
            margin-top: 15px;
            transition: background 0.3s;
        }

        .mascota-card .btn-adoptar:hover {
            background: #15b85a;
        }

        /* Búsqueda y Filtros */
        .search-filters {
            background: rgba(255, 255, 255, 0.05);
            padding: 25px;
            border-radius: 10px;
            margin-bottom: 30px;
        }

        .search-filters .form-group {
            margin-bottom: 20px;
        }

        .search-filters label {
            display: block;
            color: #18d26e;
            margin-bottom: 8px;
            font-weight: bold;
        }

        .search-filters input,
        .search-filters select {
            width: 100%;
            padding: 12px;
            border: 2px solid #333333;
            border-radius: 5px;
            background: rgba(255, 255, 255, 0.1);
            color: #ffffff;
        }

        .search-filters input:focus,
        .search-filters select:focus {
            outline: none;
            border-color: #18d26e;
        }

        .btn-buscar {
            background: #18d26e;
            color: #000000;
            border: none;
            padding: 12px 30px;
            border-radius: 5px;
            font-weight: bold;
            cursor: pointer;
            transition: background 0.3s;
        }

        .btn-buscar:hover {
            background: #15b85a;
        }

        /* Formularios de Perfil */
        .profile-form {
            max-width: 700px;
        }

        .form-group {
            margin-bottom: 25px;
        }

        .form-group label {
            display: block;
            color: #18d26e;
            margin-bottom: 8px;
            font-weight: bold;
        }

        .form-group input,
        .form-group textarea,
        .form-group select {
            width: 100%;
            padding: 12px;
            border: 2px solid #333333;
            border-radius: 5px;
            background: rgba(255, 255, 255, 0.1);
            color: #ffffff;
        }

        .form-group input:focus,
        .form-group textarea:focus,
        .form-group select:focus {
            outline: none;
            border-color: #18d26e;
        }

        .btn-primary {
            background: #18d26e;
            color: #000000;
            border: none;
            padding: 12px 30px;
            border-radius: 5px;
            font-weight: bold;
            cursor: pointer;
            transition: background 0.3s;
        }

        .btn-primary:hover {
            background: #15b85a;
        }

        .btn-secondary {
            background: #666666;
            color: #ffffff;
            border: none;
            padding: 12px 30px;
            border-radius: 5px;
            font-weight: bold;
            cursor: pointer;
            transition: background 0.3s;
        }

        .btn-secondary:hover {
            background: #777777;
        }

        /* Tabla de Solicitudes */
        .solicitudes-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .solicitudes-table th,
        .solicitudes-table td {
            padding: 15px;
            text-align: left;
            border-bottom: 1px solid rgba(255, 255, 255, 0.1);
        }

        .solicitudes-table th {
            background: rgba(24, 210, 110, 0.2);
            color: #18d26e;
            font-weight: bold;
        }

        .solicitudes-table td {
            color: #cccccc;
        }

        .status-badge {
            padding: 5px 15px;
            border-radius: 20px;
            font-size: 0.9rem;
            font-weight: bold;
        }

        .status-pendiente {
            background: #ffc107;
            color: #000000;
        }

        .status-aprobada {
            background: #28a745;
            color: #ffffff;
        }

        .status-rechazada {
            background: #dc3545;
            color: #ffffff;
        }

        /* Foto de Perfil */
        .profile-photo-container {
            text-align: center;
            margin-bottom: 30px;
        }

        .profile-photo {
            width: 200px;
            height: 200px;
            border-radius: 50%;
            object-fit: cover;
            border: 5px solid #18d26e;
            margin-bottom: 20px;
        }

        /* Responsive */
        @media (max-width: 768px) {
            .adoptante-layout {
                flex-direction: column;
            }

            .adoptante-sidebar {
                width: 100%;
                position: relative;
                top: 0;
            }

            .mascotas-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="adoptante-container">
        <div class="adoptante-header">
            <h1><i class="bi bi-heart-fill"></i> Panel de Adoptante</h1>
            <p>Bienvenido, <asp:Label ID="lblNombreUsuario" runat="server" style="color: #18d26e; font-weight: bold;"></asp:Label></p>
        </div>

        <div class="adoptante-layout">
            <!-- Menú Lateral -->
            <div class="adoptante-sidebar">
                <a href="#" class="menu-item active" onclick="mostrarSeccion('mascotas'); return false;">
                    <i class="bi bi-heart"></i> Mascotas Disponibles
                </a>
                <a href="#" class="menu-item" onclick="mostrarSeccion('perfil'); return false;">
                    <i class="bi bi-person"></i> Mi Perfil
                </a>
                <a href="#" class="menu-item" onclick="mostrarSeccion('editar-perfil'); return false;">
                    <i class="bi bi-pencil"></i> Editar Perfil
                </a>
                <a href="#" class="menu-item" onclick="mostrarSeccion('solicitudes'); return false;">
                    <i class="bi bi-list-check"></i> Mis Solicitudes
                </a>
                <a href="#" class="menu-item" onclick="mostrarSeccion('enviar-solicitud'); return false;">
                    <i class="bi bi-send"></i> Enviar Solicitud
                </a>
                <hr style="border-color: rgba(255,255,255,0.2); margin: 20px 0 15px 0;" />
                <asp:LinkButton ID="btnCerrarSesion" runat="server" 
                    CssClass="menu-item cerrar-sesion-btn"
                    OnClick="btnCerrarSesion_Click">
                    <i class="bi bi-box-arrow-right"></i> Cerrar Sesi&oacute;n
                </asp:LinkButton>
            </div>

            <!-- Contenido Principal -->
            <div class="adoptante-content">
                <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger" style="display: block; margin-bottom: 20px;"></asp:Label>

                <!-- Sección: Mascotas Disponibles -->
                <div id="mascotas" class="content-section active">
                    <h2><i class="bi bi-heart"></i> Mascotas Disponibles para Adopción</h2>
                    
                    <!-- Búsqueda y Filtros -->
                    <div class="search-filters">
                        <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 15px;">
                            <div class="form-group">
                                <label>Buscar por nombre</label>
                                <asp:TextBox ID="txtBuscarNombre" runat="server" CssClass="form-control" placeholder="Nombre de la mascota"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label>Tipo</label>
                                <asp:DropDownList ID="ddlTipoMascota" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="">Todos</asp:ListItem>
                                    <asp:ListItem Value="Perro">Perro</asp:ListItem>
                                    <asp:ListItem Value="Gato">Gato</asp:ListItem>
                                    <asp:ListItem Value="Otro">Otro</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group">
                                <label>Edad</label>
                                <asp:DropDownList ID="ddlEdad" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="">Todas</asp:ListItem>
                                    <asp:ListItem Value="Cachorro">Cachorro</asp:ListItem>
                                    <asp:ListItem Value="Joven">Joven</asp:ListItem>
                                    <asp:ListItem Value="Adulto">Adulto</asp:ListItem>
                                    <asp:ListItem Value="Senior">Senior</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group">
                                <label>Sexo</label>
                                <asp:DropDownList ID="ddlSexo" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="">Todos</asp:ListItem>
                                    <asp:ListItem Value="Macho">Macho</asp:ListItem>
                                    <asp:ListItem Value="Hembra">Hembra</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div style="margin-top: 20px;">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn-buscar" OnClick="btnBuscar_Click" />
                            <asp:Button ID="btnLimpiarFiltros" runat="server" Text="Limpiar Filtros" CssClass="btn-secondary" OnClick="btnLimpiarFiltros_Click" style="margin-left: 10px;" />
                        </div>
                    </div>

                    <!-- Grid de Mascotas -->
                    <div class="mascotas-grid">
                        <asp:Repeater ID="rptMascotas" runat="server">
                            <ItemTemplate>
                                <div class="mascota-card">
                                    <img src='<%# Eval("FotoURL") %>' alt='<%# Eval("Nombre") %>' onerror="this.src='<%= ResolveUrl("~/Imagenes/img/default-mascota.jpg") %>';" />
                                    <div class="mascota-card-body">
                                        <h3><%# Eval("Nombre") %></h3>
                                        <p><strong>Tipo:</strong> <%# Eval("Tipo") %></p>
                                        <p><strong>Edad:</strong> <%# Eval("Edad") %></p>
                                        <p><strong>Sexo:</strong> <%# Eval("Sexo") %></p>
                                        <p><strong>Raza:</strong> <%# Eval("Raza") %></p>
                                        <asp:Button ID="btnVerDetalle" runat="server" Text="Ver Detalles" CssClass="btn-adoptar" 
                                            CommandArgument='<%# Eval("IdMascota") %>' OnCommand="btnVerDetalle_Command" />
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                    <asp:Label ID="lblSinMascotas" runat="server" Text="No se encontraron mascotas disponibles." 
                        Visible="false" style="display: block; text-align: center; color: #cccccc; margin-top: 40px; font-size: 1.2rem;"></asp:Label>
                </div>

                <!-- Sección: Ver Perfil -->
                <div id="perfil" class="content-section">
                    <h2><i class="bi bi-person"></i> Mi Perfil</h2>
                    <div class="profile-form">
                        <div class="profile-photo-container">
                            <asp:Image ID="imgFotoPerfil" runat="server" CssClass="profile-photo" />
                        </div>
                        <div class="form-group">
                            <label>Nombre Completo</label>
                            <asp:Label ID="lblNombreCompleto" runat="server" CssClass="form-control" style="background: transparent; border: none; color: #ffffff;"></asp:Label>
                        </div>
                        <div class="form-group">
                            <label>Correo Electr&oacute;nico</label>
                            <asp:Label ID="lblCorreoPerfil" runat="server" CssClass="form-control" style="background: transparent; border: none; color: #ffffff;"></asp:Label>
                        </div>
                        <div class="form-group">
                            <label>Fecha de Nacimiento</label>
                            <asp:Label ID="lblFechaNacimiento" runat="server" CssClass="form-control" style="background: transparent; border: none; color: #ffffff;"></asp:Label>
                        </div>
                        <div class="form-group">
                            <label>Tel&eacute;fono de Contacto</label>
                            <asp:Label ID="lblTelefono" runat="server" CssClass="form-control" style="background: transparent; border: none; color: #ffffff;"></asp:Label>
                        </div>
                        <div class="form-group">
                            <label>Direcci&oacute;n</label>
                            <asp:Label ID="lblDireccion" runat="server" CssClass="form-control" style="background: transparent; border: none; color: #ffffff;"></asp:Label>
                        </div>
                        <div class="form-group">
                            <label>Ocupaci&oacute;n</label>
                            <asp:Label ID="lblOcupacion" runat="server" CssClass="form-control" style="background: transparent; border: none; color: #ffffff;"></asp:Label>
                        </div>
                        <div class="form-group">
                            <label>Lugar de Trabajo</label>
                            <asp:Label ID="lblLugarTrabajo" runat="server" CssClass="form-control" style="background: transparent; border: none; color: #ffffff;"></asp:Label>
                        </div>
                        <div class="form-group">
                            <label>Composici&oacute;n Familiar</label>
                            <asp:Label ID="lblComposicionFamiliar" runat="server" CssClass="form-control" style="background: transparent; border: none; color: #ffffff;"></asp:Label>
                        </div>
                    </div>
                </div>

                <!-- Sección: Editar Perfil -->
                <div id="editar-perfil" class="content-section">
                    <h2><i class="bi bi-pencil"></i> Editar Datos del Perfil</h2>
                    <div class="profile-form">
                        <asp:Label ID="lblMensajeEditar" runat="server" CssClass="text-danger" style="display: block; margin-bottom: 20px;"></asp:Label>
                        <div class="form-group">
                            <label>Nombre</label>
                            <asp:TextBox ID="txtNombreEditar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Apellido</label>
                            <asp:TextBox ID="txtApellidoEditar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Tel&eacute;fono de Contacto</label>
                            <asp:TextBox ID="txtTelefonoEditar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Sector de Domicilio</label>
                            <asp:TextBox ID="txtSectorEditar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Calle Principal</label>
                            <asp:TextBox ID="txtCallePrincipalEditar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Calle Secundaria</label>
                            <asp:TextBox ID="txtCalleSecundariaEditar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>N&uacute;mero de Casa</label>
                            <asp:TextBox ID="txtNumeroCasaEditar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Referencia de Ubicaci&oacute;n</label>
                            <asp:TextBox ID="txtReferenciaEditar" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Ocupaci&oacute;n</label>
                            <asp:TextBox ID="txtOcupacionEditar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Lugar de Trabajo</label>
                            <asp:TextBox ID="txtLugarTrabajoEditar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Ingresos Mensuales (opcional)</label>
                            <asp:TextBox ID="txtIngresosEditar" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Composici&oacute;n Familiar</label>
                            <asp:TextBox ID="txtComposicionEditar" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>¿Tiene otras mascotas?</label>
                            <asp:RadioButtonList ID="rblOtrasMascotasEditar" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Value="true">Sí</asp:ListItem>
                                <asp:ListItem Value="false">No</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <asp:Button ID="btnGuardarPerfil" runat="server" Text="Guardar Cambios" CssClass="btn-primary" OnClick="btnGuardarPerfil_Click" />
                        
                        <!-- Cambiar Foto de Perfil (dentro de Editar Perfil) -->
                        <hr style="border-color: rgba(255,255,255,0.2); margin: 40px 0;" />
                        <h3 style="color: #18d26e; margin-bottom: 20px;"><i class="bi bi-camera"></i> Cambiar Foto de Perfil</h3>
                        <div class="form-group">
                            <label>Foto Actual</label>
                            <div class="profile-photo-container" style="margin-bottom: 20px;">
                                <asp:Image ID="imgFotoActual" runat="server" CssClass="profile-photo" style="width: 150px; height: 150px;" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label>Seleccionar Nueva Foto</label>
                            <asp:FileUpload ID="fileNuevaFoto" runat="server" CssClass="form-control" accept="image/*" />
                            <small style="color: #999;">Formatos permitidos: JPG, JPEG, PNG, GIF. Tamaño máximo: 5MB</small>
                            <asp:Label ID="lblMensajeFoto" runat="server" CssClass="text-danger" style="display: block; margin-top: 10px;"></asp:Label>
                        </div>
                        <asp:Button ID="btnCambiarFoto" runat="server" Text="Cambiar Foto" CssClass="btn-primary" OnClick="btnCambiarFoto_Click" />
                        
                        <!-- Cambiar Contraseña (dentro de Editar Perfil) -->
                        <hr style="border-color: rgba(255,255,255,0.2); margin: 40px 0;" />
                        <h3 style="color: #18d26e; margin-bottom: 20px;"><i class="bi bi-lock"></i> Cambiar Contrase&ntilde;a</h3>
                        <div class="form-group">
                            <label>Contrase&ntilde;a Actual</label>
                            <asp:TextBox ID="txtPasswordActual" runat="server" CssClass="form-control" TextMode="Password" required></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Nueva Contrase&ntilde;a</label>
                            <asp:TextBox ID="txtNuevaPassword" runat="server" CssClass="form-control" TextMode="Password" required></asp:TextBox>
                            <small style="color: #999;">La contrase&ntilde;a debe tener al menos 6 caracteres</small>
                        </div>
                        <div class="form-group">
                            <label>Confirmar Nueva Contrase&ntilde;a</label>
                            <asp:TextBox ID="txtConfirmarPassword" runat="server" CssClass="form-control" TextMode="Password" required></asp:TextBox>
                            <asp:CompareValidator ID="cvPassword" runat="server" 
                                ControlToCompare="txtNuevaPassword" 
                                ControlToValidate="txtConfirmarPassword" 
                                ErrorMessage="Las contrase&ntilde;as no coinciden" 
                                CssClass="text-danger"
                                Display="Dynamic"></asp:CompareValidator>
                        </div>
                        <asp:Label ID="lblMensajePassword" runat="server" CssClass="text-danger" style="display: block; margin-bottom: 20px;"></asp:Label>
                        <asp:Button ID="btnCambiarPassword" runat="server" Text="Cambiar Contrase&ntilde;a" CssClass="btn-primary" OnClick="btnCambiarPassword_Click" />
                    </div>
                </div>

                <!-- Sección: Ver Estado de Solicitudes -->
                <div id="solicitudes" class="content-section">
                    <h2><i class="bi bi-list-check"></i> Estado de Mis Solicitudes</h2>
                    <asp:GridView ID="gvSolicitudes" runat="server" CssClass="solicitudes-table" AutoGenerateColumns="false" EmptyDataText="No tienes solicitudes de adopción registradas.">
                        <Columns>
                            <asp:BoundField DataField="IdSolicitud" HeaderText="ID" />
                            <asp:BoundField DataField="NombreMascota" HeaderText="Mascota" />
                            <asp:BoundField DataField="FechaSolicitud" HeaderText="Fecha Solicitud" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <span class="status-badge status-<%# Eval("Estado").ToString().ToLower() %>">
                                        <%# Eval("Estado") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" />
                        </Columns>
                    </asp:GridView>
                </div>

                <!-- Sección: Enviar Solicitud de Adopción -->
                <div id="enviar-solicitud" class="content-section">
                    <h2><i class="bi bi-send"></i> Enviar Solicitud de Adopción</h2>
                    <div class="profile-form">
                        <asp:Label ID="lblMensajeSolicitud" runat="server" CssClass="text-danger" style="display: block; margin-bottom: 20px;"></asp:Label>
                        <div class="form-group">
                            <label>Seleccionar Mascota</label>
                            <asp:DropDownList ID="ddlMascotasSolicitud" runat="server" CssClass="form-control">
                                <asp:ListItem Value="">-- Seleccione una mascota --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="form-group">
                            <label>Motivo de Adopción</label>
                            <asp:TextBox ID="txtMotivoAdopcion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" placeholder="Describe el motivo por el cual deseas adoptar esta mascota..."></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Experiencia con Mascotas (opcional)</label>
                            <asp:TextBox ID="txtExperiencia" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Describe tu experiencia previa con mascotas..."></asp:TextBox>
                        </div>
                        <asp:Button ID="btnEnviarSolicitud" runat="server" Text="Enviar Solicitud" CssClass="btn-primary" OnClick="btnEnviarSolicitud_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function mostrarSeccion(seccionId) {
            // Ocultar todas las secciones
            var secciones = document.querySelectorAll('.content-section');
            secciones.forEach(function(seccion) {
                seccion.classList.remove('active');
            });

            // Mostrar la sección seleccionada
            var seccionSeleccionada = document.getElementById(seccionId);
            if (seccionSeleccionada) {
                seccionSeleccionada.classList.add('active');
            }

            // Actualizar menú activo
            var menuItems = document.querySelectorAll('.menu-item');
            menuItems.forEach(function(item) {
                item.classList.remove('active');
            });
            event.target.closest('.menu-item').classList.add('active');
        }
    </script>
</asp:Content>
