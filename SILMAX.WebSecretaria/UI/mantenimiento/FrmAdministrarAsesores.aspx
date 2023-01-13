<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FrmAdministrarAsesores.aspx.vb" Inherits="UI_mantenimiento_FrmAdministrarAsesores" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body style="margin-bottom: 0; margin-left: 0; margin-right: 0; margin-top: 0;" class="body">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr>
                <td>
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
                        text-align: center">
                        <tr>
                            <td style="width: 5px">
                            </td>
                            <td>
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center">
                                    <tr style="height: 90px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td style="height: 80px">
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 360px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 360px">
                                            <table id="tContenido" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                                text-align: left">
                                                <tr>
                                                    <td style="height: 18px" align="left" valign="top">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td colspan="2" style="width: 100%">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 10%" align="right">
                                                                    <asp:Label ID="lblNombre" runat="server" Text="Nombre:"></asp:Label></td>
                                                                <td style="width: 90%">
                                                                    <asp:TextBox ID="TextBox1" runat="server" Width="394px"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 10%" align="right">
                                                                    <asp:Label ID="lblDireccion" runat="server" Text="Direcci&oacute;n:"></asp:Label></td>
                                                                <td style="width: 90%">
                                                                    <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 10%" align="right">
                                                                    <asp:Label ID="lblTelefono" runat="server" Text="Tel&eacute;fono:"></asp:Label></td>
                                                                <td style="width: 90%">
                                                                    <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 10%" align="right">
                                                                    <asp:Label ID="lblRuc" runat="server" Text="RUC:"></asp:Label></td>
                                                                <td style="width: 90%">
                                                                    <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 10%" align="right" valign="top">
                                                                    <asp:Label ID="lblUbigeo" runat="server" Text="Ubigeo:"></asp:Label></td>
                                                                <td style="width: 90%">
                                                                    
                                                                    
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 10%">
                                                                </td>
                                                                <td style="width: 90%">
                                                                    <asp:Button ID="Button1" runat="server" Text="Button" /></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 60px; vertical-align: top">
                                        <!--Region del Pie de Pagina-->
                                        <td>
                                            <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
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
