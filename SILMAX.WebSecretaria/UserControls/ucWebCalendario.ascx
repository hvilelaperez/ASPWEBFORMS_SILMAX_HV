<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucWebCalendario.ascx.vb"
    Inherits="UserControls_ucWebCalendario" %>
<table style="width: 15px; height: 15px" cellpadding="0" cellspacing="0" border="0">
    <tr>
        <td>
            <asp:TextBox ID="txtFechaSeleccionada" runat="server" MaxLength="10"></asp:TextBox>
        </td>
        <td>&nbsp;</td>
        <td>
            <asp:Image ID="ImagenCalendar" runat="server" ImageUrl="~/Images/calendar/cal.gif" />
        </td>
        <td>
            <asp:RequiredFieldValidator ID="rfvFechaSeleccionada" runat="server" ControlToValidate="txtFechaSeleccionada">*</asp:RequiredFieldValidator>
        </td>
    </tr>
</table>
