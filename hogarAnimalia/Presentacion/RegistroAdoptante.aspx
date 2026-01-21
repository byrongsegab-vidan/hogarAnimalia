<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="RegistroAdoptante.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.RegistroAdoptante"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <style>
        .registro-page-wrapper {
            margin: -80px -15px 0 -15px;
            padding: 0;
            width: calc(100% + 30px);
            min-height: calc(100vh - 80px);
            display: flex;
            align-items: center;
            justify-content: center;
            position: relative;
            background-size: cover;
            background-position: center;
            background-repeat: no-repeat;
        }
        
        .registro-page-wrapper::before {
            content: "";
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: rgba(0, 0, 0, 0.5);
            z-index: 1;
        }
        
        .registro-container {
            position: relative;
            z-index: 2;
            width: 100%;
            max-width: 500px;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }
        
        .registro-right-panel {
            width: 100%;
            background-color: rgba(0, 0, 0, 0.85);
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 60px 40px;
            border-radius: 15px;
            box-shadow: 0 10px 40px rgba(0, 0, 0, 0.5);
            backdrop-filter: blur(10px);
        }
        
        .registro-form-container {
            width: 100%;
            max-width: 600px;
            max-height: 90vh;
            overflow-y: auto;
            padding-right: 10px;
        }
        
        .registro-form-container::-webkit-scrollbar {
            width: 8px;
        }
        
        .registro-form-container::-webkit-scrollbar-track {
            background: rgba(255, 255, 255, 0.1);
            border-radius: 10px;
        }
        
        .registro-form-container::-webkit-scrollbar-thumb {
            background: #18d26e;
            border-radius: 10px;
        }
        
        .form-section {
            margin-bottom: 30px;
        }
        
        .form-section-title {
            color: #18d26e;
            font-size: 1.1rem;
            font-weight: 600;
            margin-bottom: 15px;
            padding-bottom: 8px;
            border-bottom: 2px solid #18d26e;
        }
        
        .form-row {
            display: flex;
            gap: 15px;
            margin-bottom: 20px;
        }
        
        .form-row .form-group {
            flex: 1;
            margin-bottom: 0;
        }
        
        .registro-form-container h2 {
            font-size: 2rem;
            font-weight: bold;
            margin-bottom: 10px;
            color: #ffffff;
        }
        
        .registro-form-container .welcome-text {
            color: #cccccc;
            margin-bottom: 30px;
            font-size: 0.95rem;
        }
        
        .registro-form-container .form-group {
            position: relative;
            margin-bottom: 25px;
        }
        
        .registro-form-container .form-group i {
            position: absolute;
            left: 15px;
            top: 50%;
            transform: translateY(-50%);
            color: #999999;
            font-size: 1.1rem;
            z-index: 1;
        }
        
        .registro-form-container .form-control {
            border: 2px solid #333333;
            border-radius: 8px;
            padding: 15px 15px 15px 45px;
            font-size: 1rem;
            transition: border-color 0.3s, box-shadow 0.3s;
            background-color: #1a1a1a;
            color: #ffffff;
            width: 100%;
        }
        
        .registro-form-container .form-control::placeholder {
            color: #666666;
        }
        
        .registro-form-container .form-control:focus {
            border-color: #18d26e;
            box-shadow: 0 0 0 3px rgba(24, 210, 110, 0.1);
            outline: none;
            color: #ffffff;
            background-color: #1a1a1a;
        }
        
        .registro-form-container .form-control:focus + i,
        .registro-form-container .form-group:focus-within i {
            color: #18d26e;
        }
        
        .registro-form-container .form-check {
            margin-bottom: 20px;
            display: flex;
            align-items: center;
        }
        
        .registro-form-container .form-check-input {
            width: 20px;
            height: 20px;
            margin-right: 10px;
            cursor: pointer;
            accent-color: #18d26e;
        }
        
        .registro-form-container .form-check-label {
            color: #cccccc;
            font-size: 0.9rem;
            cursor: pointer;
        }
        
        .registro-form-container .btn-registrar {
            width: 100%;
            background: linear-gradient(135deg, #18d26e 0%, #15b85a 100%);
            color: white;
            padding: 18px;
            border: none;
            border-radius: 8px;
            font-size: 1.1rem;
            font-weight: 700;
            letter-spacing: 1px;
            text-transform: uppercase;
            margin-top: 10px;
            margin-bottom: 20px;
            transition: all 0.3s;
            box-shadow: 0 4px 15px rgba(24, 210, 110, 0.3);
        }
        
        .registro-form-container .btn-registrar:hover {
            background: linear-gradient(135deg, #15b85a 0%, #18d26e 100%);
            box-shadow: 0 6px 20px rgba(24, 210, 110, 0.4);
            transform: translateY(-2px);
        }
        
        .registro-form-container .btn-registrar:active {
            transform: translateY(0);
        }
        
        .registro-form-container .back-to-login {
            color: #cccccc;
            text-decoration: none;
            font-size: 0.9rem;
            display: block;
            text-align: center;
            margin-top: 20px;
        }
        
        .registro-form-container .back-to-login:hover {
            color: #18d26e;
            text-decoration: underline;
        }
        
        @media (max-width: 768px) {
            .registro-container {
                max-width: 95%;
                padding: 10px;
            }
            
            .registro-right-panel {
                padding: 40px 20px;
            }
            
            .registro-form-container h2 {
                font-size: 1.8rem;
            }
        }
    </style>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="registro-page-wrapper" style="background-image: url('<%= ResolveUrl("~/Imagenes/img/hero-carousel/perrito_login.jpg") %>');">
        <div class="registro-container">
            <!-- Formulario de Registro Centrado -->
            <div class="registro-right-panel">
            <div class="registro-form-container">
                <h2 style="text-align: center; font-size: 2.2rem; letter-spacing: 2px; margin-bottom: 30px;">CREAR CUENTA</h2>
                
                <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger" style="display: block; margin-bottom: 20px; text-align: center;"></asp:Label>
                
                <div>
                    <!-- SECCIÓN 1: DATOS PERSONALES BÁSICOS -->
                    <div class="form-section">
                        <h3 class="form-section-title">Datos Personales</h3>
                        
                        <div class="form-row">
                            <div class="form-group">
                                <i class="bi bi-person-fill"></i>
                            <asp:TextBox ID="txtNombre" runat="server"
                                CssClass="form-control"
                                Placeholder="Nombre"
                                MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNombre" runat="server"
                                ControlToValidate="txtNombre" ErrorMessage="Requerido"
                                CssClass="text-danger" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="revNombre" runat="server"
                                ControlToValidate="txtNombre"
                                ValidationExpression="^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]{2,50}$"
                                ErrorMessage="Solo letras y espacios (2-50 caracteres)"
                                CssClass="text-danger" Display="Dynamic" />
                            </div>
                            
                            <div class="form-group">
                                <i class="bi bi-person-fill"></i>
                            <asp:TextBox ID="txtApellido" runat="server"
                                CssClass="form-control"
                                Placeholder="Apellido"
                                MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvApellido" runat="server"
                                ControlToValidate="txtApellido" ErrorMessage="Requerido"
                                CssClass="text-danger" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="revApellido" runat="server"
                                ControlToValidate="txtApellido"
                                ValidationExpression="^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]{2,50}$"
                                ErrorMessage="Solo letras y espacios (2-50 caracteres)"
                                CssClass="text-danger" Display="Dynamic" />
                            </div>
                        </div>
                        
                        <div class="form-group">
                            <i class="bi bi-calendar-event"></i>
                            <asp:TextBox ID="txtFechaNacimiento" runat="server"
                                CssClass="form-control"
                                TextMode="Date"
                                Placeholder="Fecha de nacimiento"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvFechaNacimiento" runat="server"
                                ControlToValidate="txtFechaNacimiento" ErrorMessage="Requerido"
                                CssClass="text-danger" Display="Dynamic" />
                        </div>
                        
                        <div class="form-group">
                            <i class="bi bi-envelope-fill"></i>
                            <asp:TextBox ID="txtCorreo" runat="server"
                                CssClass="form-control"
                                Placeholder="Correo electrónico"
                                TextMode="Email"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCorreo" runat="server"
                                ControlToValidate="txtCorreo" ErrorMessage="Requerido"
                                CssClass="text-danger" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="revCorreo" runat="server"
                                ControlToValidate="txtCorreo"
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                ErrorMessage="Correo inválido" CssClass="text-danger" Display="Dynamic" />
                        </div>
                        
                        <div class="form-group">
                            <i class="bi bi-image"></i>
                            <asp:FileUpload ID="fileFotoPerfil" runat="server"
                                CssClass="form-control"
                                accept="image/*" />
                            <small style="color: #999; font-size: 0.85rem;">Foto de perfil (opcional)</small>
                        </div>
                    </div>
                    
                    <!-- SECCIÓN 2: SEGURIDAD -->
                    <div class="form-section">
                        <h3 class="form-section-title">Seguridad</h3>
                        
                        <div class="form-group">
                            <i class="bi bi-lock-fill"></i>
                            <asp:TextBox ID="txtClave" runat="server"
                                TextMode="Password"
                                CssClass="form-control"
                                Placeholder="Contrase&ntilde;a"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvClave" runat="server"
                                ControlToValidate="txtClave" ErrorMessage="Requerido"
                                CssClass="text-danger" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="revClave" runat="server"
                                ControlToValidate="txtClave" ValidationExpression=".{6,}"
                                ErrorMessage="M&iacute;nimo 6 caracteres" CssClass="text-danger" Display="Dynamic" />
                        </div>
                        
                        <div class="form-group">
                            <i class="bi bi-lock-fill"></i>
                            <asp:TextBox ID="txtConfirmarClave" runat="server"
                                TextMode="Password"
                                CssClass="form-control"
                                Placeholder="Confirmar contrase&ntilde;a"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvConfirmarClave" runat="server"
                                ControlToValidate="txtConfirmarClave" ErrorMessage="Requerido"
                                CssClass="text-danger" Display="Dynamic" />
                            <asp:CompareValidator ID="cvConfirmarClave" runat="server"
                                ControlToValidate="txtConfirmarClave" ControlToCompare="txtClave"
                                Operator="Equal" ErrorMessage="No coinciden"
                                CssClass="text-danger" Display="Dynamic" />
                        </div>
                    </div>
                    
                    <!-- SECCIÓN 3: DIRECCIÓN -->
                    <div class="form-section">
                        <h3 class="form-section-title">Direcci&oacute;n</h3>
                        
                        <div class="form-group">
                            <i class="bi bi-geo-alt"></i>
                            <asp:TextBox ID="txtSectorDomicilio" runat="server"
                                CssClass="form-control"
                                Placeholder="Sector de domicilio"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <div class="form-group">
                                <i class="bi bi-signpost"></i>
                                <asp:TextBox ID="txtCallePrincipal" runat="server"
                                    CssClass="form-control"
                                    Placeholder="Calle principal"></asp:TextBox>
                            </div>
                            
                            <div class="form-group">
                                <i class="bi bi-signpost-2"></i>
                                <asp:TextBox ID="txtCalleSecundaria" runat="server"
                                    CssClass="form-control"
                                    Placeholder="Calle secundaria"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="form-group">
                            <i class="bi bi-house-door"></i>
                            <asp:TextBox ID="txtNumeroCasa" runat="server"
                                CssClass="form-control"
                                Placeholder="N&uacute;mero de casa"></asp:TextBox>
                        </div>
                        
                        <div class="form-group">
                            <i class="bi bi-geo-alt-fill"></i>
                            <asp:TextBox ID="txtReferenciaUbicacion" runat="server"
                                CssClass="form-control"
                                TextMode="MultiLine"
                                Rows="2"
                                Placeholder="Referencia de ubicaci&oacute;n"></asp:TextBox>
                        </div>
                    </div>
                    
                    <!-- SECCIÓN 4: CONTACTO Y TRABAJO -->
                    <div class="form-section">
                        <h3 class="form-section-title">Contacto y Trabajo</h3>
                        
                        <div class="form-group">
                            <i class="bi bi-telephone-fill"></i>
                            <asp:TextBox ID="txtTelefonoContacto" runat="server"
                                CssClass="form-control"
                                Placeholder="Tel&eacute;fono de contacto"
                                TextMode="Phone"
                                MaxLength="15"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTelefonoContacto" runat="server"
                                ControlToValidate="txtTelefonoContacto" ErrorMessage="Requerido"
                                CssClass="text-danger" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="revTelefonoContacto" runat="server"
                                ControlToValidate="txtTelefonoContacto"
                                ValidationExpression="^[\d\s\-\(\)]{7,15}$"
                                ErrorMessage="Tel&eacute;fono inv&aacute;lido (7-15 d&iacute;gitos)"
                                CssClass="text-danger" Display="Dynamic" />
                        </div>
                        
                        <div class="form-group">
                            <i class="bi bi-briefcase"></i>
                            <asp:TextBox ID="txtOcupacion" runat="server"
                                CssClass="form-control"
                                Placeholder="Ocupaci&oacute;n"></asp:TextBox>
                        </div>
                        
                        <div class="form-group">
                            <i class="bi bi-building"></i>
                            <asp:TextBox ID="txtLugarTrabajo" runat="server"
                                CssClass="form-control"
                                Placeholder="Lugar de trabajo"></asp:TextBox>
                        </div>
                        
                        <div class="form-group">
                            <i class="bi bi-cash-stack"></i>
                            <asp:TextBox ID="txtIngresosMensuales" runat="server"
                                CssClass="form-control"
                                TextMode="Number"
                                step="0.01"
                                min="0"
                                Placeholder="Ingresos mensuales"></asp:TextBox>
                        </div>
                    </div>
                    
                    <!-- SECCIÓN 5: INFORMACIÓN ADICIONAL -->
                    <div class="form-section">
                        <h3 class="form-section-title">Información Adicional</h3>
                        
                        <div class="form-group">
                            <i class="bi bi-people"></i>
                            <asp:TextBox ID="txtComposicionFamiliar" runat="server"
                                CssClass="form-control"
                                TextMode="MultiLine"
                                Rows="3"
                                Placeholder="Composición familiar"></asp:TextBox>
                        </div>
                        
                        <div class="form-check">
                            <asp:RadioButton ID="rbTieneMascotasSi" runat="server" 
                                GroupName="TieneMascotas" CssClass="form-check-input" />
                            <asp:Label ID="lblTieneMascotasSi" runat="server" 
                                CssClass="form-check-label" 
                                AssociatedControlID="rbTieneMascotasSi" 
                                Text="Sí, tengo otras mascotas"></asp:Label>
                        </div>
                        
                        <div class="form-check">
                            <asp:RadioButton ID="rbTieneMascotasNo" runat="server" 
                                GroupName="TieneMascotas" CssClass="form-check-input" Checked="true" />
                            <asp:Label ID="lblTieneMascotasNo" runat="server" 
                                CssClass="form-check-label" 
                                AssociatedControlID="rbTieneMascotasNo" 
                                Text="No tengo otras mascotas"></asp:Label>
                        </div>
                    </div>
                    
                    <!-- Botón Registrar -->
                    <asp:Button ID="btnRegistrar" runat="server"
                        Text="REGISTRAR"
                        CssClass="btn-registrar"
                        OnClick="btnRegistrar_Click" />
                </div>
                
                <a href="Login.aspx" class="back-to-login">¿Ya tienes cuenta? Inicia sesión</a>
            </div>
        </div>
    </div>
    </div>
</asp:Content>
