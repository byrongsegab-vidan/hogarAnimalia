<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GenerarContrasenaCifrada.aspx.cs" Inherits="hogarAnimalia.Utilidades.GenerarContrasenaCifrada" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Generar Contraseña Cifrada para SQL</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            max-width: 800px;
            margin: 50px auto;
            padding: 20px;
            background-color: #f5f5f5;
        }
        .container {
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
        h1 {
            color: #333;
            border-bottom: 2px solid #4CAF50;
            padding-bottom: 10px;
        }
        .form-group {
            margin-bottom: 20px;
        }
        label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
            color: #555;
        }
        input[type="text"], input[type="password"] {
            width: 100%;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 4px;
            font-size: 14px;
            box-sizing: border-box;
        }
        .btn {
            background-color: #4CAF50;
            color: white;
            padding: 12px 24px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 16px;
            margin-right: 10px;
        }
        .btn:hover {
            background-color: #45a049;
        }
        .result {
            margin-top: 20px;
            padding: 15px;
            background-color: #e8f5e9;
            border-left: 4px solid #4CAF50;
            border-radius: 4px;
        }
        .sql-code {
            background-color: #f4f4f4;
            padding: 15px;
            border-radius: 4px;
            font-family: 'Courier New', monospace;
            font-size: 13px;
            margin-top: 10px;
            white-space: pre-wrap;
            word-wrap: break-word;
            border: 1px solid #ddd;
        }
        .info {
            background-color: #e3f2fd;
            padding: 15px;
            border-left: 4px solid #2196F3;
            border-radius: 4px;
            margin-bottom: 20px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>🔐 Generar Contraseña Cifrada para SQL INSERT</h1>
            
            <div class="info">
                <strong>Instrucciones:</strong><br />
                1. Ingresa la contraseña en texto plano<br />
                2. Haz clic en "Generar SQL INSERT"<br />
                3. Copia el script SQL generado<br />
                4. Ejecuta el script en SQL Server Management Studio
            </div>

            <div class="form-group">
                <label for="txtPassword">Contraseña (texto plano):</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Ingresa la contraseña deseada"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Button ID="btnGenerar" runat="server" Text="Generar SQL INSERT" CssClass="btn" OnClick="btnGenerar_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn" OnClick="btnLimpiar_Click" style="background-color: #f44336;" />
            </div>

            <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" ForeColor="Green" Visible="false"></asp:Label>

            <asp:Panel ID="pnlResultado" runat="server" Visible="false" CssClass="result">
                <h3>✅ Script SQL Generado:</h3>
                <div class="sql-code">
                    <asp:Literal ID="litSQL" runat="server"></asp:Literal>
                </div>
                <p><strong>Nota:</strong> Copia y ejecuta este script en SQL Server Management Studio para insertar un usuario con la contraseña ya cifrada.</p>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
