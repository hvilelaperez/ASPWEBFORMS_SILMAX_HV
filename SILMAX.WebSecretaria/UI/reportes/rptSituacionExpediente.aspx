<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptSituacionExpediente.aspx.vb" Inherits="UI_reportes_rptSituacionExpediente" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility" TagPrefix="ewc" %>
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
                                        <td>
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 360px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 360px">
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 100%; height: 4px; text-align: center;">
                                                        <br />
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="8">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DE SITUACION DEL EXPEDIENTE</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" colspan="2" style="width: 18%" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td colspan="2" style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" colspan="1" style="width: 5%">
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="TablaColumnaDetalle" colspan="8">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Nro Expediente:</asp:Label></td>
                                                                            <td style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:TextBox ID="txtNroExpediente" runat="server" CssClass="TextoDetalle" Width="60%"></asp:TextBox></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" colspan="2" style="width: 18%" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td colspan="2" style="width: 27%" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="1" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="TablaColumnaDetalle" colspan="8">
                                                                                &nbsp; &nbsp;&nbsp;
                                                                                <asp:CheckBox ID="chkInstanciaActoProcesal" runat="server" CssClass="TextoEtiqueta"
                                                                                    Text="Instancias/Actos Procesales" Font-Bold="False" AutoPostBack="True" /></td>
                                                                        </tr>
                                                                        <tr id="FilaActoProcesal_1" visible="false" runat="server">
                                                                            <td align="right" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                                &nbsp;<asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Instancia:</asp:Label></td>
                                                                            <td style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlInstancia" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td style="width: 18%;" align="right" colspan="2" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Rango de Fecha del Acto:</asp:Label></td>
                                                                            <td colspan="2" style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label13" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaInicioActo" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                &nbsp;
                                                                                <asp:Label ID="Label14" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaFinActo" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                &nbsp;
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="1" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="FilaActoProcesal_2" visible="false" runat="server">
                                                                            <td align="right" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Acto Procesal:</asp:Label></td>
                                                                            <td style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlActoProcesal" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" colspan="2" style="width: 18%" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Estado Prefactura:</asp:Label></td>
                                                                            <td style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEstadoPrefactura" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="TablaColumnaDetalle" colspan="8">
                                                                                &nbsp; &nbsp;&nbsp;
                                                                                <asp:CheckBox ID="chkResoluciones" runat="server" CssClass="TextoEtiqueta"
                                                                                    Text="Resoluciones" Font-Bold="False" AutoPostBack="True" /></td>
                                                                        </tr>
                                                                        <tr id="FilaResolucion_1" visible="false" runat="server">
                                                                            <td align="right" style="width: 18%" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Tipo Resolucion:</asp:Label></td>
                                                                            <td style="width: 27%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoResolucion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" colspan="2" style="width: 18%" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Rango de Fecha de Resolucion:</asp:Label></td>
                                                                            <td colspan="2" style="width: 27%" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label15" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaInicioResolucion" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                &nbsp;
                                                                                <asp:Label ID="Label16" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaFinResolucion" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="1" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="FilaResolucion_2" visible="false" runat="server">
                                                                            <td align="right" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Apelacion:</asp:Label></td>
                                                                            <td style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlApelacion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" colspan="2" style="width: 18%" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Rango de Fecha de Apelacion:</asp:Label></td>
                                                                            <td colspan="2" style="width: 27%" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label17" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaInicioApelacion" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                &nbsp;
                                                                                <asp:Label ID="Label18" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaFinApelacion" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                &nbsp;
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="1" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="FilaResolucion_3" visible="false" runat="server">
                                                                            <td align="right" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Resultado Real:</asp:Label></td>
                                                                            <td style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlResultadoReal" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" colspan="2" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td colspan="2" style="width: 27%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="1" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="TablaColumnaDetalle" colspan="8">
                                                                                &nbsp; &nbsp;&nbsp;
                                                                                <asp:CheckBox ID="chkIncidencias" runat="server" CssClass="TextoEtiqueta"
                                                                                    Text="Incidencias" Font-Bold="False" AutoPostBack="True" /></td>
                                                                        </tr>
                                                                        <tr id="FilaIncidencia_1" visible="false" runat="server">
                                                                            <td align="right" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label12" runat="server" CssClass="TextoEtiqueta">Consentida:</asp:Label></td>
                                                                            <td style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlConsentida" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" colspan="2" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td colspan="2" style="width: 27%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="1" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="FilaIncidencia_2" visible="false" runat="server">
                                                                            <td align="right" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta" Visible="False">Resultado Real:</asp:Label></td>
                                                                            <td style="width: 27%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%" Visible="False">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 5%">
                                                                            </td>
                                                                            <td align="right" colspan="2" style="width: 18%;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td colspan="2" style="width: 27%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="1" style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                        </tr>
                                                                        
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <uc3:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" />
                                                        <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                            Text="Limpiar" Width="121px" /></td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; height: 483px; text-align: center;">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" style="height: 6px">
                                                                    &nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" style="width: 100%; text-align: right;">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%; height: 4px;">
                                                                    &nbsp;<rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%">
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

