<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptPrefacturaPorAsesor.aspx.vb"
    Inherits="UI_reportes_rptPrefacturaPorAsesor" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="../../UserControls/ucCalendarioTool.ascx" TagName="ucCalendarioTool"
    TagPrefix="uc5" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();"
    onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
        <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
            text-align: center">
            <tr valign="top">
                <td style="width: 5px">
                </td>
                <td>
                    <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                        text-align: center">
                        <tr style="vertical-align: top; height: 90px;">
                            <!--Region de la Cabecera-->
                            <td>
                                <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                            </td>
                        </tr>
                        <tr style="width: 100%; vertical-align: top; height: 360px;">
                            <!--Region de Trabajo del Desarrollador -->
                            <td>
                                <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                    text-align: left">
                                    <tr>
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <!-- Titulo de la tabla -->
                                                <tr>
                                                    <td style="text-align: center">
                                                        <table class="TablaFilaTitulo" style="width: 100%">
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DE PREFACTURA</asp:Label></td>
                                                            </tr>
                                                        </table>
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td style="text-align: center">
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td style="width: 30%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 16%" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 30%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaDetalle" colspan="6" ">
                                                                                <uc4:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Tipo Asesor:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoAsesor" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" style="width: 16%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Empresa:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" style="width: 16%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Estado del Paquete:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEstadoPrefactura" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Monto del Paquete Mayor a:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <ewc:NumericBox ID="nbMontoPaquete" runat="server" CssClass="TextoDetalle" DecimalSign=","
                                                                                    GroupingSeparator="'" MaxLength="20"></ewc:NumericBox></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" style="width: 16%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Periodo:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label>
                                                                                <ewc:CalendarPopup ID="calFechaInicio" runat="server" ClearDateText="Limpiar Fecha"
                                                                                    CssClass="TextoDetalleSinBorde" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                &nbsp;&nbsp;
                                                                                <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label>
                                                                                <ewc:CalendarPopup ID="calFechaFin" runat="server" ClearDateText="Limpiar Fecha"
                                                                                    CssClass="TextoDetalleSinBorde" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta" Visible="False">Tipo de Prefactura:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoPrefactura" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%" Visible="False">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" style="width: 16%;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                    <uc4:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" />&nbsp;<asp:Button ID="btnLimpiar" runat="server"
                                                                            CausesValidation="False" CssClass="BotonEstandarPrincipal" Text="Limpiar" Width="121px" /></td>
                                                            </tr>
                                                        </table>
                                                        &nbsp;&nbsp;
                                                    </td>
                                                </tr>
                                                <!-- Seccion de Filtros -->
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                                                            <tr>
                                                                <td style="height: 360px; text-align: center;">
                                                                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="360px" Width="100%">
                                                                    </rsweb:ReportViewer>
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
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
