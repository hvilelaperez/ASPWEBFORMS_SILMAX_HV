<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptExpedientesPorUltimoActo.aspx.vb"
    Inherits="UI_reportes_rptExpedientesPorUltimoActo" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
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
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 1002px; text-align: center">
                        <tr>
                            <td style="width: 5px">
                            </td>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                                    <tr style="height: 90px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td>
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 350px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 100%">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" class="TablaFilaTitulo">
                                                                    <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DE EXPEDIENTES POR ULTIMO ACTO</asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" colspan="6" class="TablaColumnaDetalle">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:RadioButton ID="rbDemandante" runat="server" Text="Demandante" CssClass="TextoEtiqueta"
                                                                                    GroupName="Grupo" Checked="True" />
                                                                                <asp:RadioButton ID="rbDemandado" runat="server" Text="Demandado" CssClass="TextoEtiqueta"
                                                                                    GroupName="Grupo" /></td>
                                                                            <td align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:Button ID="btnActualizarLista" runat="server" Text="List" Width="26px" /></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Empresa TDP:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Localidad:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="ListEmpresa" runat="server" Width="100%" CssClass="TextoEstandar"
                                                                                    Height="100px"></asp:ListBox>
                                                                            </td>
                                                                            <td align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                                <table border="0" cellpadding="0" cellspacing="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="bntAdicionarEmpresa" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                                Width="20px" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="bntQuitarEmpresa" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                                Width="20px" />
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="ListLocalidad" runat="server" Width="100%" CssClass="TextoEstandar"
                                                                                    Height="100px"></asp:ListBox>
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                                <table border="0" cellpadding="0" cellspacing="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnAdicionarLocalidad" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                                Width="20px" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnQuitarLocalidad" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                                Width="20px" />
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td runat="server" align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                            <td runat="server" align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                                            <td runat="server" style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td runat="server" class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta" rowspan="5" style="width: 15%">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" rowspan="5" style="width: 33%">
                                                                                <asp:ListBox ID="ListAsesor" runat="server" Width="100%" CssClass="TextoEstandar"
                                                                                    Height="100px"></asp:ListBox>
                                                                            </td>
                                                                            <td align="right" class="TablaColumnaDetalle" rowspan="5" style="width: 2%">
                                                                                <table border="0" cellpadding="0" cellspacing="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnAdicionarAsesor" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                                Width="20px" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnQuitarAsesor" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                                Width="20px" />
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Via Procedimental:</asp:Label></td>
                                                                            <td style="width: 33%" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlViaProcedimental" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%" valign="top">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%; height: 20px;">
                                                                                <asp:Label ID="Label13" runat="server" CssClass="TextoEtiqueta">Resultado Procesal:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 33%; height: 20px;">
                                                                                <asp:DropDownList ID="ddlResultadoProcesal" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%; height: 20px;">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Estado del Expediente:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 33%">
                                                                                <asp:DropDownList ID="ddlEstadoExpediente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                                <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Moneda:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 33%">
                                                                                <asp:DropDownList ID="ddlMoneda" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Monto Pretendido mayor a:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 33%">
                                                                                <ewc:NumericBox ID="nbMontoPretendido" runat="server" CssClass="TextoDetalle" DecimalSign=","
                                                                                    GroupingSeparator="'" MaxLength="20"></ewc:NumericBox></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label12" runat="server" CssClass="TextoEtiqueta">Resultado Real:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlResultadoReal" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Fecha de Notificacion:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta">desde:</asp:Label>
                                                                                <ewc:CalendarPopup ID="calFechaInicio" runat="server" ClearDateText="Limpiar Fecha"
                                                                                    CssClass="TextoDetalleSinBorde" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                <asp:Label ID="Label14" runat="server" CssClass="TextoEtiqueta">hasta:</asp:Label>
                                                                                <ewc:CalendarPopup ID="calFechaFin" runat="server" ClearDateText="Limpiar Fecha"
                                                                                    CssClass="TextoDetalleSinBorde" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <uc3:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr style="height: 5px">
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; text-align: center;">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" />&nbsp;<asp:Button ID="btnLimpiar" runat="server" CausesValidation="False"
                                                                            CssClass="BotonEstandarPrincipal" Text="Limpiar" Width="121px" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%">
                                                                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="600px">
                                                                    </rsweb:ReportViewer>
                                                                    <!-- Grilla -->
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
