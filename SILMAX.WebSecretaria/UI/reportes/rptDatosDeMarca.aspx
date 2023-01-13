<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptDatosDeMarca.aspx.vb" Inherits="UI_reportes_rptDatosDeMarca" %>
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
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();" onunload="ConfigurarPaginaWebAlDescargarla();">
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
                                                    <td style="width: 100%; height: 4px;">
                                                        <br />
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="6" style="height: 19px">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DATOS DE MARCA</asp:Label></td>
                                                                        </tr>
                                                                                                                                <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Area Gestion:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 30%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaDetalle" colspan="6"><uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                                </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Nro Expediente:</asp:Label>
                                                                            </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:TextBox ID="txtNroExpediente" runat="server" CssClass="TextoDetalle" Width="60%"></asp:TextBox></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                </td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:RadioButton ID="rbDemandante" runat="server" Text="Demandante" CssClass="TextoEtiqueta" GroupName="Grupo" Checked="True" />
                                                                                &nbsp;
                                                                                <asp:RadioButton ID="rbDemandado" runat="server" Text="Demandado" CssClass="TextoEtiqueta" GroupName="Grupo" /></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Empresa TDP:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="listEmpresa" runat="server" Width="100%" CssClass="TextoEstandar">
                                                                                </asp:ListBox></td>
                                                                            <td style="width: 3%; text-align: center;" class="TablaColumnaDetalle">
                                                                                &nbsp;<table border="0" cellpadding="0" cellspacing="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                <asp:Button ID="bntAdicionarEmpresa" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                    Width="20px" CausesValidation="False" /></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                <asp:Button ID="bntQuitarEmpresa" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                    Width="20px" CausesValidation="False" /></td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle"><asp:ListBox ID="listAsesor" runat="server" Width="100%" CssClass="TextoEstandar"></asp:ListBox></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle"><asp:Button ID="bntAdicionarAsesor" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                    Width="20px" CausesValidation="False" /><br />
                                                                                <asp:Button ID="bntQuitarAsesor" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                    Width="20px" CausesValidation="False" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Marca:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle"><asp:DropDownList ID="ddlMarca" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                            </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Clase:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle"><asp:DropDownList ID="ddlClase" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                            </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta">Denomincacion:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:TextBox ID="txtDenominacion" runat="server" CssClass="TextoDetalle" Width="60%"></asp:TextBox></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Rango Fecha de Vigencia del Registro:</asp:Label></td>
                                                                            <td style="width: 32%;" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaInicio" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="75px">
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaFin" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="75px">
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                            </td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="text-align: center">
                                                                                <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Ordenado por:</asp:Label><asp:DropDownList ID="ddlOrdenado" runat="server" CssClass="TextoEstandar"
                                                                                    Width="20%">
                                                                                    <asp:ListItem Value="1">Numero de Expediente</asp:ListItem>
                                                                                    <asp:ListItem Value="2">Marca</asp:ListItem>
                                                                                    <asp:ListItem Value="3">Clase</asp:ListItem>
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 3%;" class="TablaColumnaDetalle">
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
                                                                    &nbsp;<asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" />
                                                                    <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                        Text="Limpiar" Width="121px" /></td>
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
