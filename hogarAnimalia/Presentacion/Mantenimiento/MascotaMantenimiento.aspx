<%@ Page Language="C#" MasterPageFile="~/MasterPages/Site.Master"
    AutoEventWireup="true" CodeBehind="MascotaMantenimiento.aspx.cs"
    Inherits="hogarAnimalia.Presentacion.Mantenimiento.MascotaMantenimiento"
    ResponseEncoding="utf-8"
    ContentType="text/html; charset=utf-8" %>

<%@ Register Src="~/Presentacion/Controles/FormularioCRUD.ascx" TagPrefix="uc" TagName="FormularioCRUD" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <uc:FormularioCRUD ID="crudMascota" runat="server" />
    </div>
</asp:Content>
