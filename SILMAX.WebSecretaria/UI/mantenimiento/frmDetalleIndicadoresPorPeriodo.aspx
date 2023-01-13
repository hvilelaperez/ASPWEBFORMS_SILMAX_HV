<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleIndicadoresPorPeriodo.aspx.vb" Inherits="UI_mantenimiento_frmDetalleIndicadoresPorPeriodo" %>
 <%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center;
            vertical-align: text-top">
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                                    <tr style="vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                                                <tr class="TablaFilaTitulo">
                                                    <td align="center">
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">INDICADORES POR TIPO DE EPEDIENTE</asp:Label></td>
                                                </tr>
                                                <tr style="height: 15px">
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" cellspacing="0" style="width: 100%" border="0">
                                                            <tr>
                                                                <td style="width: 80px; text-align: right; height: 19px;">
                                                                    </td>
                                                                <td style="height: 19px">
                                                                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label></td>
                                                            </tr>
                                                            <tr style="height: 30px">
                                                                <td style="width: 80px; text-align: right">
                                                                    </td>
                                                                <td>
                                                                    &nbsp;<asp:Label ID="Label2" runat="server" Text="Label"></asp:Label></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" style="width: 100%; height: 30px" cellspacing="0" border="0">
                                                            <tr>
                                                                <td style="text-align: right; width: 250px; height: 30px;">
                                                                    </td>
                                                                <td style="width: 20px; height: 30px;">
                                                                </td>
                                                                <td style="text-align: left; height: 30px;">
                                                                    &nbsp;</td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
