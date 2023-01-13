<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptReporteExpedientesEliminados.aspx.vb" Inherits="UI_reportes_rptReporteExpedientesEliminados" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc3" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility" TagPrefix="ewc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">

<html>
<head id="head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();" onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;text-align: center">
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
                                        <td>
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 360px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 360px">
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 100%;">
                                                        <br />
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="6" style="height: 19px">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DE EXPEDIENTES ELIMINADOS</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Area Gestion:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 3%" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="TablaColumnaDetalle" colspan="6" style="height: 23px">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Empresa TDP Demandado:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Localidad:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                </td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle"><asp:ListBox ID="listEmpresa" runat="server" Width="100%" CssClass="TextoEstandar">
                                                                            </asp:ListBox></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                                <br />
                                                                                <asp:Button ID="bntAdicionarEmpresa" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                    Width="20px" CausesValidation="False" /><br />
                                                                                <asp:Button ID="bntQuitarEmpresa" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                    Width="20px" CausesValidation="False" /></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                            <asp:ListBox ID="listLocalidad" runat="server" Width="100%" CssClass="TextoEstandar"></asp:ListBox></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle"><asp:Button ID="btnAdicionarLocalidad" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                    Width="20px" CausesValidation="False" /><br />
                                                                                <asp:Button ID="btnQuitarLocalidad" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                    Width="20px" CausesValidation="False" /><br />
                                                                                <asp:Button ID="btnActualizarLista" runat="server" Text="List" Width="26px" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Forma de Finalizacion:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlFormaFinalizacion" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                            </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Moneda:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle"><asp:DropDownList ID="ddlMoneda" runat="server" CssClass="TextoEstandar"
                                                                                    Width="50%">
                                                                            </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle"><asp:ListBox ID="listFormaFinalizacion" runat="server" Width="100%" CssClass="TextoEstandar">
                                                                            </asp:ListBox></td>
                                                                            <td style="width: 3%" class="TablaColumnaDetalle">
                                                                                <asp:Button ID="bntAdicionarFinalizacion" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                    Width="20px" CausesValidation="False" /><br />
                                                                                <asp:Button ID="bntQuitarFinalizacion" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                    Width="20px" CausesValidation="False" /><br />
                                                                                </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                </td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta" Visible="False">Agrupar por:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 32%">
                                                                                <asp:DropDownList ID="ddlAgrupar" runat="server" CssClass="TextoEstandar" Visible="False">
                                                                                    <asp:ListItem Value="1">Provincia</asp:ListItem>
                                                                                    <asp:ListItem Value="2">Forma de Finalizacion</asp:ListItem>
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 3%">
                                                                            </td>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" style="width: 32%">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" style="width: 3%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                        </tr>
                                                                        
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <uc3:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%" align="center">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" style="height: 6px">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" />
                                                                    <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                        Text="Limpiar" Width="121px" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" style="width: 100%; text-align: right; height: 20px;">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%;">
                                                                    <rsweb:reportviewer id="ReportViewer1" runat="server" width="100%"></rsweb:reportviewer>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                                            ShowSummary="False" />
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
