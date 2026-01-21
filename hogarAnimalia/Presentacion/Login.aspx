<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="Login.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.Login"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <style>
        .login-page-wrapper {
            margin: -80px -15px 0 -15px;
            padding: 0;
            width: calc(100% + 30px);
            position: relative;
        }
        
        .login-container {
            min-height: calc(100vh);
            display: flex;
            margin: 0;
            padding: 0;
            width: 100%;
        }
        
        .login-left-panel {
            flex: 0 0 65%;
            background-size: cover;
            background-position: center;
            background-repeat: no-repeat;
            position: relative;
            display: flex;
            align-items: center;
            justify-content: center;
            min-height: 100%;
        }
        
        .login-left-panel::before {
            content: "";
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: rgba(0, 0, 0, 0.3);
            z-index: 1;
        }
        
        .login-left-content {
            position: relative;
            z-index: 2;
            text-align: center;
            color: white;
            padding: 40px;
        }
        
        .login-left-content h1 {
            font-size: 3.5rem;
            font-weight: bold;
            margin-bottom: 20px;
            color: white;
        }
        
        .login-left-content p {
            font-size: 1.2rem;
            line-height: 1.6;
            margin-bottom: 30px;
        }
        
        .login-right-panel {
            flex: 0 0 35%;
            background-color: #000000;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 60px 40px;
        }
        
        .login-form-container {
            width: 100%;
            max-width: 400px;
        }
        
        .login-form-container h2 {
            font-size: 2rem;
            font-weight: bold;
            margin-bottom: 10px;
            color: #ffffff;
        }
        
        .login-form-container .welcome-text {
            color: #cccccc;
            margin-bottom: 30px;
            font-size: 0.95rem;
        }
        
        .login-form-container .form-control {
            border: none;
            border-bottom: 2px solid #666666;
            border-radius: 0;
            padding: 15px 0;
            font-size: 1rem;
            margin-bottom: 25px;
            transition: border-color 0.3s;
            background-color: transparent;
            color: #ffffff;
        }
        
        .login-form-container .form-control::placeholder {
            color: #999999;
        }
        
        .login-form-container .form-control:focus {
            border-bottom-color: #18d26e;
            box-shadow: none;
            outline: none;
            color: #ffffff;
        }
        
        .login-form-container .btn-login {
            width: 100%;
            background-color: #333;
            color: white;
            padding: 15px;
            border: none;
            border-radius: 5px;
            font-size: 1rem;
            font-weight: 600;
            margin-top: 20px;
            margin-bottom: 20px;
            transition: background-color 0.3s;
        }
        
        .login-form-container .btn-login:hover {
            background-color: #18d26e;
            color: white;
        }
        
        .login-form-container .forgot-password {
            color: #cccccc;
            text-decoration: none;
            font-size: 0.9rem;
            display: block;
            text-align: center;
            margin-top: 20px;
        }
        
        .login-form-container .forgot-password:hover {
            color: #18d26e;
            text-decoration: underline;
        }
        
        .login-form-container .btn-create-account {
            display: inline-block;
            background-color: #18d26e;
            color: #ffffff;
            padding: 12px 30px;
            border: none;
            border-radius: 5px;
            font-size: 0.95rem;
            font-weight: 600;
            text-decoration: none;
            transition: background-color 0.3s;
        }
        
        .login-form-container .btn-create-account:hover {
            background-color: #15b85a;
            color: #ffffff;
            text-decoration: none;
        }
        
        @media (max-width: 992px) {
            .login-container {
                flex-direction: column;
            }
            
            .login-left-panel {
                flex: 0 0 40%;
                min-height: 300px;
            }
            
            .login-right-panel {
                flex: 0 0 60%;
            }
        }
        
        @media (max-width: 768px) {
            .login-left-panel {
                display: none;
            }
            
            .login-right-panel {
                flex: 1;
                padding: 40px 20px;
            }
        }
    </style>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="login-container">
        <!-- Panel Izquierdo - Imagen de Mascota -->
        <div class="login-left-panel" style="background-image: url('<%= ResolveUrl("~/Imagenes/img/hero-carousel/perrito_login.jpg") %>');">
            <div class="login-left-content">
                <h1>Hogar Animalia</h1>
                <p>Encuentra a tu compañero perfecto. Damos una segunda oportunidad a quienes más lo necesitan.</p>
            </div>
        </div>
        
        <!-- Panel Derecho - Formulario de Login -->
        <div class="login-right-panel">
            <div class="login-form-container">
                <h2>Iniciar Sesi&oacute;n</h2>
                <p class="welcome-text">Bienvenido de nuevo</p>
                
                <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger" style="display: block; margin-bottom: 15px;"></asp:Label>
                
                <div>
                    <div>
                        <asp:TextBox ID="txtCorreo" runat="server"
                            CssClass="form-control"
                            Placeholder="Correo electr&oacute;nico"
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
                    
                    <div>
                        <asp:TextBox ID="txtClave" runat="server"
                            TextMode="Password"
                            CssClass="form-control"
                            Placeholder="Contraseña"
                            MaxLength="50"></asp:TextBox>
                        
                        <asp:RequiredFieldValidator
                            ID="rfvClave"
                            runat="server"
                            ControlToValidate="txtClave"
                            ErrorMessage="Ingrese la contraseña"
                            CssClass="text-danger"
                            Display="Dynamic" />
                        
                        <asp:RegularExpressionValidator
                            ID="revClave"
                            runat="server"
                            ControlToValidate="txtClave"
                            ValidationExpression=".{6,}"
                            ErrorMessage="La contraseña debe tener al menos 6 caracteres"
                            CssClass="text-danger"
                            Display="Dynamic" />
                    </div>
                    
                    <asp:Button ID="btnLogin" runat="server"
                        Text="Ingresar"
                        CssClass="btn-login"
                        OnClick="btnLogin_Click" />
                    
                    <asp:Button ID="btnRecuperar" runat="server"
                        Text="Recuperar cuenta"
                        CssClass="btn btn-link"
                        Visible="false"
                        CausesValidation="false"
                        OnClick="btnRecuperar_Click" />
                </div>
                
                <a href="RecuperarPassword.aspx" class="forgot-password">¿Olvidaste tu contraseña? Haz clic aquí</a>
                
                <div style="margin-top: 30px; text-align: center;">
                    <a href="RegistroAdoptante.aspx" class="btn-create-account">Crear una cuenta</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
