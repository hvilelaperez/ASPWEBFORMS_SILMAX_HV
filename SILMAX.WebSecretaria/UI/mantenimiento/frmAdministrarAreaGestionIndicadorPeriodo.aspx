<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmAdministrarAreaGestionIndicadorPeriodo.aspx.vb" Inherits="UI_mantenimiento_frmAdministrarAreaGestionIndicadorPeriodo" %>
<%@ Register Src="../../UserControls/UcAreaGestionTipoExpedienteIndicadorPeriodo.ascx" TagName="UcAreaGestionTipoExpedienteIndicadorPeriodo" TagPrefix="uc3" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">



<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body class="body" >
    <form id="form1" runat="server">
         <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr valign="top">
                <td>
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
                        text-align: center">
                        <tr valign="top">
                            <td>
                            </td>
                            <td valign="top">
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center">
                                    <tr>
                                        <!--Region de la Cabecera-->
                                        <td id="cCabecera">
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table id="tContenido" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                                text-align: left">
                                                <tr valign="top">
                                                    <td>
                                                        &nbsp;
                                                        <uc3:UcAreaGestionTipoExpedienteIndicadorPeriodo id="UcAreaGestionTipoExpedienteIndicadorPeriodo1"
                                                            runat="server">
                                                        </uc3:UcAreaGestionTipoExpedienteIndicadorPeriodo></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr >
                                        <!--Region del Pie de Pagina-->
                                        <td id="cPiePagina">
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
