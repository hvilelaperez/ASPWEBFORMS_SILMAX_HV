<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmReporteComite.aspx.vb"
    Inherits="UI_reportes_frmReporteComite" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();"
    onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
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
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr style="height: 110px; vertical-align: top">
                <!--Region de la Cabecera-->
                <td id="cCabecera" style="width: 954px">
                    <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                </td>
            </tr>
            <tr style="width: 100%; height: 450px; vertical-align: top">
                <!--Region de Trabajo del Desarrollador -->
                <td style="height: 450px; width: 954px;">
                    <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                        text-align: left">
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <!-- Titulo de la tabla -->
                                    <tr>
                                        <td style="width: 958px; height: 345px;">
                                            <table class="TablaFilaTitulo" style="width: 100%">
                                                <tr>
                                                    <td align="center" style="height: 21px">
                                                        <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal" Width="404px">REPORTES PARA COMITE</asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td align="right" style="width: 35%; height: 22px" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta" Text="Area Gestion :"></asp:Label></td>
                                                    <td style="width: 85%; height: 22px" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlAreaGestion" runat="server" CssClass="TextoEstandar" Width="400px"
                                                            AutoPostBack="true">
                                                        </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion" runat="server" ControlToValidate="ddlReporte"
                                                            ErrorMessage="*" Width="3px"></asp:RequiredFieldValidator></td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 35%; height: 22px" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblAreaGestionTipoExpediente" runat="server" CssClass="TextoEtiqueta">Tipo Expediente :</asp:Label></td>
                                                    <td style="width: 85%; height: 22px" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAreaGestionTipoExpediente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="400px" AutoPostBack="True">
                                                                                </asp:DropDownList><asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlAreaGestionTipoExpediente"
                                                                                    ErrorMessage="*"></asp:RequiredFieldValidator></td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 35%; height: 22px;" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblReporte" runat="server" CssClass="TextoEtiqueta" Text="Reporte :"></asp:Label></td>
                                                    <td style="width: 85%; height: 22px;" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlReporte" runat="server" CssClass="TextoEstandar" Width="400px"
                                                            AutoPostBack="true">
                                                        </asp:DropDownList><asp:RequiredFieldValidator ID="rfvReporte" runat="server" ControlToValidate="ddlReporte"
                                                            ErrorMessage="*"></asp:RequiredFieldValidator>
                                                        <input id="hiIdAreaGestion" runat="server" name="hiIdAreaGestion" style="width: 14px;
                                                            height: 14px" type="hidden" /></td>
                                                </tr>
                                                <hr />
                                                <tr style="height: 24px">
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="width: 100%;">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td style="width: 100%; height: 179px;">
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="right" colspan="2" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblLitigante" runat="server" CssClass="TextoEtiqueta">Litigante:</asp:Label></td>
                                                                            <td align="left" colspan="2" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlLitigante" runat="server" CssClass="TextoEstandar" Width="350px"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr id="filaDepartamento" runat="server" visible="True">
                                                                            <td align="right" colspan="2" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblDepartamento" runat="server" CssClass="TextoEtiqueta" Text="Departamento :"></asp:Label></td>
                                                                            <td align="left" colspan="2" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlDepartamento" runat="server" CssClass="TextoEstandar" Width="350px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" colspan="2" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                                            <td align="left" colspan="2" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="700px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr id="filaReparacion" runat="server" visible="True">
                                                                            <td align="right" colspan="2" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblReparacion" runat="server" CssClass="TextoEtiqueta">Reparacion:</asp:Label></td>
                                                                            <td align="left" colspan="2" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:NumericBox ID="nbReparacion" runat="server" CssClass="TextoEstandar" DecimalPlaces="2"
                                                                                    MaxLength="20" PlacesBeforeDecimal="17" PositiveNumber="True" Width="130px"></ew:NumericBox></td>
                                                                        </tr>
                                                                        <tr id="filaPena" runat="server" visible="True">
                                                                            <td align="right" colspan="2" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblPena" runat="server" CssClass="TextoEtiqueta">Pena :</asp:Label></td>
                                                                            <td align="left" colspan="2" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlPena" runat="server" CssClass="TextoEstandar" Width="350px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr id="FilaFechaNoVa" runat="server" visible="true">
                                                                            <td align="right" colspan="2" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblFechaRegistro" runat="server" CssClass="TextoEtiqueta">Fecha de Final :</asp:Label></td>
                                                                            <td align="left" colspan="2" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label><ew:CalendarPopup
                                                                                    ID="calFechaInicio" runat="server" ButtonStyle-CssClass="BotonCalendario" TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Text="..." Width="13%" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True"
                                                                                    NullableLabelText="Seleccione fecha inicio" ShowClearDate="True" ShowGoToToday="True">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ew:CalendarPopup
                                                                                    ID="calFechaFin" runat="server" ButtonStyle-CssClass="BotonCalendario" TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Text="..." Width="13%" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True"
                                                                                    NullableLabelText="Seleccione fecha inicio" ShowClearDate="True" ShowGoToToday="True">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="filaFormaFinalizacion" runat="server" visible="True">
                                                                            <td align="right" colspan="2" valign="top" style="height: 20px" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblFormaFinalizacion" runat="server" CssClass="TextoEtiqueta">Forma de Finalizacion :</asp:Label></td>
                                                                            <td align="left" colspan="2" valign="top" style="height: 20px" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlFormaFinalizacion" runat="server" CssClass="TextoEstandar"
                                                                                    Width="350px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr runat="server" visible="True">
                                                                            <td align="right" class="TablaColumnaEtiqueta" colspan="2" valign="top">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Estado Expediente :</asp:Label></td>
                                                                            <td align="left" class="TablaColumnaDetalle" colspan="2" valign="top">
                                                                                <asp:DropDownList ID="ddlEstadoExpediente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="350px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr id="FilaAño" runat="server" visible="false">
                                                                            <td align="right" class="TablaColumnaEtiqueta" colspan="2" valign="top">
                                                                                <asp:Label ID="lblAnio" runat="server" CssClass="TextoEtiqueta">(Fecha Inicio ) Año:</asp:Label></td>
                                                                            <td align="left" class="TablaColumnaDetalle" colspan="2" valign="top">
                                                                                <asp:DropDownList ID="ddlanio" runat="server" CssClass="TextoEstandar" Width="25%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr id="FilaMesInicio" runat="server" visible="false">
                                                                            <td align="right" class="TablaColumnaEtiqueta" colspan="2" valign="top">
                                                                                <asp:Label ID="lblMesInicio" runat="server" CssClass="TextoEtiqueta">(Fecha Inicio) Mes Inicio:</asp:Label></td>
                                                                            <td align="left" class="TablaColumnaDetalle" colspan="2" valign="top">
                                                                                <asp:DropDownList ID="ddlMesInicio" runat="server" CssClass="TextoEstandar" Width="25%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr id="FilaMesFin" runat="server" visible="false">
                                                                            <td align="right" class="TablaColumnaEtiqueta" colspan="2" valign="top">
                                                                                <asp:Label ID="lblMesFin" runat="server" CssClass="TextoEtiqueta">(Fecha Inicio) Mes Fin:</asp:Label></td>
                                                                            <td align="left" class="TablaColumnaDetalle" colspan="2" valign="top">
                                                                                <asp:DropDownList ID="ddlMesFin" runat="server" CssClass="TextoEstandar" Width="25%">
                                                                                </asp:DropDownList></td>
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
                                    <tr>
                                        <td align="center" style="height: 15px">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 958px">
                                            <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                <tr>
                                                    <td align="center" style="height: 24px">
                                                        <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                            Text="Limpiar" Width="121px" />&nbsp;
                                                        <asp:Button ID="btnGenerarReporte" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                            Text="Generar Reporte" Width="121px" /></td>
                                                </tr>
                                                <tr>
                                                    <td align="center" style="height: 24px">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" style="width: 100%;">
                                                        <!-- Grilla -->
                                                        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="400px" Width="100%">
                                                        </rsweb:ReportViewer>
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
                <td id="cPiePagina" style="width: 954px; height: 40px;">
                    <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
