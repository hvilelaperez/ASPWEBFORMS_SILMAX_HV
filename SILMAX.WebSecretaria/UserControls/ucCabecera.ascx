<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucCabecera.ascx.vb" Inherits="UserControls_ucCabecera" %>
<%@ Register Assembly="skmMenu" Namespace="skmMenu" TagPrefix="cc1" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; height: 90px">
    <tr style="height: 70px; background-color: #00086B">
        <td>
            <asp:Image ID="imgCabecera" runat="server" ImageUrl="~/Images/Header/imgCabecera.jpg" /></td>
    </tr>
    <tr style="height: 5px; background-color: #c7ee01">
        <td>
        </td>
    </tr>
    <tr style="height: 15px">
        <td style="text-align: left; background-color: #eeeeee">
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td style="text-align:left">
                        <cc1:menu id="skmMenu1" cssclass="MENUmenuStyle" runat="server" clicktoopen="False"
                            defaultresolveurl="True" defaultcssclass="MENUmenuitem" submenucssclass="MENUsubMenuItem"
                            submenucssclass-length="11" gridlines="None" zindex="1000" highlighttopmenu="True"
                            defaultmouseovercssclass="MENUmouseover" defaultmouseovercssclass-length="13"
                            defaultcssclass-length="8" height="1px"></cc1:menu>
                    </td>
                    <td style="width:100px">
                        <asp:LinkButton ID="lnkbtnCerrarSession" runat="server" CausesValidation="False"
                            CssClass="TextoEtiqueta" Width="95px" Font-Overline="False" Font-Underline="True">Cerrar Session</asp:LinkButton></td>
                    <td style="width: 20px">
                        <asp:ImageButton ID="ibtnPaginaAnterior" runat="server" AlternateText="Atras" CausesValidation="False"
                            CssClass="TextoAzulNegrita" Visible="false" ImageUrl="~/Images/Header/btnPaginaAtras1.jpg"
                            ToolTip="Página Anterior" Width="20px" />
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
