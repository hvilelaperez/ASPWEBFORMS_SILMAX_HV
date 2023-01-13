<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmAdministrarAreaGestionResultadoProcesal.aspx.vb" Inherits="UI_mantenimiento_frmAdministrarAreaGestionResultadoProcesal" %>

<%@ Register Src="../../UserControls/ucAreaGestionTipoExpedienteResultadoProcesal.ascx" TagName="ucAreaGestionTipoExpedienteResultadoProcesal" TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucAreaGestionTipoExpedienteFormaFinalizacion.ascx" TagName="ucAreaGestionTipoExpedienteFormaFinalizacion" TagPrefix="uc3" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">



<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body class="body" style="margin-bottom: 0; margin-left: 0; margin-right: 0; margin-top: 0;background-color: #f3f3ff">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr valign="top">
                <td valign="top">
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1000px;
                        text-align: center">
                        <tr valign="top">
                            <td style="width: 5px">
                            </td>
                            <td valign="top">
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center">
                                    <tr style="height: 80px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td id="cCabecera" style="height: 80px">
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 428px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 424px" valign="top">
                                            <table id="tContenido" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                                text-align: left">
                                                <tr valign="top">
                                                    <td >
                                                        <uc4:ucAreaGestionTipoExpedienteResultadoProcesal id="UcAreaGestionTipoExpedienteResultadoProcesal1"
                                                            runat="server">
                                                        </uc4:ucAreaGestionTipoExpedienteResultadoProcesal></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 60px; vertical-align: top">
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
