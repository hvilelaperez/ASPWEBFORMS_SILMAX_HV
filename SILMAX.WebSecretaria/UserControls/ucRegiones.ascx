<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucRegiones.ascx.vb" Inherits="UserControls_ucRegiones" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
    <tr>
        <td style="width: 100px" align="right">
            <asp:Label ID="lblRegiones" runat="server" Text="Region:" CssClass="TextoEtiqueta"></asp:Label>
        </td>
        <td>
            <asp:DropDownList ID="ddlRegion" runat="server" Width="200px" AutoPostBack="True"
                CssClass="TextoDetalle"></asp:DropDownList>
        </td>
    </tr>
    <tr style="height: 2px">
        <td>
        </td>
        <td>
        </td>
    </tr>
    <tr>
        <td style="width: 100px" align="right">
            <asp:Label ID="lblDepartamento" runat="server" Text="Departamento:" CssClass="TextoEtiqueta"></asp:Label></td>
        <td>
            <asp:DropDownList ID="ddlDepartamento" runat="server" Width="200px" AutoPostBack="True"
                CssClass="TextoDetalle"></asp:DropDownList>
        </td>
    </tr>
    <tr style="height: 2px">
        <td>
        </td>
        <td>
        </td>
    </tr>
    <tr>
        <td style="width: 100px" align="right">
            <asp:Label ID="lblProvincia" runat="server" Text="Provincia:" CssClass="TextoEtiqueta"></asp:Label></td>
        <td>
            <asp:DropDownList ID="ddlProvincia" runat="server" Width="200px" AutoPostBack="True" CssClass="TextoDetalle">
            </asp:DropDownList>
        </td>
    </tr>
    <tr style="height: 2px">
        <td>
        </td>
        <td>
        </td>
    </tr>
    <tr>
        <td style="width: 100px" align="right">
            <asp:Label ID="lblDistrito" runat="server" Text="Distrito:" CssClass="TextoEtiqueta"></asp:Label></td>
        <td>
            <asp:DropDownList ID="ddlDistrito" runat="server" Width="200px" CssClass="TextoDetalle"></asp:DropDownList>
        </td>
    </tr>
</table>
<script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
</script>
