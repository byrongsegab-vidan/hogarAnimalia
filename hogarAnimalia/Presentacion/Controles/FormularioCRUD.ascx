<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormularioCRUD.ascx.cs" Inherits="hogarAnimalia.Presentacion.Controles.FormularioCRUD" %>

<style>
    .crud-container {
        padding: 20px;
        background: rgba(255, 255, 255, 0.05);
        border-radius: 10px;
        margin-bottom: 20px;
    }

    .crud-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 20px;
        padding-bottom: 10px;
        border-bottom: 2px solid #18d26e;
    }

    .crud-header h3 {
        color: #18d26e;
        margin: 0;
        font-size: 1.5rem;
    }

    .crud-buttons {
        display: flex;
        gap: 10px;
    }

    .crud-buttons .btn {
        padding: 8px 20px;
        border: none;
        border-radius: 5px;
        cursor: pointer;
        font-weight: bold;
        transition: all 0.3s;
    }

    .btn-agregar {
        background: #18d26e;
        color: white;
    }

    .btn-agregar:hover {
        background: #15b85a;
        transform: scale(1.05);
    }

    .btn-editar {
        background: #ffc107;
        color: #333;
    }

    .btn-editar:hover {
        background: #e0a800;
        transform: scale(1.05);
    }

    .btn-eliminar {
        background: #dc3545;
        color: white;
    }

    .btn-eliminar:hover {
        background: #c82333;
        transform: scale(1.05);
    }

    .crud-form {
        background: rgba(0, 0, 0, 0.3);
        padding: 20px;
        border-radius: 8px;
        margin-bottom: 20px;
    }

    .form-row {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
        gap: 15px;
        margin-bottom: 15px;
    }

    .form-group {
        display: flex;
        flex-direction: column;
    }

    .form-group label {
        color: #18d26e;
        margin-bottom: 5px;
        font-weight: bold;
    }

    .form-group input,
    .form-group select,
    .form-group textarea {
        padding: 10px;
        border: 1px solid #18d26e;
        border-radius: 5px;
        background: rgba(255, 255, 255, 0.1);
        color: white;
    }

    .form-group input:focus,
    .form-group select:focus,
    .form-group textarea:focus {
        outline: none;
        border-color: #18d26e;
        box-shadow: 0 0 5px rgba(24, 210, 110, 0.5);
    }

    .gridview-container {
        margin-top: 20px;
        overflow-x: auto;
    }

    .gridview-container table {
        width: 100%;
        border-collapse: collapse;
        background: rgba(0, 0, 0, 0.5);
    }

    .gridview-container th {
        background: #18d26e;
        color: white;
        padding: 12px;
        text-align: left;
        font-weight: bold;
    }

    .gridview-container td {
        padding: 10px;
        border-bottom: 1px solid rgba(255, 255, 255, 0.1);
        color: #ccc;
    }

    .gridview-container tr:hover {
        background: rgba(24, 210, 110, 0.1);
    }

    .btn-seleccionar {
        background: #007bff;
        color: white;
        border: none;
        padding: 5px 15px;
        border-radius: 3px;
        cursor: pointer;
        font-size: 0.9rem;
    }

    .btn-seleccionar:hover {
        background: #0056b3;
    }

    .mensaje-error {
        background: rgba(220, 53, 69, 0.2);
        color: #ff6b6b;
        padding: 10px;
        border-radius: 5px;
        margin-bottom: 15px;
        border-left: 4px solid #dc3545;
    }

    .mensaje-exito {
        background: rgba(24, 210, 110, 0.2);
        color: #18d26e;
        padding: 10px;
        border-radius: 5px;
        margin-bottom: 15px;
        border-left: 4px solid #18d26e;
    }

    .hidden {
        display: none;
    }
</style>

<div class="crud-container">
    <!-- Encabezado con título y botones -->
    <div class="crud-header">
        <h3 id="lblTitulo" runat="server">Gestión</h3>
        <div class="crud-buttons">
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-agregar" OnClick="btnAgregar_Click" />
            <asp:Button ID="btnEditar" runat="server" Text="Editar" CssClass="btn btn-editar hidden" OnClick="btnEditar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-eliminar" OnClick="btnEliminar_Click" />
        </div>
    </div>

    <!-- Mensajes -->
    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-error hidden"></asp:Label>
    <asp:Label ID="lblExito" runat="server" CssClass="mensaje-exito hidden"></asp:Label>

    <!-- Formulario -->
    <div class="crud-form" id="pnlFormulario" runat="server">
        <asp:PlaceHolder ID="phCampos" runat="server">
            <!-- Los campos se agregarán dinámicamente aquí -->
        </asp:PlaceHolder>
    </div>

    <!-- GridView -->
    <div class="gridview-container">
        <asp:GridView ID="gvDatos" runat="server" 
            AutoGenerateColumns="false"
            CssClass="table table-striped"
            OnRowCommand="gvDatos_RowCommand"
            AllowPaging="true"
            PageSize="10"
            OnPageIndexChanging="gvDatos_PageIndexChanging"
            EmptyDataText="No hay registros para mostrar.">
            <Columns>
                <!-- Las columnas se definirán dinámicamente -->
            </Columns>
            <PagerStyle CssClass="pagination" />
        </asp:GridView>
    </div>
</div>

<script type="text/javascript">
    // Función para cambiar de modo Agregar a Editar
    function cambiarModoEditar() {
        var btnAgregar = document.getElementById('<%= btnAgregar.ClientID %>');
        var btnEditar = document.getElementById('<%= btnEditar.ClientID %>');
        
        if (btnAgregar && btnEditar) {
            btnAgregar.classList.add('hidden');
            btnEditar.classList.remove('hidden');
        }
    }

    // Función para cambiar de modo Editar a Agregar
    function cambiarModoAgregar() {
        var btnAgregar = document.getElementById('<%= btnAgregar.ClientID %>');
        var btnEditar = document.getElementById('<%= btnEditar.ClientID %>');
        
        if (btnAgregar && btnEditar) {
            btnAgregar.classList.remove('hidden');
            btnEditar.classList.add('hidden');
        }
        
        // Limpiar campos del formulario
        limpiarFormulario();
    }

    // Función para limpiar todos los campos del formulario
    function limpiarFormulario() {
        var formulario = document.getElementById('<%= pnlFormulario.ClientID %>');
        if (formulario) {
            var inputs = formulario.querySelectorAll('input[type="text"], input[type="email"], input[type="number"], input[type="date"], textarea, select');
            inputs.forEach(function(input) {
                input.value = '';
                // Remover clases de error si existen
                input.classList.remove('error');
            });
        }
    }

    // Exponer funciones globalmente para uso desde code-behind
    window.cambiarModoEditar = cambiarModoEditar;
    window.cambiarModoAgregar = cambiarModoAgregar;
    window.limpiarFormulario = limpiarFormulario;
</script>
