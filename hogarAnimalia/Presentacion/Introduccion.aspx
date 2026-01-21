<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="Introduccion.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.Introduccion"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <style>
        .intro-container {
            min-height: 100vh;
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            position: relative;
            overflow: hidden;
        }

        .intro-overlay {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.3);
            z-index: 1;
        }

        .intro-content {
            position: relative;
            z-index: 2;
            text-align: center;
            color: white;
            padding: 20px;
        }

        .intro-logo {
            font-size: 4rem;
            margin-bottom: 20px;
            animation: fadeInDown 1s ease-out;
        }

        .intro-title {
            font-size: 3rem;
            font-weight: bold;
            margin-bottom: 20px;
            animation: fadeInUp 1s ease-out 0.3s both;
        }

        .intro-subtitle {
            font-size: 1.5rem;
            margin-bottom: 40px;
            opacity: 0.9;
            animation: fadeInUp 1s ease-out 0.6s both;
        }

        .intro-description {
            font-size: 1.1rem;
            max-width: 600px;
            margin: 0 auto 40px;
            line-height: 1.6;
            animation: fadeInUp 1s ease-out 0.9s both;
        }

        .intro-button {
            padding: 15px 40px;
            font-size: 1.2rem;
            background: #18d26e;
            color: white;
            border: none;
            border-radius: 50px;
            cursor: pointer;
            transition: all 0.3s;
            text-decoration: none;
            display: inline-block;
            animation: fadeInUp 1s ease-out 1.2s both, pulse 2s ease-in-out infinite 2s;
        }

        .intro-button:hover {
            background: #15b85a;
            transform: scale(1.05);
            box-shadow: 0 10px 30px rgba(24, 210, 110, 0.4);
        }

        @keyframes fadeInDown {
            from {
                opacity: 0;
                transform: translateY(-30px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        @keyframes fadeInUp {
            from {
                opacity: 0;
                transform: translateY(30px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        @keyframes pulse {
            0%, 100% {
                transform: scale(1);
            }
            50% {
                transform: scale(1.05);
            }
        }

        .intro-particles {
            position: absolute;
            width: 100%;
            height: 100%;
            z-index: 1;
        }

        .particle {
            position: absolute;
            background: rgba(255, 255, 255, 0.3);
            border-radius: 50%;
            animation: float 15s infinite ease-in-out;
        }

        @keyframes float {
            0%, 100% {
                transform: translateY(0) translateX(0);
            }
            25% {
                transform: translateY(-20px) translateX(10px);
            }
            50% {
                transform: translateY(-40px) translateX(-10px);
            }
            75% {
                transform: translateY(-20px) translateX(5px);
            }
        }

        @media (max-width: 768px) {
            .intro-title {
                font-size: 2rem;
            }
            .intro-subtitle {
                font-size: 1.2rem;
            }
            .intro-logo {
                font-size: 3rem;
            }
        }
    </style>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="intro-container">
        <div class="intro-overlay"></div>
        
        <!-- Partículas decorativas -->
        <div class="intro-particles">
            <div class="particle" style="width: 20px; height: 20px; left: 10%; top: 20%; animation-delay: 0s;"></div>
            <div class="particle" style="width: 15px; height: 15px; left: 80%; top: 30%; animation-delay: 2s;"></div>
            <div class="particle" style="width: 25px; height: 25px; left: 50%; top: 60%; animation-delay: 4s;"></div>
            <div class="particle" style="width: 18px; height: 18px; left: 20%; top: 80%; animation-delay: 6s;"></div>
            <div class="particle" style="width: 22px; height: 22px; left: 70%; top: 10%; animation-delay: 8s;"></div>
        </div>

        <div class="intro-content">
            <div class="intro-logo">
                <i class="bi bi-heart-fill"></i>
            </div>
            
            <h1 class="intro-title">Hogar Animalia</h1>
            
            <p class="intro-subtitle">Sistema de Gestión de Adopción de Mascotas</p>
            
            <p class="intro-description">
                Bienvenido a nuestro sistema integral para la gestión de adopciones de mascotas. 
                Aquí encontrarás todas las herramientas necesarias para conectar animales con familias 
                amorosas y responsables.
            </p>
            
            <a href="Login.aspx" class="intro-button" id="btnComenzar" runat="server">
                Comenzar
            </a>
        </div>
    </div>

    <script type="text/javascript">
        // Auto-redirección después de 8 segundos
        setTimeout(function() {
            window.location.href = 'Login.aspx';
        }, 8000);

        // Contador visual opcional
        var countdown = 8;
        var countdownElement = document.createElement('div');
        countdownElement.style.cssText = 'position: absolute; bottom: 20px; right: 20px; color: white; font-size: 0.9rem; z-index: 3;';
        document.querySelector('.intro-container').appendChild(countdownElement);

        var interval = setInterval(function() {
            countdown--;
            countdownElement.textContent = 'Redirigiendo en ' + countdown + ' segundos...';
            if (countdown <= 0) {
                clearInterval(interval);
            }
        }, 1000);
    </script>
</asp:Content>
