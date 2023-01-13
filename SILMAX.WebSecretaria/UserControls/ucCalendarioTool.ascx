<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucCalendarioTool.ascx.vb"
    Inherits="UserControls_ucCalendarioTool" %>
<table style="width: 15px; height: 15px" cellpadding="0" cellspacing="0" border="0">
    <tr>
        <td>
            <asp:TextBox ID="txtFechaSeleccionada" runat="server" CssClass="TextoEstandar" Width="70px"
                MaxLength="10"></asp:TextBox><asp:RequiredFieldValidator ID="rfvFechaSeleccionada"
                    runat="server" ControlToValidate="txtFechaSeleccionada" Enabled="False">*</asp:RequiredFieldValidator>
            <%--<ajaxtoolkit:calendarextender id="CalendarExtender1" runat="server" animated="False"
                firstdayofweek="Monday" format="dd/MM/yyyy" targetcontrolid="txtFechaSeleccionada">
            </ajaxtoolkit:calendarextender>--%>
        </td>
    </tr>
</table>
