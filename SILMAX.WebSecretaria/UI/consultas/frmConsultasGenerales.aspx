<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmConsultasGenerales.aspx.vb"
    Inherits="UI_consultas_frmConsultasGenerales" %>

<%@ Register Src="../../UserControls/ucConsultaGeneralEgresos.ascx" TagName="ucConsultaGeneralEgresos"
    TagPrefix="uc9" %>

<%@ Register Src="../../UserControls/ucConsultaGeneralNotas.ascx" TagName="ucConsultaGeneralNotas"
    TagPrefix="uc8" %>

<%@ Register Src="../../UserControls/ucConsultaGeneralEmbargos.ascx" TagName="ucConsultaGeneralEmbargos"
    TagPrefix="uc7" %>
<%@ Register Src="../../UserControls/ucConsultaGeneralPrefactura.ascx" TagName="ucConsultaGeneralPrefactura"
    TagPrefix="uc6" %>
<%@ Register Src="../../UserControls/ucConsultaGeneralExpedientes.ascx" TagName="ucConsultaGeneralExpedientes"
    TagPrefix="uc5" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();"
    onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr valign="top" align="left">
                <td valign="top" align="left">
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
                                        <td>
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 450px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 450px">
                                            <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                                text-align: left">
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <!-- Titulo de la tabla -->
                                                            <tr>
                                                                <td align="center" style="width: 100%">
                                                                    <table class="TablaFilaTitulo" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal" Width="404px">CONSULTAS GENERALES</asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" align="left">
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td align="right" style="height: 10px" colspan="2">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 35%; height: 20px">
                                                                                <asp:Label ID="lblEntidadAdministrativa" runat="server" CssClass="TextoEtiqueta"
                                                                                    Text="Consulta:"></asp:Label></td>
                                                                            <td style="width: 85%; height: 20px">
                                                                                <asp:DropDownList ID="ddlConsulta" runat="server" CssClass="TextoEstandar" Width="400px"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="height: 20px" colspan="2">
                                                                                <hr />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" style="width: 100%; height: 20px" valign="top">
                                                                                <asp:MultiView ID="mvConsultasGenerales" runat="server">
                                                                                    <asp:View ID="ViewEgresos" runat="server">
                                                                                        <uc9:ucConsultaGeneralEgresos ID="UcConsultaGeneralEgresos1" runat="server" />
                                                                                    </asp:View>
                                                                                    <asp:View ID="ViewExpedientes" runat="server">
                                                                                        <uc5:ucConsultaGeneralExpedientes ID="UcConsultaGeneralExpedientes1" runat="server" />
                                                                                    </asp:View>
                                                                                    <asp:View ID="ViewExpedientesEmbargos" runat="server">
                                                                                        <uc7:ucConsultaGeneralEmbargos ID="UcConsultaGeneralEmbargos1" runat="server" />
                                                                                    </asp:View>
                                                                                    <asp:View ID="ViewNotas" runat="server">
                                                                                        <uc8:ucConsultaGeneralNotas id="UcConsultaGeneralNotas1" runat="server">
                                                                                        </uc8:ucConsultaGeneralNotas>
                                                                                    </asp:View>
                                                                                    <asp:View ID="ViewPreFacturaPorAsesores" runat="server">
                                                                                        <uc6:ucConsultaGeneralPrefactura ID="UcConsultaGeneralPrefactura1" runat="server" />
                                                                                    </asp:View>
                                                                                </asp:MultiView>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <!--  Progress -->
                                                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                                                        ShowSummary="False" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 50px; vertical-align: top">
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
